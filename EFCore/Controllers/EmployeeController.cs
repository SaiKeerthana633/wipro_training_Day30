using Microsoft.AspNetCore.Mvc;
public class EmployeeController : Controller
{
    private readonly CompanyContext _context;
    public EmployeeController(CompanyContext context)
    {
        _context = context;
    }
    public IActionResult Index()
    {
        var emp = _context.Informations.ToList();
        return View(emp);
    }
    // [HttpPost]

    // public IActionResult Create(Employee customer)

    // {

    //     _context.Customers.Add(customer);

    //     _context.SaveChanges();

    //     return RedirectToAction("Index");

    // }



    // // UPDATE

    // [HttpPost]

    // public IActionResult Edit(Customer customer)

    // {

    //     _context.Customers.Update(customer);

    //     _context.SaveChanges();

    //     return RedirectToAction("Index");

    // }
    // // DELETE

    // [HttpPost]

    // public IActionResult Delete(int id)

    // {

    //     var customer = _context.Customers.Find(id);

    //     if (customer != null)

    //     {

    //         _context.Customers.Remove(customer);

    //         _context.SaveChanges();

    //     }

    //     return RedirectToAction("Index");

    // }


}