using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace WeddingApi.Migrations;

/// <inheritdoc />
public partial class _20261219120248_InitialCreate : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "GuestGroups",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                Name = table.Column<string>(type: "nvarchar(max)", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_GuestGroups", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "Guests",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                Email = table.Column<string>(type: "nvarchar(max)", nullable: false),
                IsAttending = table.Column<bool>(type: "bit", nullable: false),
                DietaryRestrictions = table.Column<string>(type: "nvarchar(max)", nullable: true),
                GuestGroupId = table.Column<int>(type: "int", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Guests", x => x.Id);
                table.ForeignKey(
                    name: "FK_Guests_GuestGroups_GuestGroupId",
                    column: x => x.GuestGroupId,
                    principalTable: "GuestGroups",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateIndex(
            name: "IX_Guests_GuestGroupId",
            table: "Guests",
            column: "GuestGroupId");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "Guests");

        migrationBuilder.DropTable(
            name: "GuestGroups");
    }
}
