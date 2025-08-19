using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebApplication1.Data;
using WebApplication1.Models;

namespace WebApplication1.Controllers
{
    public class UserController : Controller
    {
        private readonly AppDBContext _dbContext;


        // Inject the AppDBContext through constructor
        public UserController(AppDBContext dbContext)
        {
            _dbContext = dbContext;
        }

        // GET: UserController
        public IActionResult Index()
        {
            var users = _dbContext.Users.ToList();
            return View(users);
        }

        // GET: UserController/Details/5
        public ActionResult Details(int id)
        {
            var user=_dbContext.Users.SingleOrDefault(u => u.Id == id);

            //SingleOrDefault searches the collection for exactly one element
            //that matches the condition (u.Id == id in this case)

            if (user == null)
            {
                return NotFound();
            }
            return View(user);

            
        }

        // GET: UserController/Create
        public ActionResult Create()
        {
            return View();
        }

        // POST: UserController/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(IFormCollection collection)
        {
            try
            {
                var user = new User
                {
                    Name = collection["Name"],
                    Email = collection["Email"]
                };

                // Add to the database
                _dbContext.Users.Add(user);
				var saved = _dbContext.SaveChanges(); 
				Console.WriteLine($"Rows affected: {saved}");

				// Redirect to Index page
				return RedirectToAction(nameof(Index));
            }
			catch (Exception ex)
			{
				Console.WriteLine(ex.Message);
				return View();
			}
		}

        // GET: UserController/Edit/5
        public ActionResult Edit(int id)
        {
            return View();
        }

        // POST: UserController/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(int id, IFormCollection collection)
        {
            try
            {
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return View();
            }
        }

        // GET: UserController/Delete/5
        public ActionResult Delete(int id)
        {
            var deletUser = _dbContext.Users.SingleOrDefault(u => u.Id == id);
			if (deletUser == null) return NotFound();
			return View();
        }

        // POST: UserController/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Delete(int id, IFormCollection collection)
        {
            try
            {
				var user = _dbContext.Users.SingleOrDefault(u => u.Id == id);
                if (user != null)
                {
                    _dbContext.Users.Remove(user);
					var deleted=_dbContext.SaveChanges();

                    Console.WriteLine("No of rows affected " + deleted);
				}

				return RedirectToAction(nameof(Index));
            }
            catch
            {
                return View();
            }
        }
    }
}
