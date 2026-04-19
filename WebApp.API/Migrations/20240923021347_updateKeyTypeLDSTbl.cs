using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace WebApp.API.Migrations
{
    /// <inheritdoc />
    public partial class updateKeyTypeLDSTbl : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropPrimaryKey("PK_LineDiagramSchedules", "LineDiagramSchedules");

            migrationBuilder.AlterColumn<long>(
                name: "Id",
                table: "LineDiagramSchedules",
                type: "bigint",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "int")
                .Annotation("SqlServer:Identity", "1, 1")
                .OldAnnotation("SqlServer:Identity", "1, 1");

            migrationBuilder.AddPrimaryKey("PK_LineDiagramSchedules", "LineDiagramSchedules", "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropPrimaryKey("PK_LineDiagramSchedules", "LineDiagramSchedules");

            migrationBuilder.AlterColumn<int>(
                name: "Id",
                table: "LineDiagramSchedules",
                type: "int",
                nullable: false,
                oldClrType: typeof(long),
                oldType: "bigint")
                .Annotation("SqlServer:Identity", "1, 1")
                .OldAnnotation("SqlServer:Identity", "1, 1");

            migrationBuilder.AddPrimaryKey("PK_LineDiagramSchedules", "LineDiagramSchedules", "Id");
        }
    }
}
