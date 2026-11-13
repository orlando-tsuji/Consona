using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Consona.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class RenomearDivisoes : Migration
    {
        private static readonly (string Antigo, string Novo)[] Renomeacoes =
        [
            ("DivisãoDosEstudantes", "Juventude_Soka"),
            ("DivisãoMasculinaDeJovens", "Juventude_Soka"),
            ("DivisãoFemininaDeJovens", "Juventude_Soka"),
            ("DivisãoSenior", "Divisao_Senior"),
            ("DivisãoFeminina", "Divisao_Feminina"),
        ];
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            foreach (var (antigo, novo) in Renomeacoes)
            {
                migrationBuilder.Sql($"UPDATE [Persons] SET [Division] = N'{novo}' WHERE [Division] = N'{antigo}';");
            }

            migrationBuilder.Sql("""
                    IF EXISTS (
                        SELECT 1 FROM [Persons]
                        WHERE [Division] NOT IN (N'Juventude_Soka', N'Divisao_Senior', N'Divisao_Feminina')
                    )
                    BEGIN
                        THROW 50002, N'Existem divisões com valores não reconhecidos.', 1;
                    END;
                    """);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            foreach (var (antigo, novo) in Renomeacoes)
            {
                migrationBuilder.Sql($"UPDATE [Persons] SET [Division] = N'{antigo}' WHERE [Division] = N'{novo}';");
            }
        }
    }
}
