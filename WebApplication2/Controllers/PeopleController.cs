using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using WebApplication2.Models;

namespace WebApplication2.Controllers
{
    public class PeopleController : Controller
    {
        // GET: People
        List<PersonModel> people = new List<PersonModel>();
        public ActionResult Index()
        {
            if (Session["people"]== null)
            {

            }


            people = new List<PersonModel>
            { 

                new PersonModel { Id = 1, FirstName= "John", LastName = "Dae"},
                new PersonModel { Id = 1, FirstName= "John", LastName = "Dae"},
                new PersonModel { Id = 1, FirstName= "John", LastName = "Dae"}

            };
            Session["People"]=people;
            return View(people);
        }

        // GET: People/Details/5
        public ActionResult Details(int id)
        {
            return View();
        }

        // GET: People/Create
        public ActionResult Create()
        {
            return View();
        }

        // POST: People/Create
        [HttpPost]
        public ActionResult Create(FormCollection model)
        {
            try
            {
                // TODO: Add insert logic here

                String numero = "5";
                //int numeroint = (int)numero;

                //((List<PersonModel>)Session["people"]).Add(model);

                return RedirectToAction("Index");
            }
            catch
            {
                return View();
            }
        }

        // GET: People/Edit/5
        public ActionResult Edit(int id)
        {
            return View();
        }

        // POST: People/Edit/5
        [HttpPost]
        public ActionResult Edit(int id, FormCollection collection)
        {
            try
            {
                // TODO: Add update logic here

                return RedirectToAction("Index");
            }
            catch
            {
                return View();
            }
        }

        // GET: People/Delete/5
        public ActionResult Delete(int id)
        {
            return View();
        }

        // POST: People/Delete/5
        [HttpPost]
        public ActionResult Delete(int id, FormCollection collection)
        {
            try
            {
                // TODO: Add delete logic here

                return RedirectToAction("Index");
            }
            catch
            {
                return View();
            }
        }
    }
}
