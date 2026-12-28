using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace GestaoAlojamentos.Data.Migrations
{
    /// <inheritdoc />
    public partial class ItensReservaECategoriaAtiva : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "Ativo",
                table: "Categorias",
                type: "bit",
                nullable: false,
                defaultValue: true);

            migrationBuilder.CreateTable(
                name: "ItensReserva",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ReservaId = table.Column<int>(type: "int", nullable: false),
                    AlojamentoId = table.Column<int>(type: "int", nullable: false),
                    Quantidade = table.Column<int>(type: "int", nullable: false),
                    PrecoNoite = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    Desconto = table.Column<decimal>(type: "decimal(5,2)", nullable: false),
                    Total = table.Column<decimal>(type: "decimal(18,2)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ItensReserva", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ItensReserva_Alojamentos_AlojamentoId",
                        column: x => x.AlojamentoId,
                        principalTable: "Alojamentos",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ItensReserva_Reservas_ReservaId",
                        column: x => x.ReservaId,
                        principalTable: "Reservas",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_ItensReserva_AlojamentoId",
                table: "ItensReserva",
                column: "AlojamentoId");

            migrationBuilder.CreateIndex(
                name: "IX_ItensReserva_ReservaId_AlojamentoId",
                table: "ItensReserva",
                columns: new[] { "ReservaId", "AlojamentoId" },
                unique: true);

            // Escrito à mão: passa os dados das reservas que já existem para a tabela nova,
            // ANTES de apagar as colunas antigas. Assim não se perde nenhuma reserva.
            migrationBuilder.Sql(@"
                INSERT INTO ItensReserva (ReservaId, AlojamentoId, Quantidade, PrecoNoite, Desconto, Total)
                SELECT Id, AlojamentoId, Quantidade, PrecoNoite, Desconto, Total FROM Reservas");

            migrationBuilder.DropForeignKey(
                name: "FK_Reservas_Alojamentos_AlojamentoId",
                table: "Reservas");

            migrationBuilder.DropIndex(
                name: "IX_Reservas_AlojamentoId",
                table: "Reservas");

            migrationBuilder.DropColumn(
                name: "AlojamentoId",
                table: "Reservas");

            migrationBuilder.DropColumn(
                name: "Desconto",
                table: "Reservas");

            migrationBuilder.DropColumn(
                name: "PrecoNoite",
                table: "Reservas");

            migrationBuilder.DropColumn(
                name: "Quantidade",
                table: "Reservas");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ItensReserva");

            migrationBuilder.DropColumn(
                name: "Ativo",
                table: "Categorias");

            migrationBuilder.AddColumn<int>(
                name: "AlojamentoId",
                table: "Reservas",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<decimal>(
                name: "Desconto",
                table: "Reservas",
                type: "decimal(5,2)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<decimal>(
                name: "PrecoNoite",
                table: "Reservas",
                type: "decimal(18,2)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<int>(
                name: "Quantidade",
                table: "Reservas",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateIndex(
                name: "IX_Reservas_AlojamentoId",
                table: "Reservas",
                column: "AlojamentoId");

            migrationBuilder.AddForeignKey(
                name: "FK_Reservas_Alojamentos_AlojamentoId",
                table: "Reservas",
                column: "AlojamentoId",
                principalTable: "Alojamentos",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
