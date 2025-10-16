using System.Collections.Generic;
using System.Linq;
using System.Web.Http;
using System.Web.Http.Results;
using Microsoft.AspNet.OData;
using WebApplication10.Models;

namespace WebApplication10.Controllers
{
    public class UsersController : ODataController
    {
        public UsersController() { }

        // odata/users
        [EnableQuery]
        public IHttpActionResult Get()
        {
            return Ok(SampleData.Users);
        }

        // odata/users(1)
        [EnableQuery]
        public IHttpActionResult Get([FromODataUri] int key)
        {
            var user = SampleData.Users.SingleOrDefault(u => u.Id == key);
            if (user == null)
            {
                return NotFound();
            }

            return Ok(user);
        }

        // odata/users(1)/products
        [EnableQuery]
        public IHttpActionResult GetProducts([FromODataUri] int key)
        {
            var user = SampleData.Users.SingleOrDefault(u => u.Id == key);
            if (user == null)
            {
                return NotFound();
            }
            return Ok(user.Products);
        }

        // odata/users(1)/products(2)
        [EnableQuery]
        public IHttpActionResult GetUserProducts([FromODataUri] int key, [FromODataUri] int relatedKey)
        {
            var user = SampleData.Users.SingleOrDefault(u => u.Id == key);
            if (user == null)
            {
                return NotFound();
            }
            var product = user.Products.SingleOrDefault(p => p.Id == relatedKey);
            if (product == null)
            {
                return NotFound();
            }
            return Ok(product);
        }
    }
}