namespace KRJBI.Domain.Services;

using System;
using System.Collections.Generic;
using System.Linq;
using KR.JBI.Domain.Entities;
using KRJBI.Domain.Entities;


    public class SpecificationCalculator
    {
        private readonly List<SpecificationItem> _allItems;
        private readonly List<AssemblyRelation> _relations;
        private readonly List<MetalSortament> _sortaments;

        public SpecificationCalculator(List<SpecificationItem> allItems, List<AssemblyRelation> relations, List<MetalSortament> sortaments)
        {
            _allItems = allItems;
            _relations = relations;
            _sortaments = sortaments;
        }

        public double CalculateSingleUnitWeight(SpecificationItem item)
        {
            switch (item.Section)
            {
                case SpecificationSection.Detail:
                    // Длина стержня в метрах
                    double factor = item.LengthMm / 1000.0;

                    // Парсим строку сечения "12" или "4" в число для поиска в JSON
                    double inputDiameter = 0.0;
                    double.TryParse(item.Name?.Replace(',', '.'), System.Globalization.NumberStyles.Any, System.Globalization.CultureInfo.InvariantCulture, out inputDiameter);

                    // Ищем в rebars.json
                    var matchedSortament = _sortaments.FirstOrDefault(s =>
                        (string.Equals(s.ProfileType, "Rebar", StringComparison.OrdinalIgnoreCase) ||
                         string.Equals(s.ProfileType, "Арматура", StringComparison.OrdinalIgnoreCase)) &&
                        Math.Abs(s.Diameter - inputDiameter) < 0.001);

                    return matchedSortament != null ? factor * matchedSortament.Weight : 0.0;

                case SpecificationSection.StandardProduct:
                    return item.WeightCustom;

                case SpecificationSection.Material:
                    return 0.0;

                case SpecificationSection.AssemblyUnit:
                    // Рекурсивно собираем вес всех деталей внутри сборки
                    var childRelations = _relations.Where(r => r.ParentItemId == item.Id);
                    double totalWeight = 0;
                    foreach (var rel in childRelations)
                    {
                        var childItem = _allItems.FirstOrDefault(x => x.Id == rel.ChildItemId);
                        if (childItem != null)
                        {
                            totalWeight += CalculateSingleUnitWeight(childItem) * rel.Quantity;
                        }
                    }
                    return totalWeight;

                default:
                    return 0.0;
            }
        }

        public int CalculateTotalCountInJbi(SpecificationItem item, string targetJbi, int jbiMultiplier)
        {
            int pathsCount = CalculateCountsUpwardsForJbi(item.Id, targetJbi);
            if (pathsCount == 0)
            {
                return item.CountPerParent * jbiMultiplier;
            }
            return pathsCount * jbiMultiplier;
        }

        private int CalculateCountsUpwardsForJbi(int itemId, string targetJbi)
        {
            var parentRelations = _relations.Where(r => r.ChildItemId == itemId).ToList();
            if (!parentRelations.Any())
            {
                var rootRel = _relations.FirstOrDefault(r => r.ChildItemId == itemId && r.ParentItemId == 0);
                return (rootRel != null && string.Equals(rootRel.TargetJbiName, targetJbi, StringComparison.OrdinalIgnoreCase)) ? 1 : 0;
            }

            int totalFromParents = 0;
            foreach (var rel in parentRelations)
            {
                if (rel.ParentItemId == 0)
                {
                    if (string.Equals(rel.TargetJbiName, targetJbi, StringComparison.OrdinalIgnoreCase))
                    {
                        totalFromParents += rel.Quantity;
                    }
                }
                else
                {
                    totalFromParents += rel.Quantity * CalculateCountsUpwardsForJbi(rel.ParentItemId, targetJbi);
                }
            }
            return totalFromParents;
        }
    }


