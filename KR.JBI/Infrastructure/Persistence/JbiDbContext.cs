using KR.JBI.Domain.Entities;
using KRJBI.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace KR.JBI.Infrastructure.Persistence;

public class JbiDbContext : DbContext
{
    public DbSet<MetalSortament> Sortaments { get; set; }
    public DbSet<SpecificationItem> SpecificationItems { get; set; }
    public DbSet<AssemblyRelation> AssemblyRelations { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        // Получаем системный путь к папке "Мои документы" текущего пользователя
        string documentsPath = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments);

        // Формируем чистый абсолютный путь к файлу БД
        string dbPath = System.IO.Path.Combine(documentsPath, "jbi_clean_m2m.db");

        // Подставляем его в SQLite
        optionsBuilder.UseSqlite($"Data Source={dbPath}");
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // Имя таблицы должно строго совпадать с именем в ошибке
        modelBuilder.Entity<SpecificationItem>().ToTable("SpecificationItems");
        modelBuilder.Entity<AssemblyRelation>().ToTable("AssemblyRelations");
        modelBuilder.Entity<MetalSortament>().ToTable("MetalSortaments").HasKey(s => s.Id);

        base.OnModelCreating(modelBuilder);
    }
}
