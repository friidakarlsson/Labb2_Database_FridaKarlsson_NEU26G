using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace Labb2_Database_FridaKarlsson_NEU26G.Models;

public partial class Labb1FridaKarlssonNeu26gContext : DbContext
{
    public Labb1FridaKarlssonNeu26gContext()
    {
    }

    public Labb1FridaKarlssonNeu26gContext(DbContextOptions<Labb1FridaKarlssonNeu26gContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Butiker> Butikers { get; set; }

    public virtual DbSet<Böcker> Böckers { get; set; }

    public virtual DbSet<Författare> Författares { get; set; }

    public virtual DbSet<FörsäljningPerButik> FörsäljningPerButiks { get; set; }

    public virtual DbSet<Genrer> Genrers { get; set; }

    public virtual DbSet<Kunder> Kunders { get; set; }

    public virtual DbSet<Lagersaldo> Lagersaldos { get; set; }

    public virtual DbSet<Orderrader> Orderraders { get; set; }

    public virtual DbSet<Ordrar> Ordrars { get; set; }

    public virtual DbSet<Personal> Personals { get; set; }

    public virtual DbSet<TitlarPerFörfattare> TitlarPerFörfattares { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseSqlServer("Server=localhost;Database=Labb1_FridaKarlsson_NEU26G;Trusted_Connection=True;TrustServerCertificate=True;");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Butiker>(entity =>
        {
            entity.HasKey(e => e.ButikId).HasName("PK__Butiker__B5D66BFA62B13D10");

            entity.ToTable("Butiker");

            entity.HasIndex(e => e.Butiksnamn, "UQ_Butiker_Butiksnamn").IsUnique();

            entity.HasIndex(e => e.Epost, "UQ_Butiker_Epost").IsUnique();

            entity.HasIndex(e => e.Telefonnummer, "UQ_Butiker_Telefonnummer").IsUnique();

            entity.Property(e => e.ButikId).HasColumnName("ButikID");
            entity.Property(e => e.Adress).HasMaxLength(100);
            entity.Property(e => e.Butiksnamn).HasMaxLength(50);
            entity.Property(e => e.Epost).HasMaxLength(100);
            entity.Property(e => e.Postnummer).HasMaxLength(10);
            entity.Property(e => e.Postort).HasMaxLength(50);
            entity.Property(e => e.Telefonnummer).HasMaxLength(20);
        });

        modelBuilder.Entity<Böcker>(entity =>
        {
            entity.HasKey(e => e.Isbn13);

            entity.ToTable("Böcker");

            entity.Property(e => e.Isbn13)
                .HasMaxLength(13)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("ISBN13");
            entity.Property(e => e.Pris).HasColumnType("decimal(10, 2)");
            entity.Property(e => e.Språk).HasMaxLength(50);
            entity.Property(e => e.Titel).HasMaxLength(200);

            entity.HasMany(d => d.Författars).WithMany(p => p.Isbn13s)
                .UsingEntity<Dictionary<string, object>>(
                    "BöckerFörfattare",
                    r => r.HasOne<Författare>().WithMany()
                        .HasForeignKey("FörfattarId")
                        .OnDelete(DeleteBehavior.ClientSetNull)
                        .HasConstraintName("FK_BöckerFörfattare_Författare"),
                    l => l.HasOne<Böcker>().WithMany()
                        .HasForeignKey("Isbn13")
                        .OnDelete(DeleteBehavior.ClientSetNull)
                        .HasConstraintName("FK_BöckerFörfattare_Böcker"),
                    j =>
                    {
                        j.HasKey("Isbn13", "FörfattarId");
                        j.ToTable("BöckerFörfattare");
                        j.IndexerProperty<string>("Isbn13")
                            .HasMaxLength(13)
                            .IsUnicode(false)
                            .IsFixedLength()
                            .HasColumnName("ISBN13");
                        j.IndexerProperty<int>("FörfattarId").HasColumnName("FörfattarID");
                    });

            entity.HasMany(d => d.Genres).WithMany(p => p.Isbn13s)
                .UsingEntity<Dictionary<string, object>>(
                    "BöckerGenrer",
                    r => r.HasOne<Genrer>().WithMany()
                        .HasForeignKey("GenreId")
                        .OnDelete(DeleteBehavior.ClientSetNull)
                        .HasConstraintName("FK_BöckerGenrer_Genrer"),
                    l => l.HasOne<Böcker>().WithMany()
                        .HasForeignKey("Isbn13")
                        .OnDelete(DeleteBehavior.ClientSetNull)
                        .HasConstraintName("FK_BöckerGenrer_Böcker"),
                    j =>
                    {
                        j.HasKey("Isbn13", "GenreId");
                        j.ToTable("BöckerGenrer");
                        j.IndexerProperty<string>("Isbn13")
                            .HasMaxLength(13)
                            .IsUnicode(false)
                            .IsFixedLength()
                            .HasColumnName("ISBN13");
                        j.IndexerProperty<int>("GenreId").HasColumnName("GenreID");
                    });
        });

        modelBuilder.Entity<Författare>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Författa__3214EC27BE0DCAFB");

            entity.ToTable("Författare");

            entity.HasIndex(e => new { e.Förnamn, e.Efternamn, e.Födelsedatum }, "UQ_Författare_Namn_Födelsedatum").IsUnique();

            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.Efternamn).HasMaxLength(50);
            entity.Property(e => e.Förnamn).HasMaxLength(50);
        });

        modelBuilder.Entity<FörsäljningPerButik>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("FörsäljningPerButik");

            entity.Property(e => e.AntalOrdrar).HasColumnName("Antal ordrar");
            entity.Property(e => e.Butiksnamn).HasMaxLength(50);
            entity.Property(e => e.Snittordervärde).HasColumnType("decimal(10, 2)");
            entity.Property(e => e.SåldaBöcker).HasColumnName("Sålda böcker");
            entity.Property(e => e.TotalFörsäljning)
                .HasColumnType("decimal(38, 2)")
                .HasColumnName("Total försäljning");
            entity.Property(e => e.UnikaTitlarSålda).HasColumnName("Unika titlar sålda");
        });

        modelBuilder.Entity<Genrer>(entity =>
        {
            entity.HasKey(e => e.GenreId).HasName("PK__Genrer__0385055E696303FA");

            entity.ToTable("Genrer");

            entity.HasIndex(e => e.Namn, "UQ_Genrer_Namn").IsUnique();

            entity.Property(e => e.GenreId).HasColumnName("GenreID");
            entity.Property(e => e.Namn)
                .HasMaxLength(200)
                .HasDefaultValue("Ospecificerad");
        });

        modelBuilder.Entity<Kunder>(entity =>
        {
            entity.HasKey(e => e.KundId).HasName("PK__Kunder__F2B5DE8C94669DBF");

            entity.ToTable("Kunder");

            entity.HasIndex(e => e.Epost, "UQ_Kunder_Epost").IsUnique();

            entity.Property(e => e.Efternamn).HasMaxLength(50);
            entity.Property(e => e.Epost).HasMaxLength(100);
            entity.Property(e => e.Förnamn).HasMaxLength(50);
            entity.Property(e => e.MedlemSedan).HasColumnName("Medlem_sedan");
            entity.Property(e => e.Telefonnummer).HasMaxLength(50);
        });

        modelBuilder.Entity<Lagersaldo>(entity =>
        {
            entity.HasKey(e => new { e.ButikId, e.Isbn });

            entity.ToTable("Lagersaldo");

            entity.Property(e => e.ButikId).HasColumnName("ButikID");
            entity.Property(e => e.Isbn)
                .HasMaxLength(13)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("ISBN");

            entity.HasOne(d => d.Butik).WithMany(p => p.Lagersaldos)
                .HasForeignKey(d => d.ButikId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Lagersaldo_Butiker");

            entity.HasOne(d => d.IsbnNavigation).WithMany(p => p.Lagersaldos)
                .HasForeignKey(d => d.Isbn)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Lagersaldo_Böcker");
        });

        modelBuilder.Entity<Orderrader>(entity =>
        {
            entity.HasKey(e => new { e.OrderId, e.Isbn13 });

            entity.ToTable("Orderrader");

            entity.Property(e => e.OrderId).HasColumnName("OrderID");
            entity.Property(e => e.Isbn13)
                .HasMaxLength(13)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("ISBN13");
            entity.Property(e => e.PrisStyck)
                .HasColumnType("decimal(10, 2)")
                .HasColumnName("Pris_styck");

            entity.HasOne(d => d.Isbn13Navigation).WithMany(p => p.Orderraders)
                .HasForeignKey(d => d.Isbn13)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Orderrader_Böcker");

            entity.HasOne(d => d.Order).WithMany(p => p.Orderraders)
                .HasForeignKey(d => d.OrderId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Orderrader_Ordrar");
        });

        modelBuilder.Entity<Ordrar>(entity =>
        {
            entity.HasKey(e => e.OrderId).HasName("PK__Ordrar__C3905BAF712B81BB");

            entity.ToTable("Ordrar");

            entity.Property(e => e.OrderId).HasColumnName("OrderID");
            entity.Property(e => e.Betalsätt).HasMaxLength(20);
            entity.Property(e => e.ButikId).HasColumnName("ButikID");
            entity.Property(e => e.KundId).HasColumnName("KundID");
            entity.Property(e => e.Orderdatum)
                .HasPrecision(0)
                .HasDefaultValueSql("(getdate())");
            entity.Property(e => e.PersonalId).HasColumnName("PersonalID");

            entity.HasOne(d => d.Butik).WithMany(p => p.Ordrars)
                .HasForeignKey(d => d.ButikId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Ordrar_Butiker");

            entity.HasOne(d => d.Kund).WithMany(p => p.Ordrars)
                .HasForeignKey(d => d.KundId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Ordrar_Kunder");

            entity.HasOne(d => d.Personal).WithMany(p => p.Ordrars)
                .HasPrincipalKey(p => new { p.ButikId, p.PersonalId })
                .HasForeignKey(d => new { d.ButikId, d.PersonalId })
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Ordrar_Personal_Butik");
        });

        modelBuilder.Entity<Personal>(entity =>
        {
            entity.HasKey(e => e.PersonalId).HasName("PK__Personal__283437130728DC53");

            entity.ToTable("Personal");

            entity.HasIndex(e => new { e.ButikId, e.PersonalId }, "UQ_Personal_Butik").IsUnique();

            entity.Property(e => e.PersonalId).HasColumnName("PersonalID");
            entity.Property(e => e.Anställningsdatum).HasDefaultValueSql("(getdate())");
            entity.Property(e => e.ButikId).HasColumnName("ButikID");
            entity.Property(e => e.Efternamn).HasMaxLength(50);
            entity.Property(e => e.Förnamn).HasMaxLength(50);
            entity.Property(e => e.Titel).HasMaxLength(100);

            entity.HasOne(d => d.Butik).WithMany(p => p.Personals)
                .HasForeignKey(d => d.ButikId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Personal_Butiker");
        });

        modelBuilder.Entity<TitlarPerFörfattare>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("TitlarPerFörfattare");

            entity.Property(e => e.Lagervärde).HasColumnType("decimal(38, 2)");
            entity.Property(e => e.Namn).HasMaxLength(101);
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
