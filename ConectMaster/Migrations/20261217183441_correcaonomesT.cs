using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace ConectMaster.Migrations
{
    /// <inheritdoc />
    public partial class correcaonomesT : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Departamentos",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Nome = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    Descricao = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    DataCriacao = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Departamentos", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Estoques",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Nome = table.Column<string>(type: "text", nullable: false),
                    Ativo = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Estoques", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "GrupoView",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    NomeGrupo = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_GrupoView", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "LogsAuditoria",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    UsuarioId = table.Column<int>(type: "integer", nullable: false),
                    UsuarioName = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    Acao = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    Entidade = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    EntidadeId = table.Column<int>(type: "integer", nullable: true),
                    Detalhes = table.Column<string>(type: "character varying(2000)", maxLength: 2000, nullable: true),
                    DataHora = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_LogsAuditoria", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Perfis",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Name = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Perfis", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Permissoes",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Name = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Permissoes", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Veiculos",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Modelo = table.Column<string>(type: "text", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Veiculos", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "DpMoveis",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Departamento = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    DepartamentoId = table.Column<int>(type: "integer", nullable: true),
                    Aparelho = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: false),
                    Responsavel = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    Contato = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: true),
                    DataDoTermo = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    NomeArquivoTermo = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: true),
                    ConteudoTermoPdf = table.Column<byte[]>(type: "bytea", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DpMoveis", x => x.Id);
                    table.ForeignKey(
                        name: "FK_DpMoveis_Departamentos_DepartamentoId",
                        column: x => x.DepartamentoId,
                        principalTable: "Departamentos",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "Emails",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Email = table.Column<string>(type: "text", nullable: false),
                    Responsavel = table.Column<string>(type: "text", nullable: true),
                    Departamentoid = table.Column<int>(type: "integer", nullable: true),
                    Ativo = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Emails", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Emails_Departamentos_Departamentoid",
                        column: x => x.Departamentoid,
                        principalTable: "Departamentos",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "EstoqueItens",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Nome = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: false),
                    Descricao = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: true),
                    Quantidade = table.Column<decimal>(type: "numeric", nullable: false),
                    EstoqueId = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EstoqueItens", x => x.Id);
                    table.ForeignKey(
                        name: "FK_EstoqueItens_Estoques_EstoqueId",
                        column: x => x.EstoqueId,
                        principalTable: "Estoques",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Views",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Name = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    GrupoId = table.Column<int>(type: "integer", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Views", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Views_GrupoView_GrupoId",
                        column: x => x.GrupoId,
                        principalTable: "GrupoView",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "Usuarios",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Nome = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    Senha = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: false),
                    Email = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: false),
                    Ramal = table.Column<string>(type: "character varying(10)", maxLength: 10, nullable: true),
                    Telefone = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    DepartamentoId = table.Column<int>(type: "integer", nullable: true),
                    PerfilId = table.Column<int>(type: "integer", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Usuarios", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Usuarios_Departamentos_DepartamentoId",
                        column: x => x.DepartamentoId,
                        principalTable: "Departamentos",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_Usuarios_Perfis_PerfilId",
                        column: x => x.PerfilId,
                        principalTable: "Perfis",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "PerfilPermissoes",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    PerfilId = table.Column<int>(type: "integer", nullable: false),
                    PermissaoId = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PerfilPermissoes", x => x.Id);
                    table.ForeignKey(
                        name: "FK_PerfilPermissoes_Perfis_PerfilId",
                        column: x => x.PerfilId,
                        principalTable: "Perfis",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_PerfilPermissoes_Permissoes_PermissaoId",
                        column: x => x.PermissaoId,
                        principalTable: "Permissoes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Acessos",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Verificado = table.Column<bool>(type: "boolean", nullable: true),
                    Observacao = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: true),
                    Liberado = table.Column<bool>(type: "boolean", nullable: true),
                    Data_entrada = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    Despachante = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    Data_saida = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    Servico = table.Column<string>(type: "text", nullable: true),
                    Transportadora = table.Column<string>(type: "text", nullable: true),
                    Motorista = table.Column<string>(type: "text", nullable: true),
                    Cnh = table.Column<string>(type: "text", nullable: true),
                    Placa = table.Column<string>(type: "text", nullable: true),
                    Veiculo = table.Column<int>(type: "integer", nullable: true),
                    Veiculo_aberto = table.Column<bool>(type: "boolean", nullable: true),
                    Numero_nf = table.Column<string>(type: "text", nullable: true),
                    Quantidade = table.Column<string>(type: "text", nullable: true),
                    Duracao = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    Telefone_motorista = table.Column<string>(type: "text", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Acessos", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Acessos_Veiculos_Veiculo",
                        column: x => x.Veiculo,
                        principalTable: "Veiculos",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "Chamados",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    idUsuario = table.Column<int>(type: "integer", nullable: false),
                    Titulo = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    Descricao = table.Column<string>(type: "character varying(2000)", maxLength: 2000, nullable: false),
                    DataAbertura = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    DataAlteracao = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    DataFechamento = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    Prioridade = table.Column<int>(type: "integer", nullable: false),
                    Categoria = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    Setor = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    Email = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: false),
                    Status = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Chamados", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Chamados_Usuarios_idUsuario",
                        column: x => x.idUsuario,
                        principalTable: "Usuarios",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "ChamadosCompras",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    idUsuario = table.Column<int>(type: "integer", nullable: false),
                    Titulo = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    Descricao = table.Column<string>(type: "character varying(2000)", maxLength: 2000, nullable: false),
                    DataAbertura = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    DataAlteracao = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    DataFechamento = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    DataAprovacao = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    Aprovado = table.Column<bool>(type: "boolean", nullable: false),
                    standby = table.Column<bool>(type: "boolean", nullable: false),
                    Manifestacao = table.Column<string>(type: "character varying(2000)", maxLength: 2000, nullable: true),
                    Contestacao = table.Column<string>(type: "character varying(2000)", maxLength: 2000, nullable: true),
                    Prioridade = table.Column<int>(type: "integer", nullable: false),
                    Categoria = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    Setor = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    Email = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: false),
                    Status = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ChamadosCompras", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ChamadosCompras_Usuarios_idUsuario",
                        column: x => x.idUsuario,
                        principalTable: "Usuarios",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "FormulariosRepresentantes",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Vendedor = table.Column<string>(type: "text", nullable: false),
                    Data = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    RazaoSocial = table.Column<string>(type: "text", nullable: false),
                    CodigoClienteCeros = table.Column<string>(type: "text", nullable: false),
                    AosCuidadosDe = table.Column<string>(type: "text", nullable: false),
                    FormaEnvio = table.Column<string>(type: "text", nullable: false),
                    Observacoes = table.Column<string>(type: "text", nullable: false),
                    AcompanhaFrascos = table.Column<bool>(type: "boolean", nullable: false),
                    CriadoEm = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    AtualizadoEm = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    CriadoPorId = table.Column<int>(type: "integer", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_FormulariosRepresentantes", x => x.Id);
                    table.ForeignKey(
                        name: "FK_FormulariosRepresentantes_Usuarios_CriadoPorId",
                        column: x => x.CriadoPorId,
                        principalTable: "Usuarios",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "Servicos",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Titulo = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    Email = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    Setor = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    Categoria = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    Prioridade = table.Column<int>(type: "integer", nullable: false),
                    ClienteNome = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    ClienteDocumento = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    ClienteTelefone = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    ClienteContato = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    DescricaoCarga = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: true),
                    PesoBruto = table.Column<decimal>(type: "numeric", nullable: true),
                    Volume = table.Column<decimal>(type: "numeric", nullable: true),
                    QtdVolumes = table.Column<int>(type: "integer", nullable: true),
                    ValorMercadoria = table.Column<decimal>(type: "numeric", nullable: true),
                    NaturezaCarga = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    EnderecoColeta = table.Column<string>(type: "character varying(300)", maxLength: 300, nullable: true),
                    EnderecoEntrega = table.Column<string>(type: "character varying(300)", maxLength: 300, nullable: true),
                    DataColeta = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    DataEntrega = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    PlacaVeiculo = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    TipoVeiculo = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    MotoristaNome = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    MotoristaTelefone = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    NumeroNfe = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    NumeroCte = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    ValorFrete = table.Column<decimal>(type: "numeric", nullable: true),
                    FormaPagamento = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    Descricao = table.Column<string>(type: "character varying(2000)", maxLength: 2000, nullable: true),
                    Status = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    SolicitanteId = table.Column<int>(type: "integer", nullable: false),
                    DataAbertura = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    DataAlteracao = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    DataFechamento = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Servicos", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Servicos_Usuarios_SolicitanteId",
                        column: x => x.SolicitanteId,
                        principalTable: "Usuarios",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "SuporteTi",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    idUsuario = table.Column<int>(type: "integer", nullable: true),
                    Nome = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: false),
                    Email = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: false),
                    Telefone = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    TipoProblema = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    Descricao = table.Column<string>(type: "character varying(2000)", maxLength: 2000, nullable: false),
                    Status = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    DataCriacao = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    DataAtualizacao = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    Resposta = table.Column<string>(type: "character varying(2000)", maxLength: 2000, nullable: true),
                    RespondidoPorId = table.Column<int>(type: "integer", nullable: true),
                    DataResposta = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SuporteTi", x => x.Id);
                    table.ForeignKey(
                        name: "FK_SuporteTi_Usuarios_RespondidoPorId",
                        column: x => x.RespondidoPorId,
                        principalTable: "Usuarios",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_SuporteTi_Usuarios_idUsuario",
                        column: x => x.idUsuario,
                        principalTable: "Usuarios",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "UsuarioView",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    ViewId = table.Column<int>(type: "integer", nullable: false),
                    UsuarioId = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_UsuarioView", x => x.Id);
                    table.ForeignKey(
                        name: "FK_UsuarioView_Usuarios_UsuarioId",
                        column: x => x.UsuarioId,
                        principalTable: "Usuarios",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_UsuarioView_Views_ViewId",
                        column: x => x.ViewId,
                        principalTable: "Views",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AnexosChamadosCompras",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    ChamadoComprasId = table.Column<int>(type: "integer", nullable: false),
                    NomeOriginal = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: false),
                    Conteudo = table.Column<byte[]>(type: "bytea", nullable: false),
                    DataUpload = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AnexosChamadosCompras", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AnexosChamadosCompras_ChamadosCompras_ChamadoComprasId",
                        column: x => x.ChamadoComprasId,
                        principalTable: "ChamadosCompras",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Frascos",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    FormularioRepresentantesId = table.Column<int>(type: "integer", nullable: true),
                    Registro = table.Column<string>(type: "text", nullable: false),
                    Produto = table.Column<string>(type: "text", nullable: false),
                    Quantidade = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Frascos", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Frascos_FormulariosRepresentantes_FormularioRepresentantesId",
                        column: x => x.FormularioRepresentantesId,
                        principalTable: "FormulariosRepresentantes",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "Valvulas",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    FormularioRepresentantesId = table.Column<int>(type: "integer", nullable: true),
                    Registro = table.Column<string>(type: "text", nullable: false),
                    Produto = table.Column<string>(type: "text", nullable: false),
                    Quantidade = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Valvulas", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Valvulas_FormulariosRepresentantes_FormularioRepresentantes~",
                        column: x => x.FormularioRepresentantesId,
                        principalTable: "FormulariosRepresentantes",
                        principalColumn: "Id");
                });

            migrationBuilder.InsertData(
                table: "Estoques",
                columns: new[] { "Id", "Ativo", "Nome" },
                values: new object[,]
                {
                    { 1, true, "TI" },
                    { 2, true, "Compras" },
                    { 3, true, "Expedicao" }
                });

            migrationBuilder.InsertData(
                table: "GrupoView",
                columns: new[] { "Id", "NomeGrupo" },
                values: new object[,]
                {
                    { 1, "Departamento adm" },
                    { 2, "Departamento Comercial" },
                    { 3, "Departamento de comercio exterior" },
                    { 4, "Departamento de compras" },
                    { 5, "Estoque" },
                    { 6, "Expedicao" },
                    { 7, "Faturamento" },
                    { 8, "Gerência" },
                    { 9, "Inteligência de Mercado" },
                    { 10, "Limpeza" },
                    { 11, "Logistica" },
                    { 12, "Manutenção" },
                    { 13, "PCP" },
                    { 14, "Qualidade" },
                    { 15, "Representantes" },
                    { 16, "RH" },
                    { 17, "Segurança do Trabalho" },
                    { 18, "Sopro" },
                    { 19, "TI" },
                    { 20, "Válvulas" }
                });

            migrationBuilder.InsertData(
                table: "Perfis",
                columns: new[] { "Id", "Name" },
                values: new object[] { 1, "Administrador" });

            migrationBuilder.InsertData(
                table: "Permissoes",
                columns: new[] { "Id", "Name" },
                values: new object[,]
                {
                    { 1, "Visualizar chamados" },
                    { 2, "Criar chamados" },
                    { 3, "Editar chamados" },
                    { 4, "Apagar chamados" },
                    { 5, "Visualizar permissoes" },
                    { 6, "Criar permissoes" },
                    { 7, "Editar permissoes" },
                    { 8, "Apagar permissoes" },
                    { 9, "Visualizar perfis" },
                    { 10, "Criar perfis" },
                    { 11, "Editar perfis" },
                    { 12, "Apagar perfis" },
                    { 13, "Visualizar usuarios" },
                    { 14, "Criar Usuario" },
                    { 15, "Editar usuarios" },
                    { 16, "Apagar usuarios" },
                    { 17, "Visualizar perfilviews" },
                    { 18, "Criar usuarioviews" },
                    { 19, "Apagar perfilviews" },
                    { 20, "Apagar usuarioviws" },
                    { 21, "Visualizar views" },
                    { 22, "Criar servico" },
                    { 23, "Visualizar servicos" },
                    { 24, "Autorizar ou Negar OS" },
                    { 25, "Visualizar estoques" },
                    { 26, "Visualizar departamentos" },
                    { 27, "Criar departamentos" },
                    { 28, "Editar departamentos" },
                    { 29, "Apagar departamentos" },
                    { 30, "Abrir chamado Compras" },
                    { 31, "Visualizar chamados Compras" },
                    { 32, "Editar chamados Compras" },
                    { 33, "Apagar chamados Compras" },
                    { 34, "Aprovar chamados e cotacao Compras" },
                    { 35, "Inserir veiculo" },
                    { 36, "Editar veiculo" },
                    { 37, "Apagar veiculo" },
                    { 38, "Visualizar emails" },
                    { 39, "Criar emails" },
                    { 40, "Editar emails" },
                    { 41, "Apagar emails" },
                    { 42, "Visualizar DpMoveis" },
                    { 43, "Criar DpMoveis" },
                    { 44, "Editar DpMoveis" },
                    { 45, "Apagar DpMoveis" },
                    { 46, "Visualizar acessos" },
                    { 47, "Visualizar itens estoque" },
                    { 48, "Visualizar logs" },
                    { 49, "Criar formularios" },
                    { 50, "Visualizar formulários representantes" },
                    { 51, "Criar formulários representantes" },
                    { 52, "Editar formulários representantes" },
                    { 53, "Apagar formulários representantes" },
                    { 54, "Visualizar válvulas" },
                    { 55, "Criar válvulas" },
                    { 56, "Editar válvulas" },
                    { 57, "Apagar válvulas" },
                    { 58, "Visualizar frascos" },
                    { 59, "Criar frascos" },
                    { 60, "Editar frascos" },
                    { 61, "Apagar frascos" },
                    { 62, "Apagar logs" },
                    { 66, "Visualizar suporte ti" },
                    { 67, "Responder suporte ti" },
                    { 68, "Editar suporte ti" },
                    { 69, "Apagar suporte ti" }
                });

            migrationBuilder.InsertData(
                table: "PerfilPermissoes",
                columns: new[] { "Id", "PerfilId", "PermissaoId" },
                values: new object[,]
                {
                    { 1, 1, 1 },
                    { 2, 1, 2 },
                    { 3, 1, 3 },
                    { 4, 1, 4 },
                    { 5, 1, 5 },
                    { 6, 1, 6 },
                    { 7, 1, 7 },
                    { 8, 1, 8 },
                    { 9, 1, 9 },
                    { 10, 1, 10 },
                    { 11, 1, 11 },
                    { 12, 1, 12 },
                    { 13, 1, 13 },
                    { 14, 1, 14 },
                    { 15, 1, 15 },
                    { 16, 1, 16 },
                    { 17, 1, 17 },
                    { 18, 1, 18 },
                    { 19, 1, 19 },
                    { 20, 1, 20 },
                    { 21, 1, 21 },
                    { 22, 1, 22 },
                    { 23, 1, 23 },
                    { 24, 1, 24 },
                    { 25, 1, 25 },
                    { 26, 1, 26 },
                    { 27, 1, 27 },
                    { 28, 1, 28 },
                    { 29, 1, 29 },
                    { 30, 1, 30 },
                    { 31, 1, 31 },
                    { 32, 1, 32 },
                    { 33, 1, 33 },
                    { 34, 1, 34 },
                    { 35, 1, 35 },
                    { 36, 1, 36 },
                    { 37, 1, 37 },
                    { 38, 1, 38 },
                    { 39, 1, 39 },
                    { 40, 1, 40 },
                    { 41, 1, 41 },
                    { 42, 1, 42 },
                    { 43, 1, 43 },
                    { 44, 1, 44 },
                    { 45, 1, 45 },
                    { 46, 1, 46 },
                    { 47, 1, 47 },
                    { 48, 1, 48 },
                    { 49, 1, 49 },
                    { 50, 1, 50 },
                    { 51, 1, 51 },
                    { 52, 1, 52 },
                    { 53, 1, 53 },
                    { 54, 1, 54 },
                    { 55, 1, 55 },
                    { 56, 1, 56 },
                    { 57, 1, 57 },
                    { 58, 1, 58 },
                    { 59, 1, 59 },
                    { 60, 1, 60 },
                    { 61, 1, 61 },
                    { 62, 1, 66 },
                    { 63, 1, 67 },
                    { 64, 1, 68 },
                    { 65, 1, 69 }
                });

            migrationBuilder.InsertData(
                table: "Usuarios",
                columns: new[] { "Id", "DepartamentoId", "Email", "Nome", "PerfilId", "Ramal", "Senha", "Telefone" },
                values: new object[] { 1, null, "t@t", "Administrador", 1, null, "AQAAAAIAAYagAAAAEBhxfQXBjzd7Zew0DoNJHGyZ87fJz7R+Rsuc9HydmTynN4zRgF1Yrp0TTRK33keI7g==", null });

            migrationBuilder.InsertData(
                table: "Views",
                columns: new[] { "Id", "GrupoId", "Name" },
                values: new object[,]
                {
                    { 1, 19, "visual.Abrir chamado Ti" },
                    { 2, 19, "visual.Historico chamados Ti" },
                    { 3, 1, "visual.ordemservico" },
                    { 4, 1, "visual.painelcontrole" },
                    { 5, 1, "visual.abriruber" },
                    { 6, 1, "visual.geralusuarios" },
                    { 7, 1, "visual.permissoes" },
                    { 8, 1, "visual.relatorios" },
                    { 9, 19, "visual.logs" },
                    { 10, 1, "visual.configuracoes" },
                    { 11, 1, "visual.servicosgeral" },
                    { 12, 17, "visual.portaria" },
                    { 13, 5, "visual.estoques" },
                    { 14, 1, "visual.departamentos" },
                    { 15, 4, "visual.abrirchamadocompras" },
                    { 16, 4, "visual.historicochamadocompras" },
                    { 17, 4, "visual.historicostandby" },
                    { 18, 2, "visual.adm" },
                    { 19, 4, "visual.compras" },
                    { 20, 19, "visual.ti" },
                    { 21, 13, "visual.sgdt" },
                    { 22, 15, "visual.representantes" },
                    { 23, 2, "visual.comercial" },
                    { 24, 2, "visual.im" },
                    { 25, 10, "visual.limpeza" },
                    { 26, 14, "visual.qualidade" },
                    { 27, 13, "visual.pcp" },
                    { 28, 4, "visual.fatum" },
                    { 29, 6, "visual.expedicao" },
                    { 30, 5, "visual.estoque" },
                    { 31, 17, "visual.portaria" },
                    { 32, 20, "visual.dpmoveis" },
                    { 33, 2, "visual.cadastroemail" },
                    { 34, 2, "visual.listaemails" },
                    { 35, 5, "visual.cadastrodpmovel" },
                    { 36, 5, "visual.listadpmovel" },
                    { 37, 20, "visual.cadastrodevalvulasefrascos" },
                    { 38, 15, "visual.formulariorepresentantes" },
                    { 39, 15, "visual.historicopedidos" },
                    { 40, 19, "visual.Suporte Ti" },
                    { 41, 19, "visual.Historico Suporte Ti" }
                });

            migrationBuilder.InsertData(
                table: "UsuarioView",
                columns: new[] { "Id", "UsuarioId", "ViewId" },
                values: new object[,]
                {
                    { 1, 1, 1 },
                    { 2, 1, 2 },
                    { 3, 1, 3 },
                    { 4, 1, 4 },
                    { 5, 1, 5 },
                    { 6, 1, 6 },
                    { 7, 1, 7 },
                    { 8, 1, 8 },
                    { 9, 1, 9 },
                    { 10, 1, 10 },
                    { 11, 1, 11 },
                    { 12, 1, 12 },
                    { 13, 1, 13 },
                    { 14, 1, 14 },
                    { 15, 1, 15 },
                    { 16, 1, 16 },
                    { 17, 1, 17 },
                    { 18, 1, 18 },
                    { 19, 1, 19 },
                    { 20, 1, 20 },
                    { 21, 1, 21 },
                    { 22, 1, 22 },
                    { 23, 1, 23 },
                    { 24, 1, 24 },
                    { 25, 1, 25 },
                    { 26, 1, 26 },
                    { 27, 1, 27 },
                    { 28, 1, 28 },
                    { 29, 1, 29 },
                    { 30, 1, 30 },
                    { 31, 1, 31 },
                    { 32, 1, 32 },
                    { 33, 1, 33 },
                    { 34, 1, 40 },
                    { 35, 1, 41 }
                });

            migrationBuilder.CreateIndex(
                name: "IX_Acessos_Veiculo",
                table: "Acessos",
                column: "Veiculo");

            migrationBuilder.CreateIndex(
                name: "IX_AnexosChamadosCompras_ChamadoComprasId",
                table: "AnexosChamadosCompras",
                column: "ChamadoComprasId");

            migrationBuilder.CreateIndex(
                name: "IX_Chamados_idUsuario",
                table: "Chamados",
                column: "idUsuario");

            migrationBuilder.CreateIndex(
                name: "IX_ChamadosCompras_idUsuario",
                table: "ChamadosCompras",
                column: "idUsuario");

            migrationBuilder.CreateIndex(
                name: "IX_DpMoveis_DepartamentoId",
                table: "DpMoveis",
                column: "DepartamentoId");

            migrationBuilder.CreateIndex(
                name: "IX_Emails_Departamentoid",
                table: "Emails",
                column: "Departamentoid");

            migrationBuilder.CreateIndex(
                name: "IX_EstoqueItens_EstoqueId",
                table: "EstoqueItens",
                column: "EstoqueId");

            migrationBuilder.CreateIndex(
                name: "IX_FormulariosRepresentantes_CriadoPorId",
                table: "FormulariosRepresentantes",
                column: "CriadoPorId");

            migrationBuilder.CreateIndex(
                name: "IX_Frascos_FormularioRepresentantesId",
                table: "Frascos",
                column: "FormularioRepresentantesId");

            migrationBuilder.CreateIndex(
                name: "IX_PerfilPermissoes_PerfilId",
                table: "PerfilPermissoes",
                column: "PerfilId");

            migrationBuilder.CreateIndex(
                name: "IX_PerfilPermissoes_PermissaoId",
                table: "PerfilPermissoes",
                column: "PermissaoId");

            migrationBuilder.CreateIndex(
                name: "IX_Servicos_SolicitanteId",
                table: "Servicos",
                column: "SolicitanteId");

            migrationBuilder.CreateIndex(
                name: "IX_SuporteTi_idUsuario",
                table: "SuporteTi",
                column: "idUsuario");

            migrationBuilder.CreateIndex(
                name: "IX_SuporteTi_RespondidoPorId",
                table: "SuporteTi",
                column: "RespondidoPorId");

            migrationBuilder.CreateIndex(
                name: "IX_Usuarios_DepartamentoId",
                table: "Usuarios",
                column: "DepartamentoId");

            migrationBuilder.CreateIndex(
                name: "IX_Usuarios_PerfilId",
                table: "Usuarios",
                column: "PerfilId");

            migrationBuilder.CreateIndex(
                name: "IX_UsuarioView_UsuarioId",
                table: "UsuarioView",
                column: "UsuarioId");

            migrationBuilder.CreateIndex(
                name: "IX_UsuarioView_ViewId",
                table: "UsuarioView",
                column: "ViewId");

            migrationBuilder.CreateIndex(
                name: "IX_Valvulas_FormularioRepresentantesId",
                table: "Valvulas",
                column: "FormularioRepresentantesId");

            migrationBuilder.CreateIndex(
                name: "IX_Views_GrupoId",
                table: "Views",
                column: "GrupoId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Acessos");

            migrationBuilder.DropTable(
                name: "AnexosChamadosCompras");

            migrationBuilder.DropTable(
                name: "Chamados");

            migrationBuilder.DropTable(
                name: "DpMoveis");

            migrationBuilder.DropTable(
                name: "Emails");

            migrationBuilder.DropTable(
                name: "EstoqueItens");

            migrationBuilder.DropTable(
                name: "Frascos");

            migrationBuilder.DropTable(
                name: "LogsAuditoria");

            migrationBuilder.DropTable(
                name: "PerfilPermissoes");

            migrationBuilder.DropTable(
                name: "Servicos");

            migrationBuilder.DropTable(
                name: "SuporteTi");

            migrationBuilder.DropTable(
                name: "UsuarioView");

            migrationBuilder.DropTable(
                name: "Valvulas");

            migrationBuilder.DropTable(
                name: "Veiculos");

            migrationBuilder.DropTable(
                name: "ChamadosCompras");

            migrationBuilder.DropTable(
                name: "Estoques");

            migrationBuilder.DropTable(
                name: "Permissoes");

            migrationBuilder.DropTable(
                name: "Views");

            migrationBuilder.DropTable(
                name: "FormulariosRepresentantes");

            migrationBuilder.DropTable(
                name: "GrupoView");

            migrationBuilder.DropTable(
                name: "Usuarios");

            migrationBuilder.DropTable(
                name: "Departamentos");

            migrationBuilder.DropTable(
                name: "Perfis");
        }
    }
}
