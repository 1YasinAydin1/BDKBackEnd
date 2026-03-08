using BDK.Backend.Core.CrossCuttingConcerns.Logging.SeriLog;
using BDK.Backend.Core.Helpers;
using BDK.Backend.Core.Helpers.Concrete;
using BDK.Backend.Core.Utilities.IoC;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.DependencyInjection;
using System.Diagnostics;

namespace BDK.Backend.Core.DependencyResolvers
{
    public class CoreModule : ICoreModule
    {
        public void Load(IServiceCollection collection)
        {
            collection.AddMemoryCache();
            collection.AddSingleton<ISeriLogService, SerilogService>();
            collection.AddSingleton<IHttpAccessorHelper, HttpAccessorHelper>();
            collection.AddSingleton<IHttpContextAccessor, HttpContextAccessor>();
            collection.AddSingleton<Stopwatch>();
        }
    }
}
