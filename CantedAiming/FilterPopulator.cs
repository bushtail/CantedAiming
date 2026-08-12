using JetBrains.Annotations;
using SPTarkov.DI.Annotations;
using SPTarkov.Server.Core.DI;
using SPTarkov.Server.Core.Models.Common;
using SPTarkov.Server.Core.Models.Enums;
using SPTarkov.Server.Core.Models.Spt.Tables;

namespace CantedAiming;

[Injectable(TypePriority = OnLoadOrder.TraderRegistration - 1), UsedImplicitly]
public class FilterPopulator(TemplateTable templateTable) : IOnLoad
{
    public Task OnLoadAsync(CancellationToken ct)
    {
        var itemsDb = templateTable.Items;
        HashSet<MongoId>? filters = null;
        if (itemsDb.TryGetValue(ItemTpl.RECEIVER_M4A1_556X45_UPPER, out var upper))
        {
            foreach (var slot in upper.Properties?.Slots!)
            {
                if (slot.Name != "mod_scope") continue;
                foreach (var filter in slot.Properties?.Filters!)
                {
                    filters = filter.Filter!;
                }
            }
        }

        if (filters == null) return Task.CompletedTask;
        
        if (filters.Contains("69069986473b8fd5e80545f3"))
            filters.Remove("69069986473b8fd5e80545f3");

        if (itemsDb.TryGetValue("69069986473b8fd5e80545f3", out var canted))
        {
            canted
                .Properties?
                .Slots?
                .First()
                .Properties?
                .Filters?
                .First()
                .Filter = filters;
        }

        return Task.CompletedTask;
    }
}