using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using kutuphane1.Models;

namespace kutuphane1.Controllers;

public class OgrenciController : Controller
{
    private readonly ILogger<OgrenciController> _logger;

    public OgrenciController(ILogger<OgrenciController> logger)
    {
        _logger = logger;
    }

    public IActionResult Index()
    {      
        List<Ogrenci> ogrenciler = new List<Ogrenci>
        {
            new Ogrenci { Id = 1, Ad = "Muhhammed ali eren", Soyad = "Tandogru", Yas = 16, Sinif = "11B" },
            new Ogrenci { Id = 2, Ad = "Sıddık ", Soyad = "Yalcınozu", Yas = 16, Sinif = "11B" },
            new Ogrenci { Id = 3, Ad = "cihangir efe ", Soyad = "Besni", Yas = 17, Sinif = "12C" },
            new Ogrenci { Id = 4, Ad = "Cemil Efe ", Soyad = "Aksoy", Yas = 17, Sinif = "11B" },
            new Ogrenci { Id = 5, Ad = "Rümeysa ", Soyad = "Aksoy", Yas = 20, Sinif = "12D" },
            new Ogrenci { Id = 6, Ad = "Yusuf ", Soyad = "Besni", Yas = 20, Sinif = "11B" }
        };


        return View(OgrenciVeriTabani.Ogrenciler);
    }

    [HttpPost]
    public IActionResult Ekle(Ogrenci ogrenci)
    {
        OgrenciVeriTabani.Ogrenciler.Add(ogrenci);
        return RedirectToAction("Index");
    }

    [HttpGet]
    public IActionResult Ekle()
    {
        return View();
    }


    public IActionResult Sil(int id)
    {
        var ogrenci = OgrenciVeriTabani.Ogrenciler.FirstOrDefault(o => o.Id == id);
        if (ogrenci != null)
        {
            OgrenciVeriTabani.Ogrenciler.Remove(ogrenci);
        }
        return RedirectToAction("Index");
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
