using Microsoft.EntityFrameworkCore;
using RecruitMind.Domain.Entities;

namespace RecruitMind.Infrastructure.Persistence;

public class RecruitMindDbContext : DbContext
{
    public RecruitMindDbContext(DbContextOptions<RecruitMindDbContext> options) : base(options)
    {
    }

    public DbSet<Empresa> Empresas => Set<Empresa>();
    public DbSet<Usuario> Usuarios => Set<Usuario>();
    public DbSet<Vaga> Vagas => Set<Vaga>();
    public DbSet<Requisito> Requisitos => Set<Requisito>();
    public DbSet<Candidato> Candidatos => Set<Candidato>();
    public DbSet<Curriculo> Curriculos => Set<Curriculo>();
    public DbSet<Candidatura> Candidaturas => Set<Candidatura>();
    public DbSet<AnaliseCompatibilidade> AnalisesCompatibilidade => Set<AnaliseCompatibilidade>();
    public DbSet<Entrevista> Entrevistas => Set<Entrevista>();
    public DbSet<HistoricoStatus> HistoricosStatus => Set<HistoricoStatus>();
    public DbSet<Observacao> Observacoes => Set<Observacao>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Empresa>(e =>
        {
            e.ToTable("empresa");
            e.HasKey(x => x.EmpresaId);
            e.Property(x => x.EmpresaId).HasColumnName("empresa_id");
            e.Property(x => x.Nome).HasColumnName("nome").HasMaxLength(150).IsRequired();
            e.Property(x => x.Cnpj).HasColumnName("cnpj").HasMaxLength(20);
            e.HasIndex(x => x.Cnpj).IsUnique();
            e.Property(x => x.Email).HasColumnName("email").HasMaxLength(150);
            e.Property(x => x.Telefone).HasColumnName("telefone").HasMaxLength(30);
            e.Property(x => x.CriadaEm).HasColumnName("criada_em");
        });

        modelBuilder.Entity<Usuario>(e =>
        {
            e.ToTable("usuario");
            e.HasKey(x => x.UsuarioId);
            e.Property(x => x.UsuarioId).HasColumnName("usuario_id");
            e.Property(x => x.EmpresaId).HasColumnName("empresa_id");
            e.Property(x => x.Nome).HasColumnName("nome").HasMaxLength(150).IsRequired();
            e.Property(x => x.Email).HasColumnName("email").HasMaxLength(150).IsRequired();
            e.HasIndex(x => x.Email).IsUnique();
            e.Property(x => x.SenhaHash).HasColumnName("senha_hash").IsRequired();
            e.Property(x => x.Perfil).HasColumnName("perfil").HasMaxLength(20).IsRequired();
            e.Property(x => x.Ativo).HasColumnName("ativo");
            e.Property(x => x.CriadoEm).HasColumnName("criado_em");
            e.HasOne(x => x.Empresa).WithMany(emp => emp.Usuarios).HasForeignKey(x => x.EmpresaId);
        });

        modelBuilder.Entity<Vaga>(e =>
        {
            e.ToTable("vaga");
            e.HasKey(x => x.VagaId);
            e.Property(x => x.VagaId).HasColumnName("vaga_id");
            e.Property(x => x.EmpresaId).HasColumnName("empresa_id");
            e.Property(x => x.Titulo).HasColumnName("titulo").HasMaxLength(150).IsRequired();
            e.Property(x => x.Descricao).HasColumnName("descricao").IsRequired();
            e.Property(x => x.Localizacao).HasColumnName("localizacao").HasMaxLength(150);
            e.Property(x => x.Modalidade).HasColumnName("modalidade").HasMaxLength(20);
            e.Property(x => x.Status).HasColumnName("status").HasMaxLength(20).IsRequired();
            e.Property(x => x.CriadaEm).HasColumnName("criada_em");
            e.Property(x => x.EncerradaEm).HasColumnName("encerrada_em");
            e.HasOne(x => x.Empresa).WithMany(emp => emp.Vagas).HasForeignKey(x => x.EmpresaId);
        });

