using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace Order.Api.Migrations
{
    public partial class AddOrderBatchFiles : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "OrderBatchFiles",
                columns: table => new
                {
                    BatchFileId = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    SerialNumber = table.Column<string>(nullable: false),
                    CreatedDate = table.Column<DateTime>(nullable: false, defaultValueSql: "GETDATE()")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_OrderBatchFiles", x => x.BatchFileId);
                });

            migrationBuilder.AddColumn<int>(
                name: "BatchFileId",
                table: "OrderHeaders",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_OrderHeaders_BatchFileId",
                table: "OrderHeaders",
                column: "BatchFileId");

            migrationBuilder.AddForeignKey(
                name: "FK_OrderHeaders_OrderBatchFiles",
                table: "OrderHeaders",
                column: "BatchFileId",
                principalTable: "OrderBatchFiles",
                principalColumn: "BatchFileId",
                onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_OrderHeaders_OrderBatchFiles",
                table: "OrderHeaders");

            migrationBuilder.DropIndex(
                name: "IX_OrderHeaders_BatchFileId",
                table: "OrderHeaders");

            migrationBuilder.DropColumn(
                name: "BatchFileId",
                table: "OrderHeaders");

            migrationBuilder.DropTable(
                name: "OrderBatchFiles");
        }
    }
}
