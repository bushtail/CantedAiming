using System.Reflection;
using JetBrains.Annotations;
using SPTarkov.DI.Annotations;
using SPTarkov.Server.Core.DI;

namespace CantedAiming;

[Injectable(TypePriority = OnLoadOrder.TraderRegistration - 2), UsedImplicitly]
public class CantedAiming(WTTServerCommonLib.WTTServerCommonLib wttServerCommonLib) : IOnLoad
{
    public async Task OnLoad()
    {
        await wttServerCommonLib
            .CustomItemServiceExtended
            .CreateCustomItems(Assembly.GetExecutingAssembly());
    }
}