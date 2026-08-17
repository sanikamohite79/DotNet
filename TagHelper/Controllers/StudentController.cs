
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

public class StudentController : Controller
{
    public IActionResult Create()
    {
        var model = new Student();

        model.Countries = new List<SelectListItem>
        {
            new SelectListItem
            {
                Text = "India",
                Value = "India"
            },

            new SelectListItem
            {
                Text = "USA",
                Value = "USA"
            },

            new SelectListItem
            {
                Text = "UK",
                Value = "UK"
            }
        };

        return View(model);
    }

    [HttpPost]
    public IActionResult Save(Student student)
    {
        if (ModelState.IsValid)
        {
            // Save student

            return RedirectToAction("Index");
        }

        return View("Create", student);
    }

    public IActionResult Details(int id)
    {
        // Get student by id

        return View();
    }

    public IActionResult Index()
    {
        return View();
    }
}