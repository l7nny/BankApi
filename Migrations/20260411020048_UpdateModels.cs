using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BankApi.Migrations
{
    /// <inheritdoc />
    public partial class UpdateModels : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_LoanPyments_Loans_LoanId",
                table: "LoanPyments");

            migrationBuilder.DropPrimaryKey(
                name: "PK_LoanPyments",
                table: "LoanPyments");

            migrationBuilder.RenameTable(
                name: "LoanPyments",
                newName: "LoanPayments");

            migrationBuilder.RenameIndex(
                name: "IX_LoanPyments_LoanId",
                table: "LoanPayments",
                newName: "IX_LoanPayments_LoanId");

            migrationBuilder.AlterColumn<decimal>(
                name: "MonthlyPayment",
                table: "Loans",
                type: "decimal(18,2)",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AddColumn<decimal>(
                name: "ConvertedAmount",
                table: "CurrencyExchanges",
                type: "decimal(18,2)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddPrimaryKey(
                name: "PK_LoanPayments",
                table: "LoanPayments",
                column: "LoanPaymentId");

            migrationBuilder.AddForeignKey(
                name: "FK_LoanPayments_Loans_LoanId",
                table: "LoanPayments",
                column: "LoanId",
                principalTable: "Loans",
                principalColumn: "LoanId",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_LoanPayments_Loans_LoanId",
                table: "LoanPayments");

            migrationBuilder.DropPrimaryKey(
                name: "PK_LoanPayments",
                table: "LoanPayments");

            migrationBuilder.DropColumn(
                name: "ConvertedAmount",
                table: "CurrencyExchanges");

            migrationBuilder.RenameTable(
                name: "LoanPayments",
                newName: "LoanPyments");

            migrationBuilder.RenameIndex(
                name: "IX_LoanPayments_LoanId",
                table: "LoanPyments",
                newName: "IX_LoanPyments_LoanId");

            migrationBuilder.AlterColumn<int>(
                name: "MonthlyPayment",
                table: "Loans",
                type: "int",
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "decimal(18,2)");

            migrationBuilder.AddPrimaryKey(
                name: "PK_LoanPyments",
                table: "LoanPyments",
                column: "LoanPaymentId");

            migrationBuilder.AddForeignKey(
                name: "FK_LoanPyments_Loans_LoanId",
                table: "LoanPyments",
                column: "LoanId",
                principalTable: "Loans",
                principalColumn: "LoanId",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
