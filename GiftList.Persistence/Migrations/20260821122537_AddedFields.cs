using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace GiftList.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddedFields : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "GiftListId",
                table: "Group",
                newName: "OwnerId");

            migrationBuilder.RenameIndex(
                name: "IX_Group_GiftListId",
                table: "Group",
                newName: "IX_Group_OwnerId");

            migrationBuilder.AddColumn<string>(
                name: "Name",
                table: "Group",
                type: "character varying(150)",
                maxLength: 150,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<Guid>(
                name: "GroupId",
                table: "GiftList",
                type: "uuid",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_GiftList_GroupId",
                table: "GiftList",
                column: "GroupId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_GiftList_GroupId",
                table: "GiftList");

            migrationBuilder.DropColumn(
                name: "Name",
                table: "Group");

            migrationBuilder.DropColumn(
                name: "GroupId",
                table: "GiftList");

            migrationBuilder.RenameColumn(
                name: "OwnerId",
                table: "Group",
                newName: "GiftListId");

            migrationBuilder.RenameIndex(
                name: "IX_Group_OwnerId",
                table: "Group",
                newName: "IX_Group_GiftListId");
        }
    }
}
