using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;
using _129_14_KMC.API.Models;

namespace _129_14_KMC.API.Controllers
{
    public class CategoryController : ApiController
    {
        private EventDBContext db = new EventDBContext();

        [HttpGet]
        public IHttpActionResult GetAllCategories()
        {
            try
            {
                var categories = db.Categories.ToList();

                if (categories == null || categories.Count == 0)
                {
                    return NotFound();
                }

                return Ok(categories);
            }
            catch (Exception ex)
            {
                return InternalServerError(ex);
            }
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                db.Dispose();
            }
            base.Dispose(disposing);
        }
    }
}