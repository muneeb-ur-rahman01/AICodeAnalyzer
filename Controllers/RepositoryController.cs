using Microsoft.AspNetCore.Mvc;
using AICodeAnalyzer.Interfaces;
using AICodeAnalyzer.DTOs.Repository;

namespace AICodeAnalyzer.Controllers
{
    public class RepositoryController : Controller
    {
        private readonly IRepositoryService _repositoryService;

        public RepositoryController(IRepositoryService repositoryService)
        {
            _repositoryService = repositoryService;
        }

        public async Task<IActionResult> Index()
        {
            var repositories = await _repositoryService.GetAllRepositoriesAsync();
            return View(repositories ?? new List<RepositoryDto>());
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Create(CreateRepositoryDto model)
        {
            if (!ModelState.IsValid)
                return View(model);

            await _repositoryService.AddRepositoryAsync(model);

            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Delete(int id)
        {
            await _repositoryService.DeleteAsync(id);
            return RedirectToAction(nameof(Index));
        }
    }
}