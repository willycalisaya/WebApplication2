using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using WebApplication2.Models;

namespace WebApplication2.Controllers
{
    public class ProductsController : Controller
    {
        // GET: Products
        public ActionResult Index()
        {

            if (Session["products"] == null)
            {
                List<ProductModel> products = new List<ProductModel>
                {
                    new ProductModel { Id = 1, Name = "Laptop", Price = 2500, Stock = 10 },
                    new ProductModel { Id = 2, Name = "Mouse", Price = 60, Stock = 25 },
                    new ProductModel { Id = 3, Name = "Teclado", Price = 120, Stock = 15 }
                };
                Session["products"] = products;
            }

            var data = (List<ProductModel>)Session["products"];
            return View(data);
        }

        // GET: Products/Details/5
        public ActionResult Details(int id)
        {
            var products = (List<ProductModel>)Session["products"];
            var p = products.FirstOrDefault(x => x.Id == id);
            return View(p);
        }

        // GET: Products/Create
        public ActionResult Create()
        {
            return View();
        }

        // POST: Products/Create
        [HttpPost]
        public ActionResult Create(ProductModel model)
        {
            var products = (List<ProductModel>)Session["products"];

            // autoincremento simple
            int nextId = products.Count > 0 ? products.Max(x => x.Id) + 1 : 1;
            model.Id = nextId;

            products.Add(model);
            Session["products"] = products;

            return RedirectToAction("Index");
        }

        // GET: Products/Edit/5
        public ActionResult Edit(int id)
        {
            var products = (List<ProductModel>)Session["products"];
            var p = products.FirstOrDefault(x => x.Id == id);
            return View(p);
        }

        // POST: Products/Edit/5
        [HttpPost]
        public ActionResult Edit(ProductModel model)
        {
            var products = (List<ProductModel>)Session["products"];
            var p = products.FirstOrDefault(x => x.Id == model.Id);

            if (p != null)
            {
                p.Name = model.Name;
                p.Price = model.Price;
                p.Stock = model.Stock;
                Session["products"] = products;
            }

            return RedirectToAction("Index");
        }

        // GET: Products/Delete/5
        public ActionResult Delete(int id)
        {
            var products = (List<ProductModel>)Session["products"];
            var p = products.FirstOrDefault(x => x.Id == id);
            return View(p);
        }

        // POST: Products/Delete/5
        [HttpPost, ActionName("Delete")]
        public ActionResult DeleteConfirmed(int id)
        {
            var products = (List<ProductModel>)Session["products"];
            var p = products.FirstOrDefault(x => x.Id == id);

            if (p != null)
            {
                products.Remove(p);
                Session["products"] = products;
            }

            return RedirectToAction("Index");
        }
    }
}
