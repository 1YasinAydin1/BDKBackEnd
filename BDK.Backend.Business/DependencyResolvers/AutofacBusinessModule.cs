using Autofac;
using Autofac.Extras.DynamicProxy;
using BDK.Backend.Business.Abstract;
using BDK.Backend.Business.Concrete;
using BDK.Backend.Core.Helpers;
using BDK.Backend.Core.Helpers.Concrete;
using BDK.Backend.Core.Utilities.Interceptors;
using BDK.Backend.Core.Utilities.Security.Jwt;
using BDK.Backend.DataAccess.Abstract.Repository;
using BDK.Backend.DataAccess.Concrete.Repositories;
using BDK.Backend.Entities.Concrete;
using BDK.Backend.Project.Communication.EmailManager;
using Castle.DynamicProxy;

namespace BDK.Backend.Business.DependencyResolvers
{
    public class AutofacBusinessModule : Module
    {
        protected override void Load(ContainerBuilder builder)
        {
            builder.RegisterType<UserService>().As<IUserService>();
            builder.RegisterType<EmailManager>().As<IEmailManager>();
            builder.RegisterType<TenantService>().As<ITenantService>();
            builder.RegisterType<ProgressPaymentService>().As<IProgressPaymentService>();
            builder.RegisterType<DefinitionService>().As<IDefinitionService>();
            builder.RegisterType<ExpenseService>().As<IExpenseService>();
            builder.RegisterType<SteelConcreteService>().As<ISteelConcreteService>();
            builder.RegisterType<InventoryTrackingService>().As<IInventoryTrackingService>();
            builder.RegisterType<InventoryReportService>().As<IInventoryReportService>();
            builder.RegisterType<TaskManagementService>().As<ITaskManagementService>();
            builder.RegisterType<EmployeeDefinitionService>().As<IEmployeeDefinitionService>();
            builder.RegisterType<TimeSheetService>().As<ITimeSheetService>();
            builder.RegisterType<PeriodicInspectionService>().As<IPeriodicInspectionService>();
            builder.RegisterType<DocumentService>().As<IDocumentService>();
            

            builder.RegisterType<TenantRepository>().As<ITenantRepository>();
            builder.RegisterType<UserRepository>().As<IUserRepository>();
            builder.RegisterType<ProgressPaymentRepository>().As<IProgressPaymentRepository>();
            builder.RegisterType<DefinitionRepository>().As<IDefinitionRepository>();
            builder.RegisterType<ExpenseRepository>().As<IExpenseRepository>();
            builder.RegisterType<SteelConcreteRepository>().As<ISteelConcreteRepository>();
            builder.RegisterType<InventoryTrackingRepository>().As<IInventoryTrackingRepository>();
            builder.RegisterType<InventoryUsersRepository>().As<IInventoryUsersRepository>();
            builder.RegisterType<InventoryReportRepository>().As<IInventoryReportRepository>();
            builder.RegisterType<TaskManagementRepository>().As<ITaskManagementRepository>();
            builder.RegisterType<EmployeeDefinitionRepository>().As<IEmployeeDefinitionRepository>();
            builder.RegisterType<TimeSheetRepository>().As<ITimeSheetRepository>();
            builder.RegisterType<PeriodicInspectionRepository>().As<IPeriodicInspectionRepository>();
            builder.RegisterType<DocumentRepository>().As<IDocumentRepository>();
            

            builder.RegisterType<JwtHelper>().As<IJwtHelper>();
            builder.RegisterType<HttpAccessorHelper>().As<IHttpAccessorHelper>();

            var assemblyBusiness = System.Reflection.Assembly.GetExecutingAssembly();
            var assemblyDataAccess = System.Reflection.Assembly.Load("BDK.Backend.DataAccess");

            builder.RegisterAssemblyTypes(assemblyBusiness, assemblyDataAccess).AsImplementedInterfaces()
                .EnableInterfaceInterceptors(new ProxyGenerationOptions()
                {
                    Selector = new AspectInterceptorSelector()
                });
        }
    }
}
