using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TicketTrail.Data.Migration
{
    /// <inheritdoc />
    public partial class AddAssignedUsersColumnToTicketTable : Microsoft.EntityFrameworkCore.Migrations.Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "TicketUsers",
                columns: table => new
                {
                    AssignedUsersId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    TicketsId = table.Column<long>(type: "bigint", nullable: false),
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TicketUsers", x => new { x.AssignedUsersId, x.TicketsId });
                    table.ForeignKey(
                        name: "FK_TicketUsers_AspNetUsers_AssignedUsersId",
                        column: x => x.AssignedUsersId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_TicketUsers_Tickets_TicketsId",
                        column: x => x.TicketsId,
                        principalTable: "Tickets",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_TicketUsers_TicketsId",
                table: "TicketUsers",
                column: "TicketsId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "TicketUsers");
        }
    }
}
