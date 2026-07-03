using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EmployeeHierarchy.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class RemoveOrganizationFromLeaveRequests : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "organization_id",
                schema: "employee_hierarchy",
                table: "leave_requests");

            migrationBuilder.DropColumn(
                name: "organization_name",
                schema: "employee_hierarchy",
                table: "leave_requests");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<Guid>(
                name: "organization_id",
                schema: "employee_hierarchy",
                table: "leave_requests",
                type: "uuid",
                nullable: false,
                defaultValue: Guid.Empty);

            migrationBuilder.AddColumn<string>(
                name: "organization_name",
                schema: "employee_hierarchy",
                table: "leave_requests",
                type: "text",
                nullable: false,
                defaultValue: "");
        }
    }
}
