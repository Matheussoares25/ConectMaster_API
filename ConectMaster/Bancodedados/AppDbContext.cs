using Microsoft.EntityFrameworkCore;
using ConectMaster.Models;
using ConectMaster.Models.TI;
using ConectMaster.Models.Compras;
using ConectMaster.Models.Financeiro;
using ConectMaster.Models.Adversos.Acesso;
using ConectMaster.Models.Comercial;

namespace ConectMaster.Bancodedados
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {

        }

        public DbSet<Usuarios> Usuarios { get; set; }
        public DbSet<Chamados_Ti> Chamados { get; set; }
        public DbSet<Chamados_Compras> ChamadosCompras { get; set; }
        public DbSet<AnexoChamadoCompras> AnexosChamadosCompras { get; set; }

        public DbSet<Servico> Servicos { get; set; }

        public DbSet<Perfil> Perfis { get; set; }
        public DbSet<Permissao> Permissoes { get; set; }
        public DbSet<PerfilPermissao> PerfilPermissoes { get; set; }
        public DbSet<LogAuditoria> LogsAuditoria { get; set; }
        public DbSet<Views> Views { get; set; }
        public DbSet<UsuarioView> UsuarioView { get; set; }
        public DbSet<GrupoView> GrupoView { get; set; }
        public DbSet<Estoque> Estoques { get; set; }
        public DbSet<EstoqueItem> EstoqueItens { get; set; }
        public DbSet<Departamento> Departamentos { get; set; }
        public DbSet<Acesso> Acessos { get; set; }
        public DbSet<Veiculos> Veiculos { get; set; }
        public DbSet<Emails> Emails { get; set; }
        public DbSet<DpMoveis> DpMoveis { get; set; }

        public DbSet<FormularioRepresentantes> FormulariosRepresentantes { get; set; }
        public DbSet<Valvula> Valvulas { get; set; }
        public DbSet<Frasco> Frascos { get; set; }
        public DbSet<SuporteTi> SuporteTi { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<GrupoView>().HasData(
                new GrupoView { Id = 1, NomeGrupo = "Departamento adm" },
                new GrupoView { Id = 2, NomeGrupo = "Departamento Comercial" },
                new GrupoView { Id = 3, NomeGrupo = "Departamento de comercio exterior" },
                new GrupoView { Id = 4, NomeGrupo = "Departamento de compras" },
                new GrupoView { Id = 5, NomeGrupo = "Estoque" },
                new GrupoView { Id = 6, NomeGrupo = "Expedicao" },
                new GrupoView { Id = 7, NomeGrupo = "Faturamento" },
                new GrupoView { Id = 8, NomeGrupo = "Gerência" },
                new GrupoView { Id = 9, NomeGrupo = "Inteligência de Mercado" },
                new GrupoView { Id = 10, NomeGrupo = "Limpeza" },
                new GrupoView { Id = 11, NomeGrupo = "Logistica" },
                new GrupoView { Id = 12, NomeGrupo = "Manutenção" },
                new GrupoView { Id = 13, NomeGrupo = "PCP" },
                new GrupoView { Id = 14, NomeGrupo = "Qualidade" },
                new GrupoView { Id = 15, NomeGrupo = "Representantes" },
                new GrupoView { Id = 16, NomeGrupo = "RH" },
                new GrupoView { Id = 17, NomeGrupo = "Segurança do Trabalho" },
                new GrupoView { Id = 18, NomeGrupo = "Sopro" },
                new GrupoView { Id = 19, NomeGrupo = "TI" },
                new GrupoView { Id = 20, NomeGrupo = "Válvulas" }
            );

            modelBuilder.Entity<Views>().HasData(
                // ===== CHAMADOS TI =====
                new Views { Id = 1, Name = "visual.Abrir chamado Ti", GrupoId = 19 },
                new Views { Id = 2, Name = "visual.Historico chamados Ti", GrupoId = 19 },
                new Views { Id = 9, Name = "visual.logs", GrupoId = 19 },
                new Views { Id = 40, Name = "visual.Suporte Ti", GrupoId = 19 },
                new Views { Id = 41, Name = "visual.Historico Suporte Ti", GrupoId = 19 },

                // ===== CHAMADOS COMPRAS =====
                new Views { Id = 15, Name = "visual.abrirchamadocompras", GrupoId = 4 },
                new Views { Id = 16, Name = "visual.historicochamadocompras", GrupoId = 4 },
                new Views { Id = 17, Name = "visual.historicostandby", GrupoId = 4 },

                // ===== CONFIGURAÇÕES E ADMIN =====
                new Views { Id = 3, Name = "visual.ordemservico", GrupoId = 1 },
                new Views { Id = 4, Name = "visual.painelcontrole", GrupoId = 1 },
                new Views { Id = 5, Name = "visual.abriruber", GrupoId = 1 },
                new Views { Id = 6, Name = "visual.geralusuarios", GrupoId = 1 },
                new Views { Id = 7, Name = "visual.permissoes", GrupoId = 1 },
                new Views { Id = 8, Name = "visual.relatorios", GrupoId = 1 },
                new Views { Id = 10, Name = "visual.configuracoes", GrupoId = 1 },
                new Views { Id = 11, Name = "visual.servicosgeral", GrupoId = 1 },
                new Views { Id = 13, Name = "visual.estoques", GrupoId = 5 },
                new Views { Id = 14, Name = "visual.departamentos", GrupoId = 1 },

                // ===== PORTARIA E ACESSOS =====
                new Views { Id = 12, Name = "visual.portaria", GrupoId = 17 },
                new Views { Id = 31, Name = "visual.portaria", GrupoId = 17 },

                // ===== CADASTROS =====
                new Views { Id = 33, Name = "visual.cadastroemail", GrupoId = 2 },
                new Views { Id = 34, Name = "visual.listaemails", GrupoId = 2 },
                new Views { Id = 35, Name = "visual.cadastrodpmovel", GrupoId = 5 },
                new Views { Id = 36, Name = "visual.listadpmovel", GrupoId = 5 },
                new Views { Id = 32, Name = "visual.dpmoveis", GrupoId = 20 },
                new Views { Id = 37, Name = "visual.cadastrodevalvulasefrascos", GrupoId = 20 },
                new Views { Id = 38, Name = "visual.formulariorepresentantes", GrupoId = 15 },
                new Views { Id = 39, Name = "visual.historicopedidos", GrupoId = 15 },

                // ===== DEPARTAMENTOS (Acesso por Visão) =====
                new Views { Id = 18, Name = "visual.adm", GrupoId = 2 },
                new Views { Id = 19, Name = "visual.compras", GrupoId = 4 },
                new Views { Id = 20, Name = "visual.ti", GrupoId = 19 },
                new Views { Id = 21, Name = "visual.sgdt", GrupoId = 13 },
                new Views { Id = 22, Name = "visual.representantes", GrupoId = 15 },
                new Views { Id = 23, Name = "visual.comercial", GrupoId = 2 }, 
                new Views { Id = 24, Name = "visual.im", GrupoId = 2 },
                new Views { Id = 25, Name = "visual.limpeza", GrupoId = 10 },
                new Views { Id = 26, Name = "visual.qualidade", GrupoId = 14 },
                new Views { Id = 27, Name = "visual.pcp", GrupoId = 13 },
                new Views { Id = 28, Name = "visual.fatum", GrupoId = 4 },
                new Views { Id = 29, Name = "visual.expedicao", GrupoId = 6 },
                new Views { Id = 30, Name = "visual.estoque", GrupoId = 5 }
            );

            modelBuilder.Entity<Views>()
                .HasOne(v => v.GrupoView)
                .WithMany(g => g.Views)
                .HasForeignKey(v => v.GrupoId)
                .IsRequired(false);



            modelBuilder.Entity<Permissao>().HasData(
                // ===== ACESSOS =====
                new Permissao { Id = 46, Name = "Visualizar acessos" },

                // ===== CHAMADOS COMPRAS =====
                new Permissao { Id = 30, Name = "Abrir chamado Compras" },
                new Permissao { Id = 32, Name = "Editar chamados Compras" },
                new Permissao { Id = 31, Name = "Visualizar chamados Compras" },
                new Permissao { Id = 33, Name = "Apagar chamados Compras" },
                new Permissao { Id = 34, Name = "Aprovar chamados e cotacao Compras" },

                // ===== CHAMADOS TI =====
                new Permissao { Id = 1, Name = "Visualizar chamados" },
                new Permissao { Id = 2, Name = "Criar chamados" },
                new Permissao { Id = 3, Name = "Editar chamados" },
                new Permissao { Id = 4, Name = "Apagar chamados" },

                // ===== SUPORTE TI (formulário público) =====
                new Permissao { Id = 66, Name = "Visualizar suporte ti" },
                new Permissao { Id = 67, Name = "Responder suporte ti" },
                new Permissao { Id = 68, Name = "Editar suporte ti" },
                new Permissao { Id = 69, Name = "Apagar suporte ti" },

                // ===== COMERCIAL - FORMULÁRIOS REPRESENTANTES =====
                new Permissao { Id = 50, Name = "Visualizar formulários representantes" },
                new Permissao { Id = 51, Name = "Criar formulários representantes" },
                new Permissao { Id = 52, Name = "Editar formulários representantes" },
                new Permissao { Id = 53, Name = "Apagar formulários representantes" },

                // ===== COMERCIAL - VÁLVULAS =====
                new Permissao { Id = 54, Name = "Visualizar válvulas" },
                new Permissao { Id = 55, Name = "Criar válvulas" },
                new Permissao { Id = 56, Name = "Editar válvulas" },
                new Permissao { Id = 57, Name = "Apagar válvulas" },

                // ===== COMERCIAL - FRASCOS =====
                new Permissao { Id = 58, Name = "Visualizar frascos" },
                new Permissao { Id = 59, Name = "Criar frascos" },
                new Permissao { Id = 60, Name = "Editar frascos" },
                new Permissao { Id = 61, Name = "Apagar frascos" },

                // ===== DEPARTAMENTOS =====
                new Permissao { Id = 26, Name = "Visualizar departamentos" },
                new Permissao { Id = 27, Name = "Criar departamentos" },
                new Permissao { Id = 28, Name = "Editar departamentos" },
                new Permissao { Id = 29, Name = "Apagar departamentos" },

                // ===== DP MOVEIS =====
                new Permissao { Id = 42, Name = "Visualizar DpMoveis" },
                new Permissao { Id = 43, Name = "Criar DpMoveis" },
                new Permissao { Id = 44, Name = "Editar DpMoveis" },
                new Permissao { Id = 45, Name = "Apagar DpMoveis" },

                // ===== EMAILS =====
                new Permissao { Id = 38, Name = "Visualizar emails" },
                new Permissao { Id = 39, Name = "Criar emails" },
                new Permissao { Id = 40, Name = "Editar emails" },
                new Permissao { Id = 41, Name = "Apagar emails" },

                // ===== ESTOQUES =====
                new Permissao { Id = 25, Name = "Visualizar estoques"},
                new Permissao { Id = 47, Name = "Visualizar itens estoque"},

                // ===== LOGS =====
                new Permissao { Id = 48, Name = "Visualizar logs"},
                new Permissao { Id = 62, Name = "Apagar logs"},

                // ===== PERMISSÕES =====
                new Permissao { Id = 5, Name = "Visualizar permissoes" },
                new Permissao { Id = 6, Name = "Criar permissoes" },
                new Permissao { Id = 7, Name = "Editar permissoes" },
                new Permissao { Id = 8, Name = "Apagar permissoes" },

                // ===== PERFIS =====
                new Permissao { Id = 9, Name = "Visualizar perfis" },
                new Permissao { Id = 10, Name = "Criar perfis" },
                new Permissao { Id = 11, Name = "Editar perfis" },
                new Permissao { Id = 12, Name = "Apagar perfis" },

                // ===== PERFIL PERMISSÕES =====
                new Permissao { Id = 49, Name = "Criar formularios" },

                // ===== PERFIL VIEWS =====
                new Permissao { Id = 17, Name = "Visualizar perfilviews" },
                new Permissao { Id = 18, Name = "Criar usuarioviews" },
                new Permissao { Id = 19, Name = "Apagar perfilviews" },
                new Permissao { Id = 20, Name = "Apagar usuarioviws" },

                // ===== SERVIÇOS =====
                new Permissao { Id = 22, Name = "Criar servico"},
                new Permissao { Id = 23, Name = "Visualizar servicos" },
                new Permissao { Id = 24, Name = "Autorizar ou Negar OS" },

                // ===== USUÁRIOS =====
                new Permissao { Id = 13, Name = "Visualizar usuarios" },
                new Permissao { Id = 14, Name = "Criar Usuario" },
                new Permissao { Id = 15, Name = "Editar usuarios" },
                new Permissao { Id = 16, Name = "Apagar usuarios" },

                // ===== VEÍCULOS =====
                new Permissao { Id = 35, Name = "Inserir veiculo" },
                new Permissao { Id = 36, Name = "Editar veiculo" },
                new Permissao { Id = 37, Name = "Apagar veiculo" },

                // ===== VIEWS =====
                new Permissao { Id = 21, Name = "Visualizar views" }
            );

            // Seed perfil Administrador
            modelBuilder.Entity<Perfil>().HasData(
                new Perfil { Id = 1, Name = "Administrador" }
            );

            modelBuilder.Entity<Estoque>().HasData(
                new Estoque { Id = 1, Nome = "TI", Ativo = true },
                new Estoque { Id = 2, Nome = "Compras", Ativo = true },
                new Estoque { Id = 3, Nome = "Expedicao", Ativo = true }
            );

            // Atribui todas as permissões ao perfil Administrador
            modelBuilder.Entity<PerfilPermissao>().HasData(
                new PerfilPermissao { Id = 1, PerfilId = 1, PermissaoId = 1 },
                new PerfilPermissao { Id = 2, PerfilId = 1, PermissaoId = 2 },
                new PerfilPermissao { Id = 3, PerfilId = 1, PermissaoId = 3 },
                new PerfilPermissao { Id = 4, PerfilId = 1, PermissaoId = 4 },
                new PerfilPermissao { Id = 5, PerfilId = 1, PermissaoId = 5 },
                new PerfilPermissao { Id = 6, PerfilId = 1, PermissaoId = 6 },
                new PerfilPermissao { Id = 7, PerfilId = 1, PermissaoId = 7 },
                new PerfilPermissao { Id = 8, PerfilId = 1, PermissaoId = 8 },
                new PerfilPermissao { Id = 9, PerfilId = 1, PermissaoId = 9 },
                new PerfilPermissao { Id = 10, PerfilId = 1, PermissaoId = 10 },
                new PerfilPermissao { Id = 11, PerfilId = 1, PermissaoId = 11 },
                new PerfilPermissao { Id = 12, PerfilId = 1, PermissaoId = 12 },
                new PerfilPermissao { Id = 13, PerfilId = 1, PermissaoId = 13 },
                new PerfilPermissao { Id = 14, PerfilId = 1, PermissaoId = 14 },
                new PerfilPermissao { Id = 15, PerfilId = 1, PermissaoId = 15 },
                new PerfilPermissao { Id = 16, PerfilId = 1, PermissaoId = 16 },
                new PerfilPermissao { Id = 17, PerfilId = 1, PermissaoId = 17 },
                new PerfilPermissao { Id = 18, PerfilId = 1, PermissaoId = 18 },
                new PerfilPermissao { Id = 19, PerfilId = 1, PermissaoId = 19 },
                new PerfilPermissao { Id = 20, PerfilId = 1, PermissaoId = 20 },
                new PerfilPermissao { Id = 21, PerfilId = 1, PermissaoId = 21 },
                new PerfilPermissao { Id = 22, PerfilId = 1, PermissaoId = 22 },
                new PerfilPermissao { Id = 23, PerfilId = 1, PermissaoId = 23 },
                new PerfilPermissao { Id = 24, PerfilId = 1, PermissaoId = 24 },
                new PerfilPermissao { Id = 25, PerfilId = 1, PermissaoId = 25 },
                new PerfilPermissao { Id = 26, PerfilId = 1, PermissaoId = 26 },
                new PerfilPermissao { Id = 27, PerfilId = 1, PermissaoId = 27 },
                new PerfilPermissao { Id = 28, PerfilId = 1, PermissaoId = 28 },
                new PerfilPermissao { Id = 29, PerfilId = 1, PermissaoId = 29 },
                new PerfilPermissao { Id = 30, PerfilId = 1, PermissaoId = 30 },
                new PerfilPermissao { Id = 31, PerfilId = 1, PermissaoId = 31 },
                new PerfilPermissao { Id = 32, PerfilId = 1, PermissaoId = 32 },
                new PerfilPermissao { Id = 33, PerfilId = 1, PermissaoId = 33 },
                new PerfilPermissao { Id = 34, PerfilId = 1, PermissaoId = 34 },
                new PerfilPermissao { Id = 35, PerfilId = 1, PermissaoId = 35 },
                new PerfilPermissao { Id = 36, PerfilId = 1, PermissaoId = 36 },
                new PerfilPermissao { Id = 37, PerfilId = 1, PermissaoId = 37 },
                new PerfilPermissao { Id = 38, PerfilId = 1, PermissaoId = 38 },
                new PerfilPermissao { Id = 39, PerfilId = 1, PermissaoId = 39 },
                new PerfilPermissao { Id = 40, PerfilId = 1, PermissaoId = 40 },
                new PerfilPermissao { Id = 41, PerfilId = 1, PermissaoId = 41 },
                new PerfilPermissao { Id = 42, PerfilId = 1, PermissaoId = 42 },
                new PerfilPermissao { Id = 43, PerfilId = 1, PermissaoId = 43 },
                new PerfilPermissao { Id = 44, PerfilId = 1, PermissaoId = 44 },
                new PerfilPermissao { Id = 45, PerfilId = 1, PermissaoId = 45 },
                new PerfilPermissao { Id = 46, PerfilId = 1, PermissaoId = 46 },
                new PerfilPermissao { Id = 47, PerfilId = 1, PermissaoId = 47 },
                new PerfilPermissao { Id = 48, PerfilId = 1, PermissaoId = 48 },
                new PerfilPermissao { Id = 49, PerfilId = 1, PermissaoId = 49 },
                new PerfilPermissao { Id = 50, PerfilId = 1, PermissaoId = 50 },
                new PerfilPermissao { Id = 51, PerfilId = 1, PermissaoId = 51 },
                new PerfilPermissao { Id = 52, PerfilId = 1, PermissaoId = 52 },
                new PerfilPermissao { Id = 53, PerfilId = 1, PermissaoId = 53 },
                new PerfilPermissao { Id = 54, PerfilId = 1, PermissaoId = 54 },
                new PerfilPermissao { Id = 55, PerfilId = 1, PermissaoId = 55 },
                new PerfilPermissao { Id = 56, PerfilId = 1, PermissaoId = 56 },
                new PerfilPermissao { Id = 57, PerfilId = 1, PermissaoId = 57 },
                new PerfilPermissao { Id = 58, PerfilId = 1, PermissaoId = 58 },
                new PerfilPermissao { Id = 59, PerfilId = 1, PermissaoId = 59 },
                new PerfilPermissao { Id = 60, PerfilId = 1, PermissaoId = 60 },
                new PerfilPermissao { Id = 61, PerfilId = 1, PermissaoId = 61 },
                new PerfilPermissao { Id = 62, PerfilId = 1, PermissaoId = 66 },
                new PerfilPermissao { Id = 63, PerfilId = 1, PermissaoId = 67 },
                new PerfilPermissao { Id = 64, PerfilId = 1, PermissaoId = 68 },
                new PerfilPermissao { Id = 65, PerfilId = 1, PermissaoId = 69 }
            );


            // Seed usuário inicial e vinculação a todas as views
            modelBuilder.Entity<Usuarios>().HasData(
                new Usuarios { Id = 1, Nome = "Administrador", Email = "t@t", Senha = "AQAAAAIAAYagAAAAEBhxfQXBjzd7Zew0DoNJHGyZ87fJz7R+Rsuc9HydmTynN4zRgF1Yrp0TTRK33keI7g==", PerfilId = 1 }
            );

            modelBuilder.Entity<UsuarioView>().HasData(
                new UsuarioView { Id = 1, ViewId = 1, UsuarioId = 1 },
                new UsuarioView { Id = 2, ViewId = 2, UsuarioId = 1 },
                new UsuarioView { Id = 3, ViewId = 3, UsuarioId = 1 },
                new UsuarioView { Id = 4, ViewId = 4, UsuarioId = 1 },
                new UsuarioView { Id = 5, ViewId = 5, UsuarioId = 1 },
                new UsuarioView { Id = 6, ViewId = 6, UsuarioId = 1 },
                new UsuarioView { Id = 7, ViewId = 7, UsuarioId = 1 },
                new UsuarioView { Id = 8, ViewId = 8, UsuarioId = 1 },
                new UsuarioView { Id = 9, ViewId = 9, UsuarioId = 1 },
                new UsuarioView { Id = 10, ViewId = 10, UsuarioId = 1 },
                new UsuarioView { Id = 11, ViewId = 11, UsuarioId = 1 },
                new UsuarioView { Id = 12, ViewId = 12, UsuarioId = 1 },
                new UsuarioView { Id = 13, ViewId = 13, UsuarioId = 1 },
                new UsuarioView { Id = 14, ViewId = 14, UsuarioId = 1 },
                new UsuarioView { Id = 15, ViewId = 15, UsuarioId = 1 },
                new UsuarioView { Id = 16, ViewId = 16, UsuarioId = 1 },
                new UsuarioView { Id = 17, ViewId = 17, UsuarioId = 1 },
                new UsuarioView { Id = 18, ViewId = 18, UsuarioId = 1 },

                new UsuarioView { Id = 19, ViewId = 19, UsuarioId = 1 },
                new UsuarioView { Id = 20, ViewId = 20, UsuarioId = 1 },
                new UsuarioView { Id = 21, ViewId = 21, UsuarioId = 1 },
                new UsuarioView { Id = 22, ViewId = 22, UsuarioId = 1 },
                new UsuarioView { Id = 23, ViewId = 23, UsuarioId = 1 },
                new UsuarioView { Id = 24, ViewId = 24, UsuarioId = 1 },
                new UsuarioView { Id = 25, ViewId = 25, UsuarioId = 1 },
                new UsuarioView { Id = 26, ViewId = 26, UsuarioId = 1 },
                new UsuarioView { Id = 27, ViewId = 27, UsuarioId = 1 },
                new UsuarioView { Id = 28, ViewId = 28, UsuarioId = 1 },
                new UsuarioView { Id = 29, ViewId = 29, UsuarioId = 1 },
                new UsuarioView { Id = 30, ViewId = 30, UsuarioId = 1 },
                new UsuarioView { Id = 31, ViewId = 31, UsuarioId = 1 },
                new UsuarioView { Id = 32, ViewId = 32, UsuarioId = 1 },
                new UsuarioView { Id = 33, ViewId = 33, UsuarioId = 1 },
                new UsuarioView { Id = 34, ViewId = 40, UsuarioId = 1 },
                new UsuarioView { Id = 35, ViewId = 41, UsuarioId = 1 }
            );

        }
    }

}