using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TicketTrail.Data.Migration
{
    /// <inheritdoc />
    public partial class AddNewFieldDataToIncidentTable : Microsoft.EntityFrameworkCore.Migrations.Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Data",
                table: "Incidents",
                type: "text",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Data",
                table: "Incidents");
        }
    }
}
