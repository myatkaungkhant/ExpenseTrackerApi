using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ExpenseTrackerApi.Migrations
{
    /// <inheritdoc />
    public partial class AddTitleCategoryConstraints : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddCheckConstraint(
                name: "CK_Expenses_Category_NotBlank",
                table: "Expenses",
                sql: "length(trim(\"Category\")) > 0");

            migrationBuilder.AddCheckConstraint(
                name: "CK_Expenses_Title_NotBlank",
                table: "Expenses",
                sql: "length(trim(\"Title\")) > 0");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropCheckConstraint(
                name: "CK_Expenses_Category_NotBlank",
                table: "Expenses");

            migrationBuilder.DropCheckConstraint(
                name: "CK_Expenses_Title_NotBlank",
                table: "Expenses");
        }
    }
}
