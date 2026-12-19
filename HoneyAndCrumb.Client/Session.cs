using System;
using System.Collections.Generic;

namespace HoneyAndCrumb.Client
{
    public static class Session
    {
        public static string UserId { get; set; }
        public static int CompanyId { get; set; }
        public static string CompanyCode { get; set; }
        public static string CompanyName { get; set; }
        public static string Username { get; set; }
        public static string FullName { get; set; }
        public static string Role { get; set; }
        public static int? BranchId { get; set; }
        public static string BranchName { get; set; }
        public static string SubscriptionPlan { get; set; }
        public static HashSet<string> Permissions { get; private set; } = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        public static HashSet<string> AddOnModules { get; private set; } = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

        private static readonly HashSet<string> MicroModules = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
        {
            "Sales", "Record payment", "Track order status", "Operational reports",
            "Customers", "Menu", "Ingredients", "Staff & Permissions"
        };

        private static readonly HashSet<string> SmallModules = new HashSet<string>(MicroModules, StringComparer.OrdinalIgnoreCase)
        {
            "Supply chain", "Payroll", "Financial statements", "Dashboard", "Business intelligence"
        };

        private static readonly HashSet<string> MediumModules = new HashSet<string>(SmallModules, StringComparer.OrdinalIgnoreCase)
        {
            "Human resource", "Branching"
        };

        private static readonly HashSet<string> SuperAdminModules = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
        {
            "Dashboard", "Manage clients", "Subscriptions", "Business intelligence"
        };

        // Default access per role, taken from the Use Case Diagram arrows.
        // Owner is not listed: the Owner has every module included in the plan.
        public static readonly Dictionary<string, string[]> RoleDefaults =
            new Dictionary<string, string[]>(StringComparer.OrdinalIgnoreCase)
        {
            ["Manager"] = new[]
            {
                "Dashboard", "Business intelligence", "Supply chain", "Payroll",
                "Financial statements", "Human resource", "Branching", "Staff & Permissions"
            },
            ["Staff"] = new[]
            {
                "Sales", "Record payment", "Track order status", "Operational reports"
            }
        };

        public static void SetPermissions(IEnumerable<string> perms)
        {
            Permissions = perms == null
                ? new HashSet<string>(StringComparer.OrdinalIgnoreCase)
                : new HashSet<string>(perms, StringComparer.OrdinalIgnoreCase);
        }

        public static void SetAddOnModules(IEnumerable<string> addOns)
        {
            AddOnModules = addOns == null
                ? new HashSet<string>(StringComparer.OrdinalIgnoreCase)
                : new HashSet<string>(addOns, StringComparer.OrdinalIgnoreCase);
        }

        public static bool BasePlanIncludes(string plan, string module)
        {
            if (string.Equals(plan, "Medium", StringComparison.OrdinalIgnoreCase))
                return MediumModules.Contains(module);
            if (string.Equals(plan, "Small", StringComparison.OrdinalIgnoreCase))
                return SmallModules.Contains(module);
            return MicroModules.Contains(module);
        }

        public static bool PlanIncludes(string module)
        {
            return BasePlanIncludes(SubscriptionPlan, module) || AddOnModules.Contains(module);
        }

        public static bool CanAccess(string module)
        {
            if (string.IsNullOrEmpty(Role)) return false;

            if (string.Equals(Role, "SuperAdmin", StringComparison.OrdinalIgnoreCase))
                return SuperAdminModules.Contains(module);

            if (!PlanIncludes(module))
                return false;

            if (string.Equals(Role, "Owner", StringComparison.OrdinalIgnoreCase))
                return true;

            return Permissions.Contains(module);
        }

        public static void Clear()
        {
            UserId = null;
            CompanyId = 0;
            CompanyCode = null;
            CompanyName = null;
            Username = null;
            FullName = null;
            Role = null;
            BranchId = null;
            BranchName = null;
            SubscriptionPlan = null;
            Permissions.Clear();
            AddOnModules.Clear();
        }
    }
}
