using BDK.Backend.Core.Aspects.Exception;
using Castle.DynamicProxy;
using System.Reflection;

namespace BDK.Backend.Core.Utilities.Interceptors
{
    public class AspectInterceptorSelector : IInterceptorSelector
    {
        public IInterceptor[] SelectInterceptors(Type type, MethodInfo method, IInterceptor[] interceptors)
        {
            var classAttributes = type.GetCustomAttributes<MethodInterceptionBaseAttribute>
                (true).ToList();
            var methodAttributes = type.GetMethod(method.Name)
                .GetCustomAttributes<MethodInterceptionBaseAttribute>(true);
            classAttributes.AddRange(methodAttributes);
            classAttributes.Add(new ExceptionLogAspect { Priority = -1 });

            return classAttributes.OrderBy(x => x.Priority).ToArray();
        }

    }
}
