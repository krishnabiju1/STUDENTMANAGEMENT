using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web;
using System.Web.Mvc;
using APIUSINGMVC;

namespace APIUSINGMVC.Controllers
{
    public class MVCController : Controller
    {
        private WEBAPIEntities db = new WEBAPIEntities();

        // GET: MVC
        public ActionResult Index()
        {
            //return View(db.WebApiTabs.ToList());
            IEnumerable<WebApiTab> webApiTabs = null;
            using (var client = new HttpClient())
            {
                client.BaseAddress = new Uri("http://localhost:61743/api/API/");
                var responseTask = client.GetAsync("getwebapitab");
                responseTask.Wait();
                var result = responseTask.Result;
                if (result.IsSuccessStatusCode)
                {
                    var readTask = result.Content.ReadAsAsync<IList<WebApiTab>>();
                    readTask.Wait();
                    webApiTabs = readTask.Result;
                }
                else
                {
                    webApiTabs = Enumerable.Empty<WebApiTab>();
                }

            }
            return View(webApiTabs);
        }

        // GET: MVC/Details/5
        public ActionResult Details(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            WebApiTab webApiTab = null;
            using (var client = new HttpClient())
            {
                client.BaseAddress = new Uri("http://localhost:61743/api/API/");
                var responseTask = client.GetAsync($"getwebapitab/{id}");
                responseTask.Wait();
                var result = responseTask.Result;
                if (result.IsSuccessStatusCode)
                {
                    var readTask = result.Content.ReadAsAsync<WebApiTab>();
                    readTask.Wait();
                    webApiTab = readTask.Result;
                }
                else
                {
                    webApiTab = new WebApiTab();
                }
            }
            return View(webApiTab);
        //        return HttpNotFound();
        //    }
        //    return View(webApiTab);
        }

        // GET: MVC/Create
        public ActionResult Create()
        {
            return View();
        }

        // POST: MVC/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to, for 
        // more details see https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create([Bind(Include = "Id,Name,Age,Mark")] WebApiTab webApiTab)
        {
            if (ModelState.IsValid)
            {
                db.WebApiTabs.Add(webApiTab);
                db.SaveChanges();
                return RedirectToAction("Index");
            }

            return View(webApiTab);
        }

        // GET: MVC/Edit/5
        public ActionResult Edit(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            WebApiTab webApiTab = null;
            using (var client = new HttpClient())
            {
                client.BaseAddress = new Uri("http://localhost:61743/api/API/");
                var responseTask = client.GetAsync($"getwebapitab/{id}");
                responseTask.Wait();
                var result = responseTask.Result;
                if (result.IsSuccessStatusCode)
                {
                    var readTask = result.Content.ReadAsAsync<WebApiTab>();
                    readTask.Wait();
                    webApiTab = readTask.Result;
                }
                else
                {
                    webApiTab = new WebApiTab();
                }
            }
            return View(webApiTab);
        }

        // POST: MVC/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to, for 
        // more details see https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit([Bind(Include = "Id,Name,Age,Mark")] WebApiTab webApiTab)
        {
            if (ModelState.IsValid)
            {
                //db.Entry(webApiTab).State = EntityState.Modified;
                //db.SaveChanges();
                using(var client = new HttpClient())
                {
                    client.BaseAddress = new Uri("http://localhost:62720/api/API/");
                    var postTask = client.PutAsJsonAsync<WebApiTab>($"putwebapitab/{webApiTab.Id}", webApiTab);
                    postTask.Wait();
                    var result = postTask.Result;
                    if (result.IsSuccessStatusCode)
                    {
                        return RedirectToAction("Index");
                    }
                }
                return RedirectToAction("Index");
            }
            return View(webApiTab);
        }

        // GET: MVC/Delete/5
        public ActionResult Delete(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            WebApiTab webApiTab = null;
            using (var client = new HttpClient())
            {
                client.BaseAddress = new Uri("http://localhost:61743/api/API/");
                var responseTask = client.GetAsync($"getwebapitab/{id}");
                responseTask.Wait();
                var result = responseTask.Result;
                if (result.IsSuccessStatusCode)
                {
                    var readTask = result.Content.ReadAsAsync<WebApiTab>();
                    readTask.Wait();
                    webApiTab = readTask.Result;
                }
                else
                {
                    webApiTab = new WebApiTab();
                }
            }
            return View(webApiTab);
            //WebApiTab webApiTab = db.WebApiTabs.Find(id);
            //if (webApiTab == null)
            //{
            //    return HttpNotFound();
            //}
            //return View(webApiTab);
        }

        // POST: MVC/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            using(var client=new HttpClient())
            {
                client.BaseAddress=new Uri("http://localhost:61743/api/API/");
                var postTask = client.DeleteAsync($"dedeletewebapitab/{id}");
                postTask.Wait();
                var result = postTask.Result;
                if (result.IsSuccessStatusCode)
                {
                    return RedirectToAction("Index");
                }
            }
            //WebApiTab webApiTab = db.WebApiTabs.Find(id);
            //db.WebApiTabs.Remove(webApiTab);
            //db.SaveChanges();
            return RedirectToAction("Delete");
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
