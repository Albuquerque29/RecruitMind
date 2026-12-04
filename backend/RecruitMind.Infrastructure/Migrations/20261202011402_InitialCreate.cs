using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace RecruitMind.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "candidato",
                columns: table => new
                {
                    candidato_id = table.Column<Guid>(type: "uuid", nullable: false),
                    nome = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: false),
                    email = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: true),
                    telefone = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: true),
                    criado_em = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_candidato", x => x.candidato_id);
                });

            migrationBuilder.CreateTable(
                name: "empresa",
                columns: table => new
                {
                    empresa_id = table.Column<Guid>(type: "uuid", nullable: false),
                    nome = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: false),
                    cnpj = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    email = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: true),
                    telefone = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: true),
                    criada_em = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_empresa", x => x.empresa_id);
                });

            migrationBuilder.CreateTable(
                name: "curriculo",
                columns: table => new
                {
                    curriculo_id = table.Column<Guid>(type: "uuid", nullable: false),
                    candidato_id = table.Column<Guid>(type: "uuid", nullable: false),
                    nome_arquivo = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: false),
                    tipo_mime = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    caminho_privado = table.Column<string>(type: "text", nullable: false),
                    texto_extraido = table.Column<string>(type: "text", nullable: true),
                    enviado_em = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    status_processamento = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_curriculo", x => x.curriculo_id);
                    table.ForeignKey(
                        name: "FK_curriculo_candidato_candidato_id",
                        column: x => x.candidato_id,
                        principalTable: "candidato",
                        principalColumn: "candidato_id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "usuario",
                columns: table => new
                {
                    usuario_id = table.Column<Guid>(type: "uuid", nullable: false),
                    empresa_id = table.Column<Guid>(type: "uuid", nullable: false),
                    nome = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: false),
                    email = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: false),
                    senha_hash = table.Column<string>(type: "text", nullable: false),
                    perfil = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    ativo = table.Column<bool>(type: "boolean", nullable: false),
                    criado_em = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_usuario", x => x.usuario_id);
                    table.ForeignKey(
                        name: "FK_usuario_empresa_empresa_id",
                        column: x => x.empresa_id,
                        principalTable: "empresa",
                        principalColumn: "empresa_id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "vaga",
                columns: table => new
                {
                    vaga_id = table.Column<Guid>(type: "uuid", nullable: false),
                    empresa_id = table.Column<Guid>(type: "uuid", nullable: false),
                    titulo = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: false),
                    descricao = table.Column<string>(type: "text", nullable: false),
                    localizacao = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: true),
                    modalidade = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    status = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    criada_em = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    encerrada_em = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_vaga", x => x.vaga_id);
                    table.ForeignKey(
                        name: "FK_vaga_empresa_empresa_id",
                        column: x => x.empresa_id,
                        principalTable: "empresa",
                        principalColumn: "empresa_id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "candidatura",
                columns: table => new
                {
                    candidatura_id = table.Column<Guid>(type: "uuid", nullable: false),
                    vaga_id = table.Column<Guid>(type: "uuid", nullable: false),
                    candidato_id = table.Column<Guid>(type: "uuid", nullable: false),
                    curriculo_id = table.Column<Guid>(type: "uuid", nullable: true),
                    status = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    criada_em = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    atualizada_em = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_candidatura", x => x.candidatura_id);
                    table.ForeignKey(
                        name: "FK_candidatura_candidato_candidato_id",
                        column: x => x.candidato_id,
                        principalTable: "candidato",
                        principalColumn: "candidato_id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_candidatura_curriculo_curriculo_id",
                        column: x => x.curriculo_id,
                        principalTable: "curriculo",
                        principalColumn: "curriculo_id");
                    table.ForeignKey(
                        name: "FK_candidatura_vaga_vaga_id",
                        column: x => x.vaga_id,
                        principalTable: "vaga",
                        principalColumn: "vaga_id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "requisito",
                columns: table => new
                {
                    requisito_id = table.Column<Guid>(type: "uuid", nullable: false),
                    vaga_id = table.Column<Guid>(type: "uuid", nullable: false),
                    descricao = table.Column<string>(type: "text", nullable: false),
                    tipo = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    obrigatorio = table.Column<bool>(type: "boolean", nullable: false),
                    peso = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_requisito", x => x.requisito_id);
                    table.ForeignKey(
                        name: "FK_requisito_vaga_vaga_id",
                        column: x => x.vaga_id,
                        principalTable: "vaga",
                        principalColumn: "vaga_id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "analise_compatibilidade",
                columns: table => new
                {
                    analise_id = table.Column<Guid>(type: "uuid", nullable: false),
                    candidatura_id = table.Column<Guid>(type: "uuid", nullable: false),
                    pontuacao = table.Column<decimal>(type: "numeric(5,2)", precision: 5, scale: 2, nullable: false),
                    justificativa = table.Column<string>(type: "text", nullable: false),
                    criterios_json = table.Column<string>(type: "jsonb", nullable: true),
                    versao_modelo = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    analisada_em = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    revisada_por_usuario_id = table.Column<Guid>(type: "uuid", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_analise_compatibilidade", x => x.analise_id);
                    table.ForeignKey(
                        name: "FK_analise_compatibilidade_candidatura_candidatura_id",
                        column: x => x.candidatura_id,
                        principalTable: "candidatura",
                        principalColumn: "candidatura_id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_analise_compatibilidade_usuario_revisada_por_usuario_id",
                        column: x => x.revisada_por_usuario_id,
                        principalTable: "usuario",
                        principalColumn: "usuario_id");
                });

            migrationBuilder.CreateTable(
                name: "entrevista",
                columns: table => new
                {
                    entrevista_id = table.Column<Guid>(type: "uuid", nullable: false),
                    candidatura_id = table.Column<Guid>(type: "uuid", nullable: false),
                    usuario_id = table.Column<Guid>(type: "uuid", nullable: true),
                    data_hora = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    modalidade = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: true),
                    observacoes = table.Column<string>(type: "text", nullable: true),
                    status = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_entrevista", x => x.entrevista_id);
                    table.ForeignKey(
                        name: "FK_entrevista_candidatura_candidatura_id",
                        column: x => x.candidatura_id,
                        principalTable: "candidatura",
                        principalColumn: "candidatura_id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_entrevista_usuario_usuario_id",
                        column: x => x.usuario_id,
                        principalTable: "usuario",
                        principalColumn: "usuario_id");
                });

            migrationBuilder.CreateTable(
                name: "historico_status",
                columns: table => new
                {
                    historico_id = table.Column<Guid>(type: "uuid", nullable: false),
                    candidatura_id = table.Column<Guid>(type: "uuid", nullable: false),
                    usuario_id = table.Column<Guid>(type: "uuid", nullable: true),
                    status_anterior = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    status_novo = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    observacao = table.Column<string>(type: "text", nullable: true),
                    alterado_em = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_historico_status", x => x.historico_id);
                    table.ForeignKey(
                        name: "FK_historico_status_candidatura_candidatura_id",
                        column: x => x.candidatura_id,
                        principalTable: "candidatura",
                        principalColumn: "candidatura_id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_historico_status_usuario_usuario_id",
                        column: x => x.usuario_id,
                        principalTable: "usuario",
                        principalColumn: "usuario_id");
                });

            migrationBuilder.CreateTable(
                name: "observacao",
                columns: table => new
                {
                    observacao_id = table.Column<Guid>(type: "uuid", nullable: false),
                    candidatura_id = table.Column<Guid>(type: "uuid", nullable: false),
                    usuario_id = table.Column<Guid>(type: "uuid", nullable: true),
                    texto = table.Column<string>(type: "text", nullable: false),
                    criada_em = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_observacao", x => x.observacao_id);
                    table.ForeignKey(
                        name: "FK_observacao_candidatura_candidatura_id",
                        column: x => x.candidatura_id,
                        principalTable: "candidatura",
                        principalColumn: "candidatura_id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_observacao_usuario_usuario_id",
                        column: x => x.usuario_id,
                        principalTable: "usuario",
                        principalColumn: "usuario_id");
                });

            migrationBuilder.CreateIndex(
                name: "IX_analise_compatibilidade_candidatura_id",
                table: "analise_compatibilidade",
                column: "candidatura_id",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_analise_compatibilidade_revisada_por_usuario_id",
                table: "analise_compatibilidade",
                column: "revisada_por_usuario_id");

            migrationBuilder.CreateIndex(
                name: "IX_candidatura_candidato_id",
                table: "candidatura",
                column: "candidato_id");

            migrationBuilder.CreateIndex(
                name: "IX_candidatura_curriculo_id",
                table: "candidatura",
                column: "curriculo_id");

            migrationBuilder.CreateIndex(
                name: "IX_candidatura_vaga_id_candidato_id",
                table: "candidatura",
                columns: new[] { "vaga_id", "candidato_id" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_curriculo_candidato_id",
                table: "curriculo",
                column: "candidato_id");

            migrationBuilder.CreateIndex(
                name: "IX_empresa_cnpj",
                table: "empresa",
                column: "cnpj",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_entrevista_candidatura_id",
                table: "entrevista",
                column: "candidatura_id");

            migrationBuilder.CreateIndex(
                name: "IX_entrevista_usuario_id",
                table: "entrevista",
                column: "usuario_id");

            migrationBuilder.CreateIndex(
                name: "IX_historico_status_candidatura_id",
                table: "historico_status",
                column: "candidatura_id");

            migrationBuilder.CreateIndex(
                name: "IX_historico_status_usuario_id",
                table: "historico_status",
                column: "usuario_id");

            migrationBuilder.CreateIndex(
                name: "IX_observacao_candidatura_id",
                table: "observacao",
                column: "candidatura_id");

            migrationBuilder.CreateIndex(
                name: "IX_observacao_usuario_id",
                table: "observacao",
                column: "usuario_id");

            migrationBuilder.CreateIndex(
                name: "IX_requisito_vaga_id",
                table: "requisito",
                column: "vaga_id");

            migrationBuilder.CreateIndex(
                name: "IX_usuario_email",
                table: "usuario",
                column: "email",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_usuario_empresa_id",
                table: "usuario",
                column: "empresa_id");

            migrationBuilder.CreateIndex(
                name: "IX_vaga_empresa_id",
                table: "vaga",
                column: "empresa_id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "analise_compatibilidade");

            migrationBuilder.DropTable(
                name: "entrevista");

            migrationBuilder.DropTable(
                name: "historico_status");

            migrationBuilder.DropTable(
                name: "observacao");

            migrationBuilder.DropTable(
                name: "requisito");

            migrationBuilder.DropTable(
                name: "candidatura");

            migrationBuilder.DropTable(
                name: "usuario");

            migrationBuilder.DropTable(
                name: "curriculo");

            migrationBuilder.DropTable(
                name: "vaga");

            migrationBuilder.DropTable(
                name: "candidato");

            migrationBuilder.DropTable(
                name: "empresa");
        }
    }
}
