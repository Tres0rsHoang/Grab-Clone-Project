using System.Diagnostics;
using System.Reflection;
using Microsoft.AspNetCore.Mvc.Controllers;
using Microsoft.OpenApi.Models;
using SomeSandwich.Booking.UseCases.Users.AddUser;
using Swashbuckle.AspNetCore.SwaggerGen;
using Unchase.Swashbuckle.AspNetCore.Extensions.Extensions;

namespace SomeSandwich.Booking.Customer.Infrastructure.Startup;

/// <summary>
/// Swagger generation options.
/// </summary>
public class SwaggerGeneratorOptionsSetup
{
    /// <summary>
    /// Setup.
    /// </summary>
    /// <param name="options"></param>
    public void Setup(SwaggerGenOptions options)
    {
        var fileVersionInfo = FileVersionInfo.GetVersionInfo(Assembly.GetExecutingAssembly().Location);

        options.SwaggerDoc("v1",
            new OpenApiInfo { Version = fileVersionInfo.ProductVersion, Title = "Booking Customer API" });
        options.AddSecurityDefinition("Bearer",
            new OpenApiSecurityScheme
            {
                Description = "Insert JWT token to the field.",
                Scheme = "bearer",
                BearerFormat = "JWT",
                Name = "bearer",
                Type = SecuritySchemeType.Http
            });

        // TODO: Add assembly here.
        options.IncludeXmlCommentsWithRemarks(GetAssemblyLocationByType(GetType()));
        options.IncludeXmlCommentsWithRemarks(GetAssemblyLocationByType(typeof(CreateUserCommand)));
        options.IncludeXmlCommentsFromInheritDocs(includeRemarks: true);

        options.SchemaFilter<SwaggerExampleSetterSchemaFilter>();
        options.SchemaFilter<SwaggerEnumDescriptionSchemaOperationFilter>();
        options.OperationFilter<SwaggerEnumDescriptionSchemaOperationFilter>();
        options.OperationFilter<SwaggerSecurityRequirementsOperationFilter>();

        // Group by ApiExplorerSettings.GroupName name.
        options.TagActionsBy(apiDescription => new[] { apiDescription.GroupName });
        options.DocInclusionPredicate((_, api) => !string.IsNullOrWhiteSpace(api.GroupName));

        options.CustomOperationIds(a =>
            a.ActionDescriptor is ControllerActionDescriptor controllerActionDescriptor
                ? string.Concat(controllerActionDescriptor.ControllerName, "/", controllerActionDescriptor.ActionName)
                : string.Empty);

        options.UseDateOnlyTimeOnlyStringConverters();
    }

    private static string GetAssemblyLocationByType(Type type) =>
        System.IO.Path.Combine(AppContext.BaseDirectory, $"{type.Assembly.GetName().Name}.xml");
}
