using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using kutuphane1.Models;

namespace kutuphane1.Controllers;

public class KitapController : Controller
{
    private readonly ILogger<KitapController> _logger;

    public KitapController(ILogger<KitapController> logger)
    {
        _logger = logger;
    }

    public IActionResult Index()
{
    if (!VeriTabani.Kitaplar.Any())
    {
        List<Kitap> kitaplar = new List<Kitap>
        {
            new Kitap { Id = 1, Ad = "Sefiller", Yazar = "Victor Hugo", Kategori = "Klasik", SayfaSayisi = 1232 },
            new Kitap { Id = 2, Ad = "Suç ve Ceza", Yazar = "Fyodor Dostoyevski", Kategori = "Klasik", SayfaSayisi = 671 },
            new Kitap { Id = 3, Ad = "Yüzüklerin Efendisi", Yazar = "J.R.R. Tolkien", Kategori = "Fantastik", SayfaSayisi = 1178 },
            new Kitap { Id = 4, Ad = "Harry Potter ve Felsefe Taşı", Yazar = "J.K. Rowling", Kategori = "Fantastik", SayfaSayisi = 223 },
            new Kitap { Id = 5, Ad = "1984", Yazar = "George Orwell", Kategori = "Distopya", SayfaSayisi = 328 },
            new Kitap { Id = 6, Ad = "Komünist Manifesto", Yazar = "Karl Marx ve Friedrich Engels", Kategori = "Politika", SayfaSayisi = 112 },
        };

        VeriTabani.Kitaplar.AddRange(kitaplar);
    }

    return View(VeriTabani.Kitaplar);
}

    [HttpGet]
    public IActionResult Ekle()
    {
        return View();
    }
    [HttpPost]
    public IActionResult Ekle(Kitap kitap)
    {
        VeriTabani.Kitaplar.Add(kitap);
        return RedirectToAction("Index");
    }

    public IActionResult Sil(int id)
    {
        var kitap = VeriTabani.Kitaplar.FirstOrDefault(k => k.Id == id);
        if (kitap != null)
        {
            VeriTabani.Kitaplar.Remove(kitap);
        }
        return RedirectToAction("Index");
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
