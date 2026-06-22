using AICodeAnalyzer.DTOs.Repository;
using AICodeAnalyzer.Interfaces;
using Microsoft.AspNetCore.Mvc;

public class ScanController : Controller
{
    private readonly IScanService _scanService;
    private readonly IRepositoryService _repoService;

    public ScanController(IScanService scanService, IRepositoryService repoService)
    {
        _scanService = scanService;
        _repoService = repoService;
    }

    public async Task<IActionResult> Index()
    {
        var repos = await _repoService.GetAllRepositoriesAsync();
        return View(repos ?? new List<RepositoryDto>());
    }

    [HttpPost]
    public async Task<IActionResult> StartScan(int repositoryId)
    {
        var scanId = await _scanService.StartScanAsync(repositoryId);
        var result = await _scanService.GetScanResultAsync(scanId);

        return Json(result);
    }
}