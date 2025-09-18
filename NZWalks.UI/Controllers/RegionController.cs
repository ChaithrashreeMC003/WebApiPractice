using Microsoft.AspNetCore.Mvc;
using NZWalks.UI.Models.Dtos;
using NZWalks.UI.Models.VeiwModels;
using System.Net.Http.Json;

namespace NZWalks.UI.Controllers
{
    public class RegionController : Controller
    {
        private readonly IHttpClientFactory _httpClientFactory;
        private const string ApiBaseUrl = "https://localhost:7091/api/region";

        public RegionController(IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
        }

        // GET: List Regions
        public async Task<IActionResult> Index()
        {
            List<RegionDto> regions = new List<RegionDto>();
            try
            {
                var client = _httpClientFactory.CreateClient("LocalApiClient");
                regions = await client.GetFromJsonAsync<List<RegionDto>>(ApiBaseUrl);
            }
            catch (HttpRequestException)
            {
                ModelState.AddModelError("", "Could not reach API. Make sure it is running.");
            }

            return View(regions);
        }

        // GET: Add Region
        [HttpGet]
        public IActionResult Add() => View();

        // POST: Add Region
        [HttpPost]
        public async Task<IActionResult> Add(RegionDomainDto model)
        {
            if (!ModelState.IsValid) return View(model);

            var client = _httpClientFactory.CreateClient("LocalApiClient");
            var response = await client.PostAsJsonAsync(ApiBaseUrl, model);

            if (response.IsSuccessStatusCode)
                return RedirectToAction(nameof(Index));

            ModelState.AddModelError("", "Failed to add region.");
            return View(model);
        }

        // GET: Edit Region
        [HttpGet]
        public async Task<IActionResult> Edit(Guid id)
        {
            var client = _httpClientFactory.CreateClient("LocalApiClient");
            var region = await client.GetFromJsonAsync<RegionDomainDto>($"{ApiBaseUrl}/{id}");
            if (region == null) return NotFound();

            var viewModel = new RegionEditViewModel
            {
                UpdateModel = region,
                DeleteModel = new RegionDto { Id = region.id, Name = region.Name }
            };

            return View(viewModel);
        }

        // POST: Update Region
        [HttpPost]
        public async Task<IActionResult> Edit(RegionEditViewModel viewModel)
        {
            if (!ModelState.IsValid) return View(viewModel);

            var client = _httpClientFactory.CreateClient("LocalApiClient");

            var updateDto = new
            {
                Name = viewModel.UpdateModel.Name,
                Code = viewModel.UpdateModel.Code,
                RegionImageUrl = viewModel.UpdateModel.RegionImageUrl
            };

            var response = await client.PutAsJsonAsync($"{ApiBaseUrl}/{viewModel.UpdateModel.id}", updateDto);

            if (response.IsSuccessStatusCode)
                return RedirectToAction(nameof(Index));

            ModelState.AddModelError("", "Failed to update region.");
            return View(viewModel);
        }

        // POST: Delete Region
        [HttpPost]
        public async Task<IActionResult> Delete(RegionEditViewModel viewModel)
        {
            var client = _httpClientFactory.CreateClient("LocalApiClient");
            var response = await client.DeleteAsync($"{ApiBaseUrl}/{viewModel.DeleteModel.Id}");

            if (response.IsSuccessStatusCode)
                return RedirectToAction(nameof(Index));

            ModelState.AddModelError("", "Failed to delete region.");
            return RedirectToAction(nameof(Index));
        }
    }
}
