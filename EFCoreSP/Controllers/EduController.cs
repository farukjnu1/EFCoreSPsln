using EFCoreSP.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Razor.Language.Intermediate;
using Microsoft.EntityFrameworkCore;

namespace EFCoreSP.Controllers
{
    public class EduController : Controller
    {
        // GET: EduController
        public ActionResult Index()
        {
            var context = new SchoolContext();
            var students = context.Students
                                  .FromSql($"GetStudents")
                                  .ToList();
            return View(students);
        }

        // GET: EduController/Details/5
        public ActionResult Details(int id)
        {
            var context = new SchoolContext();
            var students = context.Students
                                  .FromSql($"GetStudent {id}").ToList();
            return View(students.FirstOrDefault());
        }

        // GET: EduController/Create
        public ActionResult Create()
        {
            return View(new Student());
        }

        // POST: EduController/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(IFormCollection collection)
        {
            try
            {
                var context = new SchoolContext();
                //var student = new Student();
                //student.FirstName = collection["FirstName"].ToString();
                //student.LastName = collection["LastName"].ToString();
                //student.CourseId = Convert.ToInt32(collection["CourseId"].ToString());
                var rowsAffect = context.Database.ExecuteSql($"AddStudent {collection["FirstName"].ToString()}, {collection["LastName"].ToString()}, {Convert.ToInt32(collection["CourseId"].ToString())}");
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return View();
            }
        }

        // GET: EduController/Edit/5
        public ActionResult Edit(int id)
        {
            var context = new SchoolContext();
            var students = context.Students
                                  .FromSql($"GetStudent {id}").ToList();
            return View(students.FirstOrDefault());
        }

        // POST: EduController/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(int id, IFormCollection collection)
        {
            try
            {
                var context = new SchoolContext();
                var rowsAffect = context.Database.ExecuteSql($"UpdateStudent {collection["FirstName"].ToString()}, {collection["LastName"].ToString()}, {Convert.ToInt32(collection["CourseId"].ToString())}, {Convert.ToInt32(collection["StudentId"].ToString())}");
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return View();
            }
        }

        // GET: EduController/Delete/5
        public ActionResult Delete(int id)
        {
            var context = new SchoolContext();
            var students = context.Students
                                  .FromSql($"GetStudent {id}")
                                  .ToList();
            return View(students.FirstOrDefault());
        }

        // POST: EduController/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Delete(int id, IFormCollection collection)
        {
            try
            {
                var context = new SchoolContext();
                var rowsAffect = context.Database.ExecuteSql($"DeleteStudent {id}");
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return View();
            }
        }
    }
}
