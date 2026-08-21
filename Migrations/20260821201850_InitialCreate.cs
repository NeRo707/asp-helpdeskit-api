using System;
using System.Text.Json;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace HelpdeskIT.Api.Migrations {
  /// <inheritdoc />
  public partial class InitialCreate : Migration {
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder) {
      migrationBuilder.AlterDatabase()
          .Annotation("Npgsql:Enum:asset_status", "active,inactive,under_maintenance,decommissioned")
          .Annotation("Npgsql:Enum:entity_type", "computer,peripheral,network_device")
          .Annotation("Npgsql:Enum:network_device_type", "switch,router,firewall,access_point,modem,other")
          .Annotation("Npgsql:Enum:peripheral_type", "monitor,keyboard,mouse,printer,scanner,webcam,headset,usb_hub,docking_station,other")
          .Annotation("Npgsql:Enum:role", "admin,technician,user")
          .Annotation("Npgsql:Enum:ticket_priority", "low,medium,high,critical")
          .Annotation("Npgsql:Enum:ticket_status", "open,in_progress,on_hold,resolved,closed");

      migrationBuilder.CreateTable(
          name: "buildings",
          columns: table => new {
            id = table.Column<string>(type: "text", nullable: false),
            name = table.Column<string>(type: "text", nullable: false),
            address = table.Column<string>(type: "text", nullable: true),
            createdAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
            updatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
          },
          constraints: table => {
            table.PrimaryKey("PK_buildings", x => x.id);
          });

      migrationBuilder.CreateTable(
          name: "users",
          columns: table => new {
            id = table.Column<string>(type: "text", nullable: false),
            name = table.Column<string>(type: "text", nullable: false),
            email = table.Column<string>(type: "text", nullable: false),
            passwordHash = table.Column<string>(type: "text", nullable: false),
            role = table.Column<int>(type: "integer", nullable: false),
            isActive = table.Column<bool>(type: "boolean", nullable: false),
            createdAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
            updatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
          },
          constraints: table => {
            table.PrimaryKey("PK_users", x => x.id);
          });

      migrationBuilder.CreateTable(
          name: "rooms",
          columns: table => new {
            id = table.Column<string>(type: "text", nullable: false),
            buildingId = table.Column<string>(type: "text", nullable: false),
            name = table.Column<string>(type: "text", nullable: false),
            floor = table.Column<string>(type: "text", nullable: true),
            createdAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
            updatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
          },
          constraints: table => {
            table.PrimaryKey("PK_rooms", x => x.id);
            table.ForeignKey(
                      name: "FK_rooms_buildings_buildingId",
                      column: x => x.buildingId,
                      principalTable: "buildings",
                      principalColumn: "id",
                      onDelete: ReferentialAction.Cascade);
          });

      migrationBuilder.CreateTable(
          name: "asset_history",
          columns: table => new {
            id = table.Column<string>(type: "text", nullable: false),
            entityId = table.Column<string>(type: "text", nullable: false),
            entityType = table.Column<int>(type: "integer", nullable: false),
            action = table.Column<string>(type: "text", nullable: false),
            snapshot = table.Column<JsonDocument>(type: "jsonb", nullable: false),
            diff = table.Column<JsonDocument>(type: "jsonb", nullable: true),
            changedById = table.Column<string>(type: "text", nullable: false),
            changedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
          },
          constraints: table => {
            table.PrimaryKey("PK_asset_history", x => x.id);
            table.ForeignKey(
                      name: "FK_asset_history_users_changedById",
                      column: x => x.changedById,
                      principalTable: "users",
                      principalColumn: "id",
                      onDelete: ReferentialAction.Restrict);
          });

      migrationBuilder.CreateTable(
          name: "refresh_tokens",
          columns: table => new {
            id = table.Column<string>(type: "text", nullable: false),
            token = table.Column<string>(type: "text", nullable: false),
            userId = table.Column<string>(type: "text", nullable: false),
            expiresAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
            createdAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
          },
          constraints: table => {
            table.PrimaryKey("PK_refresh_tokens", x => x.id);
            table.ForeignKey(
                      name: "FK_refresh_tokens_users_userId",
                      column: x => x.userId,
                      principalTable: "users",
                      principalColumn: "id",
                      onDelete: ReferentialAction.Cascade);
          });

      migrationBuilder.CreateTable(
          name: "computers",
          columns: table => new {
            id = table.Column<string>(type: "text", nullable: false),
            roomId = table.Column<string>(type: "text", nullable: false),
            ownerId = table.Column<string>(type: "text", nullable: true),
            hostname = table.Column<string>(type: "text", nullable: false),
            ipAddress = table.Column<string>(type: "text", nullable: true),
            macAddress = table.Column<string>(type: "text", nullable: true),
            os = table.Column<string>(type: "text", nullable: true),
            osVersion = table.Column<string>(type: "text", nullable: true),
            cpu = table.Column<string>(type: "text", nullable: true),
            ramGb = table.Column<int>(type: "integer", nullable: true),
            storageGb = table.Column<int>(type: "integer", nullable: true),
            purchaseDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
            warrantyEnd = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
            status = table.Column<int>(type: "integer", nullable: false),
            notes = table.Column<string>(type: "text", nullable: true),
            createdAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
            updatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
          },
          constraints: table => {
            table.PrimaryKey("PK_computers", x => x.id);
            table.ForeignKey(
                      name: "FK_computers_rooms_roomId",
                      column: x => x.roomId,
                      principalTable: "rooms",
                      principalColumn: "id",
                      onDelete: ReferentialAction.Restrict);
            table.ForeignKey(
                      name: "FK_computers_users_ownerId",
                      column: x => x.ownerId,
                      principalTable: "users",
                      principalColumn: "id",
                      onDelete: ReferentialAction.SetNull);
          });

      migrationBuilder.CreateTable(
          name: "network_devices",
          columns: table => new {
            id = table.Column<string>(type: "text", nullable: false),
            roomId = table.Column<string>(type: "text", nullable: true),
            type = table.Column<int>(type: "integer", nullable: false),
            hostname = table.Column<string>(type: "text", nullable: true),
            ipAddress = table.Column<string>(type: "text", nullable: true),
            macAddress = table.Column<string>(type: "text", nullable: true),
            brand = table.Column<string>(type: "text", nullable: true),
            model = table.Column<string>(type: "text", nullable: true),
            serialNumber = table.Column<string>(type: "text", nullable: true),
            ports = table.Column<int>(type: "integer", nullable: true),
            status = table.Column<int>(type: "integer", nullable: false),
            purchaseDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
            warrantyEnd = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
            notes = table.Column<string>(type: "text", nullable: true),
            createdAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
            updatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
          },
          constraints: table => {
            table.PrimaryKey("PK_network_devices", x => x.id);
            table.ForeignKey(
                      name: "FK_network_devices_rooms_roomId",
                      column: x => x.roomId,
                      principalTable: "rooms",
                      principalColumn: "id",
                      onDelete: ReferentialAction.SetNull);
          });

      migrationBuilder.CreateTable(
          name: "peripherals",
          columns: table => new {
            id = table.Column<string>(type: "text", nullable: false),
            computerId = table.Column<string>(type: "text", nullable: true),
            roomId = table.Column<string>(type: "text", nullable: true),
            type = table.Column<int>(type: "integer", nullable: false),
            brand = table.Column<string>(type: "text", nullable: true),
            model = table.Column<string>(type: "text", nullable: true),
            serialNumber = table.Column<string>(type: "text", nullable: true),
            purchaseDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
            warrantyEnd = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
            status = table.Column<int>(type: "integer", nullable: false),
            notes = table.Column<string>(type: "text", nullable: true),
            createdAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
            updatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
          },
          constraints: table => {
            table.PrimaryKey("PK_peripherals", x => x.id);
            table.ForeignKey(
                      name: "FK_peripherals_computers_computerId",
                      column: x => x.computerId,
                      principalTable: "computers",
                      principalColumn: "id",
                      onDelete: ReferentialAction.SetNull);
            table.ForeignKey(
                      name: "FK_peripherals_rooms_roomId",
                      column: x => x.roomId,
                      principalTable: "rooms",
                      principalColumn: "id",
                      onDelete: ReferentialAction.SetNull);
          });

      migrationBuilder.CreateTable(
          name: "tickets",
          columns: table => new {
            id = table.Column<string>(type: "text", nullable: false),
            title = table.Column<string>(type: "text", nullable: false),
            description = table.Column<string>(type: "text", nullable: false),
            status = table.Column<int>(type: "integer", nullable: false),
            priority = table.Column<int>(type: "integer", nullable: false),
            reportedById = table.Column<string>(type: "text", nullable: false),
            assignedToId = table.Column<string>(type: "text", nullable: true),
            computerId = table.Column<string>(type: "text", nullable: true),
            resolvedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
            createdAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
            updatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
          },
          constraints: table => {
            table.PrimaryKey("PK_tickets", x => x.id);
            table.ForeignKey(
                      name: "FK_tickets_computers_computerId",
                      column: x => x.computerId,
                      principalTable: "computers",
                      principalColumn: "id",
                      onDelete: ReferentialAction.SetNull);
            table.ForeignKey(
                      name: "FK_tickets_users_assignedToId",
                      column: x => x.assignedToId,
                      principalTable: "users",
                      principalColumn: "id",
                      onDelete: ReferentialAction.SetNull);
            table.ForeignKey(
                      name: "FK_tickets_users_reportedById",
                      column: x => x.reportedById,
                      principalTable: "users",
                      principalColumn: "id",
                      onDelete: ReferentialAction.Restrict);
          });

      migrationBuilder.CreateTable(
          name: "ticket_comments",
          columns: table => new {
            id = table.Column<string>(type: "text", nullable: false),
            ticketId = table.Column<string>(type: "text", nullable: false),
            authorId = table.Column<string>(type: "text", nullable: false),
            body = table.Column<string>(type: "text", nullable: false),
            createdAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
            updatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
          },
          constraints: table => {
            table.PrimaryKey("PK_ticket_comments", x => x.id);
            table.ForeignKey(
                      name: "FK_ticket_comments_tickets_ticketId",
                      column: x => x.ticketId,
                      principalTable: "tickets",
                      principalColumn: "id",
                      onDelete: ReferentialAction.Cascade);
            table.ForeignKey(
                      name: "FK_ticket_comments_users_authorId",
                      column: x => x.authorId,
                      principalTable: "users",
                      principalColumn: "id",
                      onDelete: ReferentialAction.Restrict);
          });

      migrationBuilder.CreateIndex(
          name: "IX_asset_history_changedById",
          table: "asset_history",
          column: "changedById");

      migrationBuilder.CreateIndex(
          name: "IX_computers_hostname",
          table: "computers",
          column: "hostname",
          unique: true);

      migrationBuilder.CreateIndex(
          name: "IX_computers_ownerId",
          table: "computers",
          column: "ownerId");

      migrationBuilder.CreateIndex(
          name: "IX_computers_roomId",
          table: "computers",
          column: "roomId");

      migrationBuilder.CreateIndex(
          name: "IX_network_devices_hostname",
          table: "network_devices",
          column: "hostname",
          unique: true);

      migrationBuilder.CreateIndex(
          name: "IX_network_devices_roomId",
          table: "network_devices",
          column: "roomId");

      migrationBuilder.CreateIndex(
          name: "IX_network_devices_serialNumber",
          table: "network_devices",
          column: "serialNumber",
          unique: true);

      migrationBuilder.CreateIndex(
          name: "IX_peripherals_computerId",
          table: "peripherals",
          column: "computerId");

      migrationBuilder.CreateIndex(
          name: "IX_peripherals_roomId",
          table: "peripherals",
          column: "roomId");

      migrationBuilder.CreateIndex(
          name: "IX_peripherals_serialNumber",
          table: "peripherals",
          column: "serialNumber",
          unique: true);

      migrationBuilder.CreateIndex(
          name: "IX_refresh_tokens_token",
          table: "refresh_tokens",
          column: "token",
          unique: true);

      migrationBuilder.CreateIndex(
          name: "IX_refresh_tokens_userId",
          table: "refresh_tokens",
          column: "userId");

      migrationBuilder.CreateIndex(
          name: "IX_rooms_buildingId",
          table: "rooms",
          column: "buildingId");

      migrationBuilder.CreateIndex(
          name: "IX_ticket_comments_authorId",
          table: "ticket_comments",
          column: "authorId");

      migrationBuilder.CreateIndex(
          name: "IX_ticket_comments_ticketId",
          table: "ticket_comments",
          column: "ticketId");

      migrationBuilder.CreateIndex(
          name: "IX_tickets_assignedToId",
          table: "tickets",
          column: "assignedToId");

      migrationBuilder.CreateIndex(
          name: "IX_tickets_computerId",
          table: "tickets",
          column: "computerId");

      migrationBuilder.CreateIndex(
          name: "IX_tickets_reportedById",
          table: "tickets",
          column: "reportedById");

      migrationBuilder.CreateIndex(
          name: "IX_users_email",
          table: "users",
          column: "email",
          unique: true);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder) {
      migrationBuilder.DropTable(
          name: "asset_history");

      migrationBuilder.DropTable(
          name: "network_devices");

      migrationBuilder.DropTable(
          name: "peripherals");

      migrationBuilder.DropTable(
          name: "refresh_tokens");

      migrationBuilder.DropTable(
          name: "ticket_comments");

      migrationBuilder.DropTable(
          name: "tickets");

      migrationBuilder.DropTable(
          name: "computers");

      migrationBuilder.DropTable(
          name: "rooms");

      migrationBuilder.DropTable(
          name: "users");

      migrationBuilder.DropTable(
          name: "buildings");
    }
  }
}
