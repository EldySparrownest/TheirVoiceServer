using Microsoft.EntityFrameworkCore;
using TheirVoiceServer.Entities;

namespace TheirVoiceServer;

public partial class TheirVoiceServerContext : DbContext
{
    public TheirVoiceServerContext()
    {
    }

    public TheirVoiceServerContext(DbContextOptions<TheirVoiceServerContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Language> Languages { get; set; }

    public virtual DbSet<MetaEntry> Meta { get; set; }

    public virtual DbSet<Prompt> Prompts { get; set; }

    public virtual DbSet<PromptLoc> PromptLocs { get; set; }

    public virtual DbSet<PromptTestLogging> PromptTestLoggings { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Language>(entity =>
        {
            entity.ToTable("Language");

            entity.Property(e => e.Id).ValueGeneratedOnAdd();
            entity.Property(e => e.Name).HasColumnType("varchar");
        });

        modelBuilder.Entity<MetaEntry>(entity =>
        {
            entity.HasKey(e => e.Key);

            entity.Property(e => e.Key).HasColumnType("varchar");
            entity.Property(e => e.Value).HasColumnType("varchar");
        });

        modelBuilder.Entity<Prompt>(entity =>
        {
            entity.ToTable("Prompt");

            entity.Property(e => e.Id).ValueGeneratedOnAdd();
            entity.Property(e => e.Name).HasColumnType("varchar");
        });

        modelBuilder.Entity<PromptLoc>(entity =>
        {
            entity.ToTable("PromptLoc");

            entity.Property(e => e.Id).ValueGeneratedOnAdd();

            entity.HasOne(d => d.Lang).WithMany(p => p.PromptLocs).HasForeignKey(d => d.LangId);

            entity.HasOne(d => d.Prompt).WithMany(p => p.PromptLocs).HasForeignKey(d => d.PromptId);
        });

        modelBuilder.Entity<PromptTestLogging>(entity =>
        {
            entity.ToTable("PromptTestLogging");

            entity.Property(e => e.Id).ValueGeneratedOnAdd();

            entity.HasOne(d => d.Lang).WithMany(p => p.PromptTestLoggings)
                .HasForeignKey(d => d.LangId)
                .OnDelete(DeleteBehavior.ClientSetNull);

            entity.HasOne(d => d.Prompt).WithMany(p => p.PromptTestLoggings)
                .HasForeignKey(d => d.PromptId)
                .OnDelete(DeleteBehavior.ClientSetNull);
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
