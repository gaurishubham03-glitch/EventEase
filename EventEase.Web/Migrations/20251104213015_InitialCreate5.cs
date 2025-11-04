using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EventEase.Web.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate5 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "VisitorList",
                columns: table => new
                {
                    VisitorName = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    VisitorContact = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    VisitorEmail = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_VisitorList", x => x.VisitorName);
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "VisitorList");
        }
    }
}
