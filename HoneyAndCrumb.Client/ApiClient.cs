using System;
using System.Collections.Generic;
using System.IO;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace HoneyAndCrumb.Client
{
    /// <summary>
    /// A failed API call. <see cref="Exception.Message"/> is a short, readable sentence that is
    /// safe to show to the user; the raw server response is kept in <see cref="ResponseBody"/>.
    /// </summary>
    public class ApiException : Exception
    {
        public int StatusCode { get; private set; }
        public string ResponseBody { get; private set; }

        public ApiException(int statusCode, string message, string responseBody) : base(message)
        {
            StatusCode = statusCode;
            ResponseBody = responseBody;
        }

        public static bool IsUnauthorized(Exception ex)
        {
            var api = ex as ApiException;
            return api != null && api.StatusCode == 401;
        }
    }

    public static class ApiClient
    {
        private static readonly HttpClient _http = new HttpClient { Timeout = TimeSpan.FromSeconds(15) };
        private static readonly HttpClient _probe = new HttpClient { Timeout = TimeSpan.FromSeconds(10) };

        // LOCAL MODE (presentation): every tenant database is on this computer and the app talks only to
        // the local API. Set CloudEnabled to true to bring back the cloud backup, offline queue and sync.
        private static readonly bool CloudEnabled = false;

        private static readonly Uri CloudUri = new Uri("http://honeycrumb.runasp.net/");
        private static readonly Uri LocalUri = ResolveLocalUri();

        // Defaults to https://localhost:7247/. Set the environment variable HONEYCRUMB_API_URL to use another address
        // (for example when another copy of the project already uses that port).
        private static Uri ResolveLocalUri()
        {
            string custom = Environment.GetEnvironmentVariable("HONEYCRUMB_API_URL");
            Uri parsed;
            if (!string.IsNullOrWhiteSpace(custom) && Uri.TryCreate(custom.Trim(), UriKind.Absolute, out parsed))
                return parsed;
            return new Uri("https://localhost:7247/");
        }

        /// <summary>True when all data lives in the local database and no cloud sync happens.</summary>
        public static bool IsLocalOnly { get { return !CloudEnabled; } }

        private static readonly string QueuePath = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "HoneyAndCrumb",
            "sync_queue.json");

        /// <summary>Sets (or clears, when null) the login token sent with every API request.</summary>
        public static void SetToken(string token)
        {
            _http.DefaultRequestHeaders.Authorization = string.IsNullOrEmpty(token)
                ? null
                : new AuthenticationHeaderValue("Bearer", token);
        }

        public static bool IsOffline { get; private set; }
        public static event Action StatusChanged;

        private static Uri ActiveUri => (CloudEnabled && !IsOffline) ? CloudUri : LocalUri;

        public static async Task<bool> DetectConnectionAsync()
        {
            if (!CloudEnabled) { SetOffline(false); return false; }

            bool online = await IsCloudReachableAsync();
            SetOffline(!online);
            return online;
        }

        private static async Task<bool> IsCloudReachableAsync()
        {
            try
            {
                var res = await _probe.GetAsync(CloudUri);
                return res.IsSuccessStatusCode;
            }
            catch { return false; }
        }

        private static void SetOffline(bool offline)
        {
            if (IsOffline != offline)
            {
                IsOffline = offline;
                StatusChanged?.Invoke();
            }
        }

        public static int PendingSyncCount => CloudEnabled ? LoadQueue().Count : 0;

        public static async Task<T> GetAsync<T>(string relativeUrl)
        {
            try { return await SendAsync<T>(HttpMethod.Get, new Uri(ActiveUri, relativeUrl), null); }
            catch (Exception ex) when (CloudEnabled && !IsOffline && IsNetworkFailure(ex))
            {
                SetOffline(true);
                return await SendAsync<T>(HttpMethod.Get, new Uri(LocalUri, relativeUrl), null);
            }
        }

        public static async Task<TResponse> PostAsync<TRequest, TResponse>(string relativeUrl, TRequest body)
        {
            string payload = JsonConvert.SerializeObject(body);
            bool isDataWrite = !relativeUrl.StartsWith("auth/", StringComparison.OrdinalIgnoreCase);
            try
            {
                var res = await SendAsync<TResponse>(HttpMethod.Post, new Uri(ActiveUri, relativeUrl), payload);
                if (IsOffline && isDataWrite) Enqueue("POST", relativeUrl, payload);
                else if (!IsOffline && isDataWrite) await MirrorToLocalAsync(HttpMethod.Post, relativeUrl, payload);
                return res;
            }
            catch (Exception ex) when (CloudEnabled && !IsOffline && IsNetworkFailure(ex))
            {
                SetOffline(true);
                var res = await SendAsync<TResponse>(HttpMethod.Post, new Uri(LocalUri, relativeUrl), payload);
                if (isDataWrite) Enqueue("POST", relativeUrl, payload);
                return res;
            }
        }

        public static async Task<TResponse> PutAsync<TRequest, TResponse>(string relativeUrl, TRequest body)
        {
            string payload = JsonConvert.SerializeObject(body);
            try
            {
                var res = await SendAsync<TResponse>(HttpMethod.Put, new Uri(ActiveUri, relativeUrl), payload);
                if (IsOffline) Enqueue("PUT", relativeUrl, payload);
                else await MirrorToLocalAsync(HttpMethod.Put, relativeUrl, payload);
                return res;
            }
            catch (Exception ex) when (CloudEnabled && !IsOffline && IsNetworkFailure(ex))
            {
                SetOffline(true);
                var res = await SendAsync<TResponse>(HttpMethod.Put, new Uri(LocalUri, relativeUrl), payload);
                Enqueue("PUT", relativeUrl, payload);
                return res;
            }
        }

        public static async Task DeleteAsync(string relativeUrl)
        {
            try
            {
                await SendAsync<object>(HttpMethod.Delete, new Uri(ActiveUri, relativeUrl), null);
                if (IsOffline) Enqueue("DELETE", relativeUrl, null);
                else await MirrorToLocalAsync(HttpMethod.Delete, relativeUrl, null);
            }
            catch (Exception ex) when (CloudEnabled && !IsOffline && IsNetworkFailure(ex))
            {
                SetOffline(true);
                await SendAsync<object>(HttpMethod.Delete, new Uri(LocalUri, relativeUrl), null);
                Enqueue("DELETE", relativeUrl, null);
            }
        }

        private static async Task MirrorToLocalAsync(HttpMethod method, string relativeUrl, string payload)
        {
            if (!CloudEnabled) return;   // local mode: the write already went to the local API
            try
            {
                var req = new HttpRequestMessage(method, new Uri(LocalUri, relativeUrl));
                if (payload != null) req.Content = new StringContent(payload, Encoding.UTF8, "application/json");
                await _http.SendAsync(req);
            }
            catch { }
        }

        public static async Task<string> ReconnectAndSyncAsync(int companyId)
        {
            if (!CloudEnabled) return "Cloud sync is turned off. All data is stored in the local database.";
            if (!await IsCloudReachableAsync()) { SetOffline(true); return "Still offline — cannot reach cloud server."; }

            var queue = LoadQueue();
            int synced = 0;
            var remaining = new List<QueuedRequest>();
            bool sessionRejected = false;
            foreach (var item in queue)
            {
                if (sessionRejected) { remaining.Add(item); continue; }
                try
                {
                    var req = new HttpRequestMessage(new HttpMethod(item.Method), new Uri(CloudUri, item.RelativeUrl));
                    if (item.Payload != null) req.Content = new StringContent(item.Payload, Encoding.UTF8, "application/json");
                    var resp = await _http.SendAsync(req);
                    if (resp.StatusCode == HttpStatusCode.Unauthorized) { sessionRejected = true; remaining.Add(item); }
                    else if (resp.IsSuccessStatusCode || resp.StatusCode == HttpStatusCode.Conflict) synced++;
                    else remaining.Add(item);
                }
                catch { remaining.Add(item); }
            }
            SaveQueue(remaining);

            if (sessionRejected)
            {
                StatusChanged?.Invoke();
                return string.Format("The cloud rejected your session, so {0} change(s) are still pending. Log out and sign in again while online to sync them.", remaining.Count);
            }
            await BackupCloudToLocalAsync(companyId);
            SetOffline(false);
            StatusChanged?.Invoke();

            return remaining.Count == 0
                ? string.Format("Connected to Cloud. Synced {0} offline change(s) and updated local backup.", synced)
                : string.Format("Synced {0} change(s); {1} item(s) still pending.", synced, remaining.Count);
        }

        public static async Task BackupCloudToLocalAsync(int companyId)
        {
            if (!CloudEnabled || IsOffline || companyId <= 0) return;
            try
            {
                var snap = await SendAsync<object>(HttpMethod.Get, new Uri(CloudUri, string.Format("sync/tenant/{0}/export", companyId)), null);
                await SendAsync<object>(HttpMethod.Post, new Uri(LocalUri, string.Format("sync/tenant/{0}/import", companyId)), JsonConvert.SerializeObject(snap));
            }
            catch { }
        }

        private static async Task<T> SendAsync<T>(HttpMethod method, Uri uri, string payload)
        {
            var req = new HttpRequestMessage(method, uri);
            if (payload != null) req.Content = new StringContent(payload, Encoding.UTF8, "application/json");
            HttpResponseMessage response = await _http.SendAsync(req);
            string json = await response.Content.ReadAsStringAsync();
            if (!response.IsSuccessStatusCode)
                throw new ApiException((int)response.StatusCode, ExtractErrorMessage((int)response.StatusCode, json), json);
            return string.IsNullOrWhiteSpace(json) ? default(T) : JsonConvert.DeserializeObject<T>(json);
        }

        // Turns a server error response into one readable sentence for the user.
        private static string ExtractErrorMessage(int status, string body)
        {
            try
            {
                var obj = JToken.Parse(body) as JObject;
                if (obj != null)
                {
                    string msg = (string)obj["message"] ?? (string)obj["detail"];
                    if (!string.IsNullOrWhiteSpace(msg)) return msg;

                    var errors = obj["errors"] as JObject;       // model-validation errors
                    if (errors != null)
                    {
                        foreach (var prop in errors.Properties())
                        {
                            var list = prop.Value as JArray;
                            if (list != null && list.Count > 0) return (string)list[0];
                        }
                    }
                }
            }
            catch { /* not JSON - use the generic text below */ }

            switch (status)
            {
                case 400: return "The request was not accepted. Please check the details and try again.";
                case 401: return "Your session has expired or the sign-in details are not valid. Please sign in again.";
                case 403: return "You do not have permission to do that.";
                case 404: return "The requested record could not be found.";
                case 409: return "This conflicts with an existing record.";
                default:
                    return status >= 500
                        ? "The server ran into a problem. Please try again in a moment."
                        : string.Format("The request failed (error {0}).", status);
            }
        }

        private static bool IsNetworkFailure(Exception ex) => ex is HttpRequestException || ex is TaskCanceledException;

        private static void Enqueue(string method, string relativeUrl, string payload)
        {
            if (!CloudEnabled) return;
            var list = LoadQueue();
            list.Add(new QueuedRequest { Method = method, RelativeUrl = relativeUrl, Payload = payload });
            SaveQueue(list);
            StatusChanged?.Invoke();
        }

        private static List<QueuedRequest> LoadQueue()
        {
            try
            {
                if (!File.Exists(QueuePath)) return new List<QueuedRequest>();
                return JsonConvert.DeserializeObject<List<QueuedRequest>>(File.ReadAllText(QueuePath)) ?? new List<QueuedRequest>();
            }
            catch { return new List<QueuedRequest>(); }
        }

        private static void SaveQueue(List<QueuedRequest> list)
        {
            Directory.CreateDirectory(Path.GetDirectoryName(QueuePath));
            File.WriteAllText(QueuePath, JsonConvert.SerializeObject(list, Formatting.Indented));
        }

        private class QueuedRequest { public string Method { get; set; } public string RelativeUrl { get; set; } public string Payload { get; set; } }
    }
}
