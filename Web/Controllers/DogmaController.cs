using Microsoft.AspNetCore.Mvc;
using Web.Models;
using Application.Interfaces;

namespace Web.Controllers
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
            return View(new DogmaViewModel());
        }

        [HttpPost]
        public IActionResult Index(string rawDnaSequence, string experimentalProtein)
        {
            var model = new DogmaViewModel
            {
                Input = rawDnaSequence?.ToUpper() ?? string.Empty,
                ExperimentalProtein = experimentalProtein?.Trim() ?? string.Empty
            };

            if (string.IsNullOrWhiteSpace(rawDnaSequence))
            {
                model.Error = "Por favor, ingresa una secuencia de ADN.";
                return View(model);
            }

            try
            {
                var result = _useCase.Execute(rawDnaSequence, experimentalProtein);
                model.PreRna = result.PreRnaSequence;
                model.MatureRna = result.MatureRnaSequence;
                model.Introns = result.Introns;
                model.Protein = result.ProteinSequence;
                model.MatchPercentage = result.MatchPercentage;
            }
            catch (ArgumentException ex)
            {
                model.Error = ex.Message;
            }
            catch (Exception)
            {
                model.Error = "Ocurrió un error inesperado al procesar la secuencia.";
            }

            return View(model);
        }
    }
}
