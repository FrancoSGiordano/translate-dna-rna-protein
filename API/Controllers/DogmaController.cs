using Application.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace API.Controllers
{
    public class DogmaController : Controller
    {
        private readonly ITranslateDnaUseCase _useCase;

        public DogmaController(ITranslateDnaUseCase useCase)
        {
            _useCase = useCase;
        }

        [HttpGet]
        public IActionResult Index()
        {
            ViewBag.Input = string.Empty;
            ViewBag.Error = null;
            ViewBag.Rna = null;
            ViewBag.Protein = null;

            return View();
        }

        [HttpPost]
        public IActionResult Index(string rawDnaSequence)
        {
            if (string.IsNullOrWhiteSpace(rawDnaSequence))
            {
                ViewBag.Error = "Por favor, ingresa una secuencia de ADN.";
                return View();
            }

            try
            {
                var result = _useCase.Execute(rawDnaSequence);

                ViewBag.Rna = result.RnaSequence;
                ViewBag.Protein = result.ProteinSequence;
                ViewBag.Input = rawDnaSequence.ToUpper();
            }
            catch (ArgumentException ex)
            {
                ViewBag.Error = ex.Message; 
                ViewBag.Input = rawDnaSequence;
            }
            catch (Exception)
            {
                ViewBag.Error = "Ocurrió un error inesperado.";
            }

            return View();
        }
    }
}
