using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Newtonsoft.Json.Linq;

#nullable disable

namespace EmployeeHierarchy.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddLeaveTimesModels : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Positions_Departments_DepartmentId",
                table: "Positions");

            migrationBuilder.DropForeignKey(
                name: "FK_Positions_Positions_ParentId",
                table: "Positions");

            migrationBuilder.DropTable(
                name: "ActivityLogs");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Users",
                table: "Users");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Positions",
                table: "Positions");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Departments",
                table: "Departments");

            migrationBuilder.EnsureSchema(
                name: "employee_hierarchy");

            migrationBuilder.RenameTable(
                name: "Users",
                newName: "users",
                newSchema: "employee_hierarchy");

            migrationBuilder.RenameTable(
                name: "Positions",
                newName: "positions",
                newSchema: "employee_hierarchy");

            migrationBuilder.RenameTable(
                name: "Departments",
                newName: "departments",
                newSchema: "employee_hierarchy");

            migrationBuilder.RenameColumn(
                name: "Username",
                schema: "employee_hierarchy",
                table: "users",
                newName: "username");

            migrationBuilder.RenameColumn(
                name: "Role",
                schema: "employee_hierarchy",
                table: "users",
                newName: "role");

            migrationBuilder.RenameColumn(
                name: "Email",
                schema: "employee_hierarchy",
                table: "users",
                newName: "email");

            migrationBuilder.RenameColumn(
                name: "Id",
                schema: "employee_hierarchy",
                table: "users",
                newName: "id");

            migrationBuilder.RenameColumn(
                name: "PasswordHash",
                schema: "employee_hierarchy",
                table: "users",
                newName: "password_hash");

            migrationBuilder.RenameColumn(
                name: "CreatedAt",
                schema: "employee_hierarchy",
                table: "users",
                newName: "created_at");

            migrationBuilder.RenameColumn(
                name: "AdditionalData",
                schema: "employee_hierarchy",
                table: "users",
                newName: "additional_data");

            migrationBuilder.RenameIndex(
                name: "IX_Users_Username",
                schema: "employee_hierarchy",
                table: "users",
                newName: "IX_users_username");

            migrationBuilder.RenameIndex(
                name: "IX_Users_Email",
                schema: "employee_hierarchy",
                table: "users",
                newName: "IX_users_email");

            migrationBuilder.RenameColumn(
                name: "Name",
                schema: "employee_hierarchy",
                table: "positions",
                newName: "name");

            migrationBuilder.RenameColumn(
                name: "Description",
                schema: "employee_hierarchy",
                table: "positions",
                newName: "description");

            migrationBuilder.RenameColumn(
                name: "Id",
                schema: "employee_hierarchy",
                table: "positions",
                newName: "id");

            migrationBuilder.RenameColumn(
                name: "ParentName",
                schema: "employee_hierarchy",
                table: "positions",
                newName: "parent_name");

            migrationBuilder.RenameColumn(
                name: "ParentId",
                schema: "employee_hierarchy",
                table: "positions",
                newName: "parent_id");

            migrationBuilder.RenameColumn(
                name: "EmployeeName",
                schema: "employee_hierarchy",
                table: "positions",
                newName: "employee_name");

            migrationBuilder.RenameColumn(
                name: "DepartmentName",
                schema: "employee_hierarchy",
                table: "positions",
                newName: "department_name");

            migrationBuilder.RenameColumn(
                name: "DepartmentId",
                schema: "employee_hierarchy",
                table: "positions",
                newName: "department_id");

            migrationBuilder.RenameColumn(
                name: "CreatedAt",
                schema: "employee_hierarchy",
                table: "positions",
                newName: "created_at");

            migrationBuilder.RenameColumn(
                name: "AdditionalData",
                schema: "employee_hierarchy",
                table: "positions",
                newName: "additional_data");

            migrationBuilder.RenameIndex(
                name: "IX_Positions_ParentId",
                schema: "employee_hierarchy",
                table: "positions",
                newName: "IX_positions_parent_id");

            migrationBuilder.RenameIndex(
                name: "IX_Positions_DepartmentId",
                schema: "employee_hierarchy",
                table: "positions",
                newName: "IX_positions_department_id");

            migrationBuilder.RenameColumn(
                name: "Name",
                schema: "employee_hierarchy",
                table: "departments",
                newName: "name");

            migrationBuilder.RenameColumn(
                name: "Id",
                schema: "employee_hierarchy",
                table: "departments",
                newName: "id");

            migrationBuilder.RenameColumn(
                name: "CreatedAt",
                schema: "employee_hierarchy",
                table: "departments",
                newName: "created_at");

            migrationBuilder.RenameColumn(
                name: "AdditionalData",
                schema: "employee_hierarchy",
                table: "departments",
                newName: "additional_data");

            migrationBuilder.AddPrimaryKey(
                name: "PK_users",
                schema: "employee_hierarchy",
                table: "users",
                column: "id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_positions",
                schema: "employee_hierarchy",
                table: "positions",
                column: "id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_departments",
                schema: "employee_hierarchy",
                table: "departments",
                column: "id");

            migrationBuilder.CreateTable(
                name: "activity_logs",
                schema: "employee_hierarchy",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false, defaultValueSql: "gen_random_uuid()"),
                    title = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    message = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: false),
                    type = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    created_at = table.Column<DateTime>(type: "timestamp without time zone", nullable: false, defaultValueSql: "CURRENT_TIMESTAMP"),
                    additional_data = table.Column<JObject>(type: "jsonb", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_activity_logs", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "leave_requests",
                schema: "employee_hierarchy",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    employee_id = table.Column<Guid>(type: "uuid", nullable: false),
                    employee_name = table.Column<string>(type: "text", nullable: false),
                    position_name = table.Column<string>(type: "text", nullable: true),
                    department_id = table.Column<Guid>(type: "uuid", nullable: false),
                    department_name = table.Column<string>(type: "text", nullable: false),
                    leave_type = table.Column<string>(type: "text", nullable: false),
                    reason = table.Column<string>(type: "text", nullable: true),
                    duration_start_date = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    duration_end_date = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    duration_total_days = table.Column<double>(type: "double precision", nullable: false),
                    status = table.Column<string>(type: "text", nullable: false),
                    organization_id = table.Column<Guid>(type: "uuid", nullable: false),
                    organization_name = table.Column<string>(type: "text", nullable: false),
                    timestamp = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    last_modified_date = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    comments = table.Column<string>(type: "text", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_leave_requests", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "leave_approvals",
                schema: "employee_hierarchy",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    leave_request_id = table.Column<Guid>(type: "uuid", nullable: false),
                    approver_id = table.Column<Guid>(type: "uuid", nullable: false),
                    approver_name = table.Column<string>(type: "text", nullable: false),
                    status = table.Column<string>(type: "text", nullable: false),
                    comments = table.Column<string>(type: "text", nullable: true),
                    approval_level = table.Column<int>(type: "integer", nullable: false),
                    action_date = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    timestamp = table.Column<DateTime>(type: "timestamp without time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_leave_approvals", x => x.id);
                    table.ForeignKey(
                        name: "FK_leave_approvals_leave_requests_leave_request_id",
                        column: x => x.leave_request_id,
                        principalSchema: "employee_hierarchy",
                        principalTable: "leave_requests",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_leave_approvals_leave_request_id",
                schema: "employee_hierarchy",
                table: "leave_approvals",
                column: "leave_request_id");

            migrationBuilder.AddForeignKey(
                name: "FK_positions_departments_department_id",
                schema: "employee_hierarchy",
                table: "positions",
                column: "department_id",
                principalSchema: "employee_hierarchy",
                principalTable: "departments",
                principalColumn: "id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_positions_positions_parent_id",
                schema: "employee_hierarchy",
                table: "positions",
                column: "parent_id",
                principalSchema: "employee_hierarchy",
                principalTable: "positions",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_positions_departments_department_id",
                schema: "employee_hierarchy",
                table: "positions");

            migrationBuilder.DropForeignKey(
                name: "FK_positions_positions_parent_id",
                schema: "employee_hierarchy",
                table: "positions");

            migrationBuilder.DropTable(
                name: "activity_logs",
                schema: "employee_hierarchy");

            migrationBuilder.DropTable(
                name: "leave_approvals",
                schema: "employee_hierarchy");

            migrationBuilder.DropTable(
                name: "leave_requests",
                schema: "employee_hierarchy");

            migrationBuilder.DropPrimaryKey(
                name: "PK_users",
                schema: "employee_hierarchy",
                table: "users");

            migrationBuilder.DropPrimaryKey(
                name: "PK_positions",
                schema: "employee_hierarchy",
                table: "positions");

            migrationBuilder.DropPrimaryKey(
                name: "PK_departments",
                schema: "employee_hierarchy",
                table: "departments");

            migrationBuilder.RenameTable(
                name: "users",
                schema: "employee_hierarchy",
                newName: "Users");

            migrationBuilder.RenameTable(
                name: "positions",
                schema: "employee_hierarchy",
                newName: "Positions");

            migrationBuilder.RenameTable(
                name: "departments",
                schema: "employee_hierarchy",
                newName: "Departments");

            migrationBuilder.RenameColumn(
                name: "username",
                table: "Users",
                newName: "Username");

            migrationBuilder.RenameColumn(
                name: "role",
                table: "Users",
                newName: "Role");

            migrationBuilder.RenameColumn(
                name: "email",
                table: "Users",
                newName: "Email");

            migrationBuilder.RenameColumn(
                name: "id",
                table: "Users",
                newName: "Id");

            migrationBuilder.RenameColumn(
                name: "password_hash",
                table: "Users",
                newName: "PasswordHash");

            migrationBuilder.RenameColumn(
                name: "created_at",
                table: "Users",
                newName: "CreatedAt");

            migrationBuilder.RenameColumn(
                name: "additional_data",
                table: "Users",
                newName: "AdditionalData");

            migrationBuilder.RenameIndex(
                name: "IX_users_username",
                table: "Users",
                newName: "IX_Users_Username");

            migrationBuilder.RenameIndex(
                name: "IX_users_email",
                table: "Users",
                newName: "IX_Users_Email");

            migrationBuilder.RenameColumn(
                name: "name",
                table: "Positions",
                newName: "Name");

            migrationBuilder.RenameColumn(
                name: "description",
                table: "Positions",
                newName: "Description");

            migrationBuilder.RenameColumn(
                name: "id",
                table: "Positions",
                newName: "Id");

            migrationBuilder.RenameColumn(
                name: "parent_name",
                table: "Positions",
                newName: "ParentName");

            migrationBuilder.RenameColumn(
                name: "parent_id",
                table: "Positions",
                newName: "ParentId");

            migrationBuilder.RenameColumn(
                name: "employee_name",
                table: "Positions",
                newName: "EmployeeName");

            migrationBuilder.RenameColumn(
                name: "department_name",
                table: "Positions",
                newName: "DepartmentName");

            migrationBuilder.RenameColumn(
                name: "department_id",
                table: "Positions",
                newName: "DepartmentId");

            migrationBuilder.RenameColumn(
                name: "created_at",
                table: "Positions",
                newName: "CreatedAt");

            migrationBuilder.RenameColumn(
                name: "additional_data",
                table: "Positions",
                newName: "AdditionalData");

            migrationBuilder.RenameIndex(
                name: "IX_positions_parent_id",
                table: "Positions",
                newName: "IX_Positions_ParentId");

            migrationBuilder.RenameIndex(
                name: "IX_positions_department_id",
                table: "Positions",
                newName: "IX_Positions_DepartmentId");

            migrationBuilder.RenameColumn(
                name: "name",
                table: "Departments",
                newName: "Name");

            migrationBuilder.RenameColumn(
                name: "id",
                table: "Departments",
                newName: "Id");

            migrationBuilder.RenameColumn(
                name: "created_at",
                table: "Departments",
                newName: "CreatedAt");

            migrationBuilder.RenameColumn(
                name: "additional_data",
                table: "Departments",
                newName: "AdditionalData");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Users",
                table: "Users",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Positions",
                table: "Positions",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Departments",
                table: "Departments",
                column: "Id");

            migrationBuilder.CreateTable(
                name: "ActivityLogs",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false, defaultValueSql: "gen_random_uuid()"),
                    AdditionalData = table.Column<JObject>(type: "jsonb", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "timestamp without time zone", nullable: false, defaultValueSql: "CURRENT_TIMESTAMP"),
                    Message = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: false),
                    Title = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    Type = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ActivityLogs", x => x.Id);
                });

            migrationBuilder.AddForeignKey(
                name: "FK_Positions_Departments_DepartmentId",
                table: "Positions",
                column: "DepartmentId",
                principalTable: "Departments",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Positions_Positions_ParentId",
                table: "Positions",
                column: "ParentId",
                principalTable: "Positions",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
