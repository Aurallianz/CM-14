using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Content.Server.Database.Migrations.Sqlite
{
    /// <inheritdoc />
    public partial class RMCTicket : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "rmc_ticket",
                columns: table => new
                {
                    rmc_ticket_id = table.Column<Guid>(type: "TEXT", nullable: false),
                    subject = table.Column<string>(type: "TEXT", nullable: true),
                    description = table.Column<string>(type: "TEXT", nullable: true),
                    types = table.Column<string>(type: "TEXT", nullable: false),
                    priority = table.Column<int>(type: "INTEGER", nullable: false),
                    resolution = table.Column<int>(type: "INTEGER", nullable: false),
                    created_at = table.Column<DateTime>(type: "TEXT", nullable: false),
                    updated_at = table.Column<DateTime>(type: "TEXT", nullable: false),
                    resolved_at = table.Column<DateTime>(type: "TEXT", nullable: true),
                    player_ids = table.Column<string>(type: "TEXT", nullable: false),
                    agent_ids = table.Column<string>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_rmc_ticket", x => x.rmc_ticket_id);
                });

            migrationBuilder.CreateTable(
                name: "player_rmc_ticket",
                columns: table => new
                {
                    player_tickets_id = table.Column<Guid>(type: "TEXT", nullable: false),
                    players_id = table.Column<int>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_player_rmc_ticket", x => new { x.player_tickets_id, x.players_id });
                    table.ForeignKey(
                        name: "FK_player_rmc_ticket_player_players_id",
                        column: x => x.players_id,
                        principalTable: "player",
                        principalColumn: "player_id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_player_rmc_ticket_rmc_ticket_player_tickets_id",
                        column: x => x.player_tickets_id,
                        principalTable: "rmc_ticket",
                        principalColumn: "rmc_ticket_id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "player_rmc_ticket1",
                columns: table => new
                {
                    agent_tickets_id = table.Column<Guid>(type: "TEXT", nullable: false),
                    agents_id = table.Column<int>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_player_rmc_ticket1", x => new { x.agent_tickets_id, x.agents_id });
                    table.ForeignKey(
                        name: "FK_player_rmc_ticket1_player_agents_id",
                        column: x => x.agents_id,
                        principalTable: "player",
                        principalColumn: "player_id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_player_rmc_ticket1_rmc_ticket_agent_tickets_id",
                        column: x => x.agent_tickets_id,
                        principalTable: "rmc_ticket",
                        principalColumn: "rmc_ticket_id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "rmc_ticket_message",
                columns: table => new
                {
                    rmc_ticket_message_id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    player_id = table.Column<Guid>(type: "TEXT", nullable: false),
                    ticket_id = table.Column<Guid>(type: "TEXT", nullable: false),
                    created_at = table.Column<DateTime>(type: "TEXT", nullable: false),
                    message_for = table.Column<int>(type: "INTEGER", nullable: false),
                    message = table.Column<string>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_rmc_ticket_message", x => x.rmc_ticket_message_id);
                    table.ForeignKey(
                        name: "FK_rmc_ticket_message_player_player_id",
                        column: x => x.player_id,
                        principalTable: "player",
                        principalColumn: "user_id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_rmc_ticket_message_rmc_ticket_ticket_id",
                        column: x => x.ticket_id,
                        principalTable: "rmc_ticket",
                        principalColumn: "rmc_ticket_id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_player_rmc_ticket_players_id",
                table: "player_rmc_ticket",
                column: "players_id");

            migrationBuilder.CreateIndex(
                name: "IX_player_rmc_ticket1_agents_id",
                table: "player_rmc_ticket1",
                column: "agents_id");

            migrationBuilder.CreateIndex(
                name: "IX_rmc_ticket_message_player_id",
                table: "rmc_ticket_message",
                column: "player_id");

            migrationBuilder.CreateIndex(
                name: "IX_rmc_ticket_message_ticket_id",
                table: "rmc_ticket_message",
                column: "ticket_id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "player_rmc_ticket");

            migrationBuilder.DropTable(
                name: "player_rmc_ticket1");

            migrationBuilder.DropTable(
                name: "rmc_ticket_message");

            migrationBuilder.DropTable(
                name: "rmc_ticket");
        }
    }
}
