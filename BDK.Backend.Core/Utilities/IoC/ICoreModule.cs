using Microsoft.Extensions.DependencyInjection;

namespace BDK.Backend.Core.Utilities.IoC
{
    public interface ICoreModule
    {
        void Load(IServiceCollection collection);
    }
}
