using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ERP.infrastructure.Migrations.TenantErpDb
{
    /// <inheritdoc />
    public partial class SyncPayrollModel : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<decimal>(
                name: "AbsencesTardiness",
                table: "PayrollRecords",
                type: "decimal(18,2)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<decimal>(
                name: "BasicPay",
                table: "PayrollRecords",
                type: "decimal(18,2)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<decimal>(
                name: "NonTaxableAllowances",
                table: "PayrollRecords",
                type: "decimal(18,2)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<decimal>(
                name: "OtherDeductions",
                table: "PayrollRecords",
                type: "decimal(18,2)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<decimal>(
                name: "OvertimeHolidayPay",
                table: "PayrollRecords",
                type: "decimal(18,2)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<decimal>(
                name: "PagIbigContribution",
                table: "PayrollRecords",
                type: "decimal(18,2)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<string>(
                name: "PaySchedule",
                table: "PayrollRecords",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<decimal>(
                name: "PhilHealthContribution",
                table: "PayrollRecords",
                type: "decimal(18,2)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<decimal>(
                name: "SssContribution",
                table: "PayrollRecords",
                type: "decimal(18,2)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<decimal>(
                name: "TaxableAllowances",
                table: "PayrollRecords",
                type: "decimal(18,2)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<decimal>(
                name: "TaxableIncome",
                table: "PayrollRecords",
                type: "decimal(18,2)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<decimal>(
                name: "WithholdingTax",
                table: "PayrollRecords",
                type: "decimal(18,2)",
                nullable: false,
                defaultValue: 0m);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "AbsencesTardiness",
                table: "PayrollRecords");

            migrationBuilder.DropColumn(
                name: "BasicPay",
                table: "PayrollRecords");

            migrationBuilder.DropColumn(
                name: "NonTaxableAllowances",
                table: "PayrollRecords");

            migrationBuilder.DropColumn(
                name: "OtherDeductions",
                table: "PayrollRecords");

            migrationBuilder.DropColumn(
                name: "OvertimeHolidayPay",
                table: "PayrollRecords");

            migrationBuilder.DropColumn(
                name: "PagIbigContribution",
                table: "PayrollRecords");

            migrationBuilder.DropColumn(
                name: "PaySchedule",
                table: "PayrollRecords");

            migrationBuilder.DropColumn(
                name: "PhilHealthContribution",
                table: "PayrollRecords");

            migrationBuilder.DropColumn(
                name: "SssContribution",
                table: "PayrollRecords");

            migrationBuilder.DropColumn(
                name: "TaxableAllowances",
                table: "PayrollRecords");

            migrationBuilder.DropColumn(
                name: "TaxableIncome",
                table: "PayrollRecords");

            migrationBuilder.DropColumn(
                name: "WithholdingTax",
                table: "PayrollRecords");
        }
    }
}
