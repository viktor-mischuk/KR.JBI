using KR.JBI.Infrastructure.Persistence;
using KR.JBI.Domain.Entities;
using KRJBI.Domain.Abstractions;
using KRJBI.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json;
using System.IO;

namespace KR.JBI.Infrastructure.Repositories;



    public class SpecificationRepository : ISpecificationRepository
    {
    // ИСПРАВЛЕНО: Меняем имя файла на rebars.json
    private readonly string _jsonFilePath = Path.Combine(
     Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments),
     "rebars.json");



    public List<SpecificationItem> GetAllItems()
        {
            using (var db = new JbiDbContext()) return db.SpecificationItems.AsNoTracking().ToList();
        }

        public List<AssemblyRelation> GetRelations()
        {
            using (var db = new JbiDbContext()) return db.AssemblyRelations.AsNoTracking().ToList();
        }

    public List<MetalSortament> GetSortaments()
    {
        try
        {
            if (!File.Exists(_jsonFilePath)) return new List<MetalSortament>();

            string jsonContent = File.ReadAllText(_jsonFilePath);
            var result = JsonConvert.DeserializeObject<List<MetalSortament>>(jsonContent);
            return result ?? new List<MetalSortament>();
        }
        catch (Exception)
        {
            return new List<MetalSortament>(); // Защита от падения при повреждении JSON
        }
    }


    public void AddItem(SpecificationItem item, int? parentId, int quantity, string targetJbiName)
    {
        // Открываем изолированное подключение к SQLite, полностью очищенное от старого кэша ввода формы
        using (var db = new JbiDbContext())
        {
            // 1. Принудительно разрываем связь со старым трекингом, если он застрял в памяти
            db.Entry(item).State = Microsoft.EntityFrameworkCore.EntityState.Added;

            // 2. Добавляем и фиксируем сам элемент спецификации
            db.SpecificationItems.Add(item);
            db.SaveChanges(); // Теперь SQLite ГАРАНТИРОВАННО запишет реальную длину и сгенерирует Id

            // 3. Создаем и привязываем связь Многие-ко-Многим в графе проекта
            var relation = new AssemblyRelation
            {
                ParentItemId = parentId ?? 0, // 0 если корень, или ID каркаса
                ChildItemId = item.Id,        // Полученный из базы Id новой детали
                Quantity = quantity,
                TargetJbiName = targetJbiName
            };

            db.AssemblyRelations.Add(relation);
            db.SaveChanges(); // Фиксируем связь в SQLite
        }
    }

    public void UpdateItem(SpecificationItem item, int? parentId, int quantity, string targetJbiName)
    {
        using (var db = new JbiDbContext())
        {
            // Обновляем параметры самого элемента
            db.SpecificationItems.Update(item);
            db.SaveChanges();

            // Ищем старую связь этого элемента на текущем уровне графа ЖБИ и обновляем её
            var existingRelation = db.AssemblyRelations.FirstOrDefault(r => r.ChildItemId == item.Id && r.TargetJbiName == targetJbiName);
            if (existingRelation != null)
            {
                existingRelation.ParentItemId = parentId ?? 0;
                existingRelation.Quantity = quantity;
                db.AssemblyRelations.Update(existingRelation);
            }
            db.SaveChanges();
        }
    }

    public void DeleteItem(int itemId, string targetJbiName)
    {
        using (var db = new JbiDbContext())
        {
            // 1. Находим и удаляем сам элемент из спецификации
            var item = db.SpecificationItems.FirstOrDefault(i => i.Id == itemId);
            if (item != null)
            {
                db.SpecificationItems.Remove(item);
            }

            // 2. Каскадно удаляем все связи Many-to-Many, где этот элемент был родителем или ребенком
            var relatedConnections = db.AssemblyRelations
                .Where(r => r.ChildItemId == itemId || r.ParentItemId == itemId)
                .ToList();

            if (relatedConnections.Any())
            {
                db.AssemblyRelations.RemoveRange(relatedConnections);
            }

            db.SaveChanges();
        }
    }

    public void EnsureDatabaseCreated()
    {
        using (var db = new JbiDbContext())
        {
            // 1. Первичная инициализация файла базы данных
            db.Database.EnsureCreated();

            // 2. ГАРАНТИЯ: Принудительно создаем таблицу элементов спецификации через сырой SQL, 
            // если EF Core пропустил ее создание
            string createItemsTableSql = @"
            CREATE TABLE IF NOT EXISTS SpecificationItems (
                Id INTEGER PRIMARY KEY AUTOINCREMENT,
                RootElementName TEXT NOT NULL,
                RootElementCount INTEGER NOT NULL,
                Section INTEGER NOT NULL,
                Name TEXT NOT NULL,
                SteelMark TEXT NULL,
                ProfileType TEXT NULL,
                CountPerParent INTEGER NOT NULL,
                LengthMm REAL NOT NULL,
                WidthMm REAL NOT NULL,
                WeightCustom REAL NOT NULL,
                VolumeM3 REAL NOT NULL
            );";
            db.Database.ExecuteSqlRaw(createItemsTableSql);

            // 3. Принудительно создаем таблицу связей Многие-ко-Многим
            string createRelationsTableSql = @"
            CREATE TABLE IF NOT EXISTS AssemblyRelations (
                Id INTEGER PRIMARY KEY AUTOINCREMENT,
                ParentItemId INTEGER NOT NULL,
                ChildItemId INTEGER NOT NULL,
                Quantity INTEGER NOT NULL,
                TargetJbiName TEXT NOT NULL
            );";
            db.Database.ExecuteSqlRaw(createRelationsTableSql);
        }
    }
}


