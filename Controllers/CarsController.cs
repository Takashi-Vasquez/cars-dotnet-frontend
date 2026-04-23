using cars_dotnet_frontend.Models.Cars;
using cars_dotnet_frontend.Services;
using Microsoft.AspNetCore.Mvc;

public class CarsController : Controller
{
    private readonly CarApiService _service;

    public CarsController(CarApiService service)
    {
        _service = service;
    }

    #region Vista Usuario

    public async Task<IActionResult> Index(string marca, string modelo, int? anio, string tipo)
    {
        var cars = await _service.GetAllAsync(marca, modelo, anio, tipo);
        return View(cars);
    }

    [HttpGet]
    public async Task<IActionResult> Form(int? id)
    {
        if (id.HasValue)
        {
            var car = await _service.GetByIdAsync(id.Value);
            return View(car);
        }

        return View(new CarViewModel());
    }

    [HttpPost]
    public async Task<IActionResult> Form(CarViewModel model)
    {
        if (!ModelState.IsValid)
            return View(model);

        if (model.Id == 0)
            await _service.CreateAsync(model);
        else
            await _service.UpdateAsync(model.Id, model);

        return RedirectToAction("Index");
    }

    #endregion 

    public async Task<IActionResult> Delete(int id)
    {
        await _service.DeleteAsync(id);
        return RedirectToAction("Index");
    }
}