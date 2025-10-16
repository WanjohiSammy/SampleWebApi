using System.Linq;
using System.Web.Http;
using Microsoft.AspNet.OData.Builder;
using Microsoft.AspNet.OData.Extensions;
using WebApplication10.Models;

namespace WebApplication10
{
    public static class WebApiConfig
    {
        public static void Register(HttpConfiguration config)
        {
            var builder = new ODataConventionModelBuilder();
            var users = builder.EntitySet<User>("Users");
            users.EntityType.HasKey(u => u.Id);
            users.EntityType.HasMany(u => u.Products);

            builder.EntitySet<Product>("Products");

            config.MapODataServiceRoute(
                routeName: "odata",
                routePrefix: "odata",
                model: builder.GetEdmModel());

            config.Select().Expand().Filter().OrderBy().MaxTop(null).Count();
        }
    }
}
