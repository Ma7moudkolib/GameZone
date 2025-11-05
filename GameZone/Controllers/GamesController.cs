using GameZone.Data;
using GameZone.Services;
using GameZone.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace GameZone.Controllers
{
    public class GamesController : Controller
    {
        private readonly ICategoryServices _categoryServices;
        private readonly IDeviceService _deviceService;
        private readonly IGamesServices _gamesServices;
        public GamesController
            (ICategoryServices categoryServices 
            , IDeviceService deviceService
            ,IGamesServices gamesServices)
        {
            _categoryServices = categoryServices;
            _deviceService = deviceService;
            _gamesServices = gamesServices; 
        }
        public IActionResult Index()
        {
            var games = _gamesServices.GetAll();
            return View(games);
        }
        
        public IActionResult Details(int id )
        {
            var game = _gamesServices.GetById(id);
            if(game == null)
               return NotFound();
            return View(game);
        }
        [HttpGet]
        public IActionResult Create()
        {
            CreateGameFormViewModel viewModel = new CreateGameFormViewModel()
            {
                Categories = _categoryServices.GetCategoriesListItem(),
                Devices = _deviceService.GetDevicesListItem(),
            };
            return View(viewModel);
        }
        [HttpPost]
        public async Task<IActionResult> Create(CreateGameFormViewModel viewModel)
        {
            if(!ModelState.IsValid)
            {
                viewModel.Categories = _categoryServices.GetCategoriesListItem();
                viewModel.Devices = _deviceService.GetDevicesListItem();
                return View(viewModel);
            }
            await _gamesServices.Create(viewModel);
            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public IActionResult Edit(int id) 
        {
            var game = _gamesServices.GetById(id);
            if( game == null)
                return NotFound();
            var EditForm = new EditGameFormViewModel()
            {
                Id = id,
                Name = game.Name,
                Description = game.Description,
                Categories = _categoryServices.GetCategoriesListItem(),
                Devices = _deviceService.GetDevicesListItem(),
                CategoryId = game.CategoryId,
                SelectedDevices = game.Devices.Select(d=>d.DeviceId).ToList(),
                CurrentCover = game.Cover,
            };
            return View(EditForm);
        }
        [HttpPut]
        public async Task<IActionResult> Edit(EditGameFormViewModel viewModel)
        {
            if (!ModelState.IsValid)
            {
                viewModel.Categories = _categoryServices.GetCategoriesListItem();
                viewModel.Devices = _deviceService.GetDevicesListItem();
                return View(viewModel);
            }
            var game =  await _gamesServices.Update(viewModel);
            if (game is null)
                return BadRequest();
            return RedirectToAction(nameof(Index));
        }
        [HttpDelete]
        public IActionResult Delete(int id)
        {
            var isDeleted = _gamesServices.Delete(id);
            return isDeleted ? Ok() : BadRequest();
        }


    }
}
