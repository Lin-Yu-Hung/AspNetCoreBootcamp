using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Stage2_Lesson.Migrations
{
    /// <inheritdoc />
    public partial class UseSnakeCase : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_TicketZones_Events_EventId",
                table: "TicketZones");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Events",
                table: "Events");

            migrationBuilder.DropPrimaryKey(
                name: "PK_TicketZones",
                table: "TicketZones");

            migrationBuilder.RenameTable(
                name: "Events",
                newName: "events");

            migrationBuilder.RenameTable(
                name: "TicketZones",
                newName: "ticket_zones");

            migrationBuilder.RenameColumn(
                name: "Title",
                table: "events",
                newName: "title");

            migrationBuilder.RenameColumn(
                name: "Id",
                table: "events",
                newName: "id");

            migrationBuilder.RenameColumn(
                name: "StartTime",
                table: "events",
                newName: "start_time");

            migrationBuilder.RenameColumn(
                name: "Price",
                table: "ticket_zones",
                newName: "price");

            migrationBuilder.RenameColumn(
                name: "Name",
                table: "ticket_zones",
                newName: "name");

            migrationBuilder.RenameColumn(
                name: "Id",
                table: "ticket_zones",
                newName: "id");

            migrationBuilder.RenameColumn(
                name: "TotalQty",
                table: "ticket_zones",
                newName: "total_qty");

            migrationBuilder.RenameColumn(
                name: "RemainingQty",
                table: "ticket_zones",
                newName: "remaining_qty");

            migrationBuilder.RenameColumn(
                name: "EventId",
                table: "ticket_zones",
                newName: "event_id");

            migrationBuilder.RenameIndex(
                name: "IX_TicketZones_EventId",
                table: "ticket_zones",
                newName: "ix_ticket_zones_event_id");

            migrationBuilder.AddPrimaryKey(
                name: "pk_events",
                table: "events",
                column: "id");

            migrationBuilder.AddPrimaryKey(
                name: "pk_ticket_zones",
                table: "ticket_zones",
                column: "id");

            migrationBuilder.AddForeignKey(
                name: "fk_ticket_zones_events_event_id",
                table: "ticket_zones",
                column: "event_id",
                principalTable: "events",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "fk_ticket_zones_events_event_id",
                table: "ticket_zones");

            migrationBuilder.DropPrimaryKey(
                name: "pk_events",
                table: "events");

            migrationBuilder.DropPrimaryKey(
                name: "pk_ticket_zones",
                table: "ticket_zones");

            migrationBuilder.RenameTable(
                name: "events",
                newName: "Events");

            migrationBuilder.RenameTable(
                name: "ticket_zones",
                newName: "TicketZones");

            migrationBuilder.RenameColumn(
                name: "title",
                table: "Events",
                newName: "Title");

            migrationBuilder.RenameColumn(
                name: "id",
                table: "Events",
                newName: "Id");

            migrationBuilder.RenameColumn(
                name: "start_time",
                table: "Events",
                newName: "StartTime");

            migrationBuilder.RenameColumn(
                name: "price",
                table: "TicketZones",
                newName: "Price");

            migrationBuilder.RenameColumn(
                name: "name",
                table: "TicketZones",
                newName: "Name");

            migrationBuilder.RenameColumn(
                name: "id",
                table: "TicketZones",
                newName: "Id");

            migrationBuilder.RenameColumn(
                name: "total_qty",
                table: "TicketZones",
                newName: "TotalQty");

            migrationBuilder.RenameColumn(
                name: "remaining_qty",
                table: "TicketZones",
                newName: "RemainingQty");

            migrationBuilder.RenameColumn(
                name: "event_id",
                table: "TicketZones",
                newName: "EventId");

            migrationBuilder.RenameIndex(
                name: "ix_ticket_zones_event_id",
                table: "TicketZones",
                newName: "IX_TicketZones_EventId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Events",
                table: "Events",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_TicketZones",
                table: "TicketZones",
                column: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_TicketZones_Events_EventId",
                table: "TicketZones",
                column: "EventId",
                principalTable: "Events",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
