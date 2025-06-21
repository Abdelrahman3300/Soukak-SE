using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace graduation.Migrations
{
    /// <inheritdoc />
    public partial class RebuildProducts : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "IconLocation",
                table: "Stores",
                newName: "Password");

            migrationBuilder.AddColumn<string>(
                name: "LinkLocation",
                table: "Stores",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "IdStore",
                table: "Products",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateTable(
                name: "Users",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Email = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Password = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Type = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Users", x => x.Id);
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Users");

            migrationBuilder.DropColumn(
                name: "LinkLocation",
                table: "Stores");

            migrationBuilder.DropColumn(
                name: "IdStore",
                table: "Products");

            migrationBuilder.RenameColumn(
                name: "Password",
                table: "Stores",
                newName: "IconLocation");
        }
    }
}