        modelBuilder.Entity<Requisito>(e =>
        {
            e.ToTable("requisito");
            e.HasKey(x => x.RequisitoId);
            e.Property(x => x.RequisitoId).HasColumnName("requisito_id");
            e.Property(x => x.VagaId).HasColumnName("vaga_id");
            e.Property(x => x.Descricao).HasColumnName("descricao").IsRequired();
            e.Property(x => x.Tipo).HasColumnName("tipo").HasMaxLength(30).IsRequired();
            e.Property(x => x.Obrigatorio).HasColumnName("obrigatorio");
            e.Property(x => x.Peso).HasColumnName("peso");
            e.HasOne(x => x.Vaga).WithMany(v => v.Requisitos).HasForeignKey(x => x.VagaId).OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<Candidato>(e =>
        {
            e.ToTable("candidato");
            e.HasKey(x => x.CandidatoId);
            e.Property(x => x.CandidatoId).HasColumnName("candidato_id");
            e.Property(x => x.Nome).HasColumnName("nome").HasMaxLength(150).IsRequired();
            e.Property(x => x.Email).HasColumnName("email").HasMaxLength(150);
            e.Property(x => x.Telefone).HasColumnName("telefone").HasMaxLength(30);
            e.Property(x => x.CriadoEm).HasColumnName("criado_em");
        });

        modelBuilder.Entity<Curriculo>(e =>
        {
            e.ToTable("curriculo");
            e.HasKey(x => x.CurriculoId);
            e.Property(x => x.CurriculoId).HasColumnName("curriculo_id");
            e.Property(x => x.CandidatoId).HasColumnName("candidato_id");
            e.Property(x => x.NomeArquivo).HasColumnName("nome_arquivo").HasMaxLength(255).IsRequired();
            e.Property(x => x.TipoMime).HasColumnName("tipo_mime").HasMaxLength(100).IsRequired();
            e.Property(x => x.CaminhoPrivado).HasColumnName("caminho_privado").IsRequired();
            e.Property(x => x.TextoExtraido).HasColumnName("texto_extraido");
            e.Property(x => x.EnviadoEm).HasColumnName("enviado_em");
            e.Property(x => x.StatusProcessamento).HasColumnName("status_processamento").HasMaxLength(20).IsRequired();
            e.HasOne(x => x.Candidato).WithMany(c => c.Curriculos).HasForeignKey(x => x.CandidatoId);
        });

        modelBuilder.Entity<Candidatura>(e =>
        {
            e.ToTable("candidatura");
            e.HasKey(x => x.CandidaturaId);
            e.Property(x => x.CandidaturaId).HasColumnName("candidatura_id");
            e.Property(x => x.VagaId).HasColumnName("vaga_id");
            e.Property(x => x.CandidatoId).HasColumnName("candidato_id");
            e.Property(x => x.CurriculoId).HasColumnName("curriculo_id");
            e.Property(x => x.Status).HasColumnName("status").HasMaxLength(20).IsRequired();
            e.Property(x => x.CriadaEm).HasColumnName("criada_em");
            e.Property(x => x.AtualizadaEm).HasColumnName("atualizada_em");
            e.HasIndex(x => new { x.VagaId, x.CandidatoId }).IsUnique();
            e.HasOne(x => x.Vaga).WithMany(v => v.Candidaturas).HasForeignKey(x => x.VagaId);
            e.HasOne(x => x.Candidato).WithMany(c => c.Candidaturas).HasForeignKey(x => x.CandidatoId);
            e.HasOne(x => x.Curriculo).WithMany().HasForeignKey(x => x.CurriculoId);
        });

        modelBuilder.Entity<AnaliseCompatibilidade>(e =>
        {
            e.ToTable("analise_compatibilidade");
            e.HasKey(x => x.AnaliseId);
            e.Property(x => x.AnaliseId).HasColumnName("analise_id");
            e.Property(x => x.CandidaturaId).HasColumnName("candidatura_id");
            e.Property(x => x.Pontuacao).HasColumnName("pontuacao").HasPrecision(5, 2);
            e.Property(x => x.Justificativa).HasColumnName("justificativa").IsRequired();
            e.Property(x => x.CriteriosJson).HasColumnName("criterios_json").HasColumnType("jsonb");
            e.Property(x => x.VersaoModelo).HasColumnName("versao_modelo").HasMaxLength(100);
            e.Property(x => x.AnalisadaEm).HasColumnName("analisada_em");
            e.Property(x => x.RevisadaPorUsuarioId).HasColumnName("revisada_por_usuario_id");
            e.HasOne(x => x.Candidatura).WithOne(c => c.AnaliseCompatibilidade).HasForeignKey<AnaliseCompatibilidade>(x => x.CandidaturaId).OnDelete(DeleteBehavior.Cascade);
            e.HasOne(x => x.RevisadaPorUsuario).WithMany().HasForeignKey(x => x.RevisadaPorUsuarioId);
        });

        modelBuilder.Entity<Entrevista>(e =>
        {
            e.ToTable("entrevista");
            e.HasKey(x => x.EntrevistaId);
            e.Property(x => x.EntrevistaId).HasColumnName("entrevista_id");
            e.Property(x => x.CandidaturaId).HasColumnName("candidatura_id");
            e.Property(x => x.UsuarioId).HasColumnName("usuario_id");
            e.Property(x => x.DataHora).HasColumnName("data_hora");
            e.Property(x => x.Modalidade).HasColumnName("modalidade").HasMaxLength(30);
            e.Property(x => x.Observacoes).HasColumnName("observacoes");
            e.Property(x => x.Status).HasColumnName("status").HasMaxLength(20).IsRequired();
            e.HasOne(x => x.Candidatura).WithMany(c => c.Entrevistas).HasForeignKey(x => x.CandidaturaId).OnDelete(DeleteBehavior.Cascade);
            e.HasOne(x => x.Usuario).WithMany().HasForeignKey(x => x.UsuarioId);
        });

        modelBuilder.Entity<HistoricoStatus>(e =>
        {
            e.ToTable("historico_status");
            e.HasKey(x => x.HistoricoId);
            e.Property(x => x.HistoricoId).HasColumnName("historico_id");
            e.Property(x => x.CandidaturaId).HasColumnName("candidatura_id");
            e.Property(x => x.UsuarioId).HasColumnName("usuario_id");
            e.Property(x => x.StatusAnterior).HasColumnName("status_anterior").HasMaxLength(20);
            e.Property(x => x.StatusNovo).HasColumnName("status_novo").HasMaxLength(20).IsRequired();
            e.Property(x => x.Observacao).HasColumnName("observacao");
            e.Property(x => x.AlteradoEm).HasColumnName("alterado_em");
            e.HasOne(x => x.Candidatura).WithMany(c => c.HistoricosStatus).HasForeignKey(x => x.CandidaturaId).OnDelete(DeleteBehavior.Cascade);
            e.HasOne(x => x.Usuario).WithMany().HasForeignKey(x => x.UsuarioId);
        });

        modelBuilder.Entity<Observacao>(e =>
        {
            e.ToTable("observacao");
            e.HasKey(x => x.ObservacaoId);
            e.Property(x => x.ObservacaoId).HasColumnName("observacao_id");
            e.Property(x => x.CandidaturaId).HasColumnName("candidatura_id");
            e.Property(x => x.UsuarioId).HasColumnName("usuario_id");
            e.Property(x => x.Texto).HasColumnName("texto").IsRequired();
            e.Property(x => x.CriadaEm).HasColumnName("criada_em");
            e.HasOne(x => x.Candidatura).WithMany(c => c.Observacoes).HasForeignKey(x => x.CandidaturaId).OnDelete(DeleteBehavior.Cascade);
            e.HasOne(x => x.Usuario).WithMany().HasForeignKey(x => x.UsuarioId);
        });
    }
}
