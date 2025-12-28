using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;

namespace APIUSINGMVC.API
{
    public class APIController : ApiController
    {
        WEBAPIEntities dbobj = new WEBAPIEntities();
        // GET: api/API
        [HttpGet]
        [Route("api/API/getwebapitab")]
        public IHttpActionResult GetWebApiTabs()
        {

            return Ok(dbobj.WebApiTabs.ToList());
        }
        public IEnumerable<string> Get()
        {
            return new string[] { "value1", "value2" };
        }

        // GET: api/API/5
        [HttpGet]
        [Route("api/API/getwebapitab/{id}")]
        public IHttpActionResult Get(int id)
        {
            WebApiTab webApiTab = dbobj.WebApiTabs.Find(id);
            if (webApiTab == null)
            {
                return NotFound();
            }
            return Ok(webApiTab);
        }

        // POST: api/API
        [HttpPost]
        [Route("api/API/postwebapitab")]
        public IHttpActionResult Post([FromBody] WebApiTab clsobj)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            dbobj.WebApiTabs.Add(clsobj);
            dbobj.SaveChanges();
            return Ok(200);
        }

        // PUT: api/API/5
        [HttpPut]
        [Route("api/API/putwebapitab/{id}")]
        public IHttpActionResult Put(int id, [FromBody]WebApiTab webApiTab)
        {
            dbobj.Entry(webApiTab).State = EntityState.Modified;
            dbobj.SaveChanges();
            return Ok(200);
        }

        // DELETE: api/API/5
        [HttpDelete]
        [Route("api/API/deletewebapitab/{id}")]
        public IHttpActionResult Delete(int id)
        {
            WebApiTab webApiTab = dbobj.WebApiTabs.Find(id);
            if (webApiTab == null)
            {
                return NotFound();
            }
            dbobj.WebApiTabs.Remove(webApiTab);
            dbobj.SaveChanges();
            return Ok(webApiTab);
        }
    }
}
