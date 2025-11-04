using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EventEase.Web.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate6 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropPrimaryKey(
                name: "PK_VisitorList",
                table: "VisitorList");

            migrationBuilder.AlterColumn<string>(
                name: "VisitorName",
                table: "VisitorList",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(450)");

            migrationBuilder.AddColumn<int>(
                name: "Id",
                table: "VisitorList",
                type: "int",
                nullable: false,
                defaultValue: 0)
                .Annotation("SqlServer:Identity", "1, 1");

            migrationBuilder.AddPrimaryKey(
                name: "PK_VisitorList",
                table: "VisitorList",
                column: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropPrimaryKey(
                name: "PK_VisitorList",
                table: "VisitorList");

            migrationBuilder.DropColumn(
                name: "Id",
                table: "VisitorList");

            migrationBuilder.AlterColumn<string>(
                name: "VisitorName",
                table: "VisitorList",
                type: "nvarchar(450)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AddPrimaryKey(
                name: "PK_VisitorList",
                table: "VisitorList",
                column: "VisitorName");
        }
    }
}
