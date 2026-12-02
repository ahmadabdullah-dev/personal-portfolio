using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace API.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class Mig_6 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_TranslationSamples_Translations_TranslationId",
                table: "TranslationSamples");

            migrationBuilder.AlterColumn<string>(
                name: "TranslationId",
                table: "TranslationSamples",
                type: "text",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "text");

            migrationBuilder.AddForeignKey(
                name: "FK_TranslationSamples_Translations_TranslationId",
                table: "TranslationSamples",
                column: "TranslationId",
                principalTable: "Translations",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_TranslationSamples_Translations_TranslationId",
                table: "TranslationSamples");

            migrationBuilder.AlterColumn<string>(
                name: "TranslationId",
                table: "TranslationSamples",
                type: "text",
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "text",
                oldNullable: true);

            migrationBuilder.AddForeignKey(
                name: "FK_TranslationSamples_Translations_TranslationId",
                table: "TranslationSamples",
                column: "TranslationId",
                principalTable: "Translations",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
