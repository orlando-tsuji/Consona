using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Consona.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AjusteEntidadePerson : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Members_PersonId",
                table: "Members");

            migrationBuilder.DropColumn(
                name: "Division",
                table: "Members");

            migrationBuilder.AddColumn<string>(
                name: "Division",
                table: "Persons",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: true);

            migrationBuilder.Sql("""
                UPDATE [Persons]
                SET [Division] = N'DivisãoMasculinaDeJovens'
                WHERE [Id] = '91494FDE-05E3-4B67-954D-00580AB36409';
                """);

            migrationBuilder.Sql("""
                IF EXISTS (
                    SELECT 1
                    FROM [Persons]
                    WHERE [Division] IS NULL
                )
                BEGIN
                    THROW 50001,
                        N'Existem pessoas sem divisão. Complete o preenchimento antes de continuar.',
                        1;
                END;
                """);

            migrationBuilder.AlterColumn<string>(
                name: "Division",
                table: "Persons",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(50)",
                oldMaxLength: 50,
                oldNullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Members_PersonId",
                table: "Members",
                column: "PersonId",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Members_PersonId",
                table: "Members");

            migrationBuilder.DropColumn(
                name: "Division",
                table: "Persons");

            migrationBuilder.AddColumn<string>(
                name: "Division",
                table: "Members",
                type: "nvarchar(20)",
                maxLength: 20,
                nullable: false,
                defaultValue: "");

            migrationBuilder.CreateIndex(
                name: "IX_Members_PersonId",
                table: "Members",
                column: "PersonId");
        }
    }
}
