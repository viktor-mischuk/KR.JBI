using KR.JBI.Domain.Entities;
using KRJBI.Domain.Entities;

namespace KRJBI.Domain.Abstractions;

public interface ISpecificationRepository
{
    List<SpecificationItem> GetAllItems();
    List<AssemblyRelation> GetRelations();
    List<MetalSortament> GetSortaments();
    void AddItem(SpecificationItem item, int? parentId, int quantity, string targetJbiName);
    void UpdateItem(SpecificationItem item, int? parentId, int quantity, string targetJbiName);
    void DeleteItem(int itemId, string targetJbiName);


    void EnsureDatabaseCreated();
}
