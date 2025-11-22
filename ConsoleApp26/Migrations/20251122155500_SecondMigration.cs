using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ConsoleApp26.Migrations
{
    /// <inheritdoc />
    public partial class SecondMigration : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "AirlineID",
                table: "Transaction",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "AircraftID",
                table: "Route",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "AirlineID",
                table: "Employee",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "AircraftID",
                table: "Crew",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "AirlineID",
                table: "Aircraft",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "RouteID",
                table: "Aircraft",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddPrimaryKey(
                name: "PK_Crew",
                table: "Crew",
                column: "AircraftID");

            migrationBuilder.CreateTable(
                name: "AirCraft_Route_Assignments",
                columns: table => new
                {
                    AircraftID = table.Column<int>(type: "int", nullable: false),
                    Num_Of_Passengers = table.Column<int>(type: "int", nullable: false),
                    Price = table.Column<decimal>(type: "decimal(10,2)", nullable: false),
                    Arrival = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Departure = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Duration = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    RouteID = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AirCraft_Route_Assignments", x => x.AircraftID);
                    table.ForeignKey(
                        name: "FK_AirCraft_Route_Assignments_Aircraft_AircraftID",
                        column: x => x.AircraftID,
                        principalTable: "Aircraft",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_AirCraft_Route_Assignments_Route_RouteID",
                        column: x => x.RouteID,
                        principalTable: "Route",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AircraftRoute",
                columns: table => new
                {
                    aircraftsid = table.Column<int>(type: "int", nullable: false),
                    routesid = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AircraftRoute", x => new { x.aircraftsid, x.routesid });
                    table.ForeignKey(
                        name: "FK_AircraftRoute_Aircraft_aircraftsid",
                        column: x => x.aircraftsid,
                        principalTable: "Aircraft",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_AircraftRoute_Route_routesid",
                        column: x => x.routesid,
                        principalTable: "Route",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Transaction_AirlineID",
                table: "Transaction",
                column: "AirlineID");

            migrationBuilder.CreateIndex(
                name: "IX_Employee_AirlineID",
                table: "Employee",
                column: "AirlineID");

            migrationBuilder.CreateIndex(
                name: "IX_Aircraft_AirlineID",
                table: "Aircraft",
                column: "AirlineID");

            migrationBuilder.CreateIndex(
                name: "IX_AirCraft_Route_Assignments_RouteID",
                table: "AirCraft_Route_Assignments",
                column: "RouteID");

            migrationBuilder.CreateIndex(
                name: "IX_AircraftRoute_routesid",
                table: "AircraftRoute",
                column: "routesid");

            migrationBuilder.AddForeignKey(
                name: "FK_Aircraft_Airline_AirlineID",
                table: "Aircraft",
                column: "AirlineID",
                principalTable: "Airline",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Crew_Aircraft_AircraftID",
                table: "Crew",
                column: "AircraftID",
                principalTable: "Aircraft",
                principalColumn: "id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Employee_Airline_AirlineID",
                table: "Employee",
                column: "AirlineID",
                principalTable: "Airline",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Transaction_Airline_AirlineID",
                table: "Transaction",
                column: "AirlineID",
                principalTable: "Airline",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Aircraft_Airline_AirlineID",
                table: "Aircraft");

            migrationBuilder.DropForeignKey(
                name: "FK_Crew_Aircraft_AircraftID",
                table: "Crew");

            migrationBuilder.DropForeignKey(
                name: "FK_Employee_Airline_AirlineID",
                table: "Employee");

            migrationBuilder.DropForeignKey(
                name: "FK_Transaction_Airline_AirlineID",
                table: "Transaction");

            migrationBuilder.DropTable(
                name: "AirCraft_Route_Assignments");

            migrationBuilder.DropTable(
                name: "AircraftRoute");

            migrationBuilder.DropIndex(
                name: "IX_Transaction_AirlineID",
                table: "Transaction");

            migrationBuilder.DropIndex(
                name: "IX_Employee_AirlineID",
                table: "Employee");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Crew",
                table: "Crew");

            migrationBuilder.DropIndex(
                name: "IX_Aircraft_AirlineID",
                table: "Aircraft");

            migrationBuilder.DropColumn(
                name: "AirlineID",
                table: "Transaction");

            migrationBuilder.DropColumn(
                name: "AircraftID",
                table: "Route");

            migrationBuilder.DropColumn(
                name: "AirlineID",
                table: "Employee");

            migrationBuilder.DropColumn(
                name: "AircraftID",
                table: "Crew");

            migrationBuilder.DropColumn(
                name: "AirlineID",
                table: "Aircraft");

            migrationBuilder.DropColumn(
                name: "RouteID",
                table: "Aircraft");
        }
    }
}
