using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace soft98Asp.Migrations
{
    /// <inheritdoc />
    public partial class initialmigration : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Posts",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    headText = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    title = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    feature1 = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    feature2 = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    feature3 = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    feature4 = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    feature5 = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    imageUrl = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Posts", x => x.Id);
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Posts");
        }
    }
}
