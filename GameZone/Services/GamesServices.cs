using GameZone.Data;
using GameZone.Data.Games;
using GameZone.Models;
using GameZone.Settings;
using GameZone.ViewModels;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Conventions;

namespace GameZone.Services
{
    public class GamesServices : IGamesServices
    {
        private readonly IWebHostEnvironment _webHostEnvironment;
        private readonly GamesRepository _gamesRepository;
        private readonly AppDbContext _context;
        private readonly string _imagesPath;
        public GamesServices
            (AppDbContext context, 
            IWebHostEnvironment webHostEnvironment
            ,GamesRepository gamesRepository
            )
        {
            _context = context;
            _webHostEnvironment = webHostEnvironment;
            _gamesRepository = gamesRepository;
            _imagesPath = $"{_webHostEnvironment.WebRootPath}{FileSettings.ImagesPath}";
        }
        public IEnumerable<Game> GetAll()
        {
            return  _gamesRepository.GetAll();
        }
        public Game GetById(int id )
        {
            return _gamesRepository.GetById(id);
        }
        public async Task Create(CreateGameFormViewModel gameModel)
        {
            var coverName = await SaveCover(gameModel.Cover);
            

            Game game = new()
            {
                Cover = coverName,
                Name = gameModel.Name,
                CategoryId = gameModel.CategoryId,
                Description = gameModel.Description,
                Devices = gameModel.SelectedDevices.Select(d => new GameDevice { DeviceId = d }).ToList(),
            };
            _gamesRepository.Add(game);

        }
        public async Task<Game?> Update(EditGameFormViewModel editGame )
        {
            // var game = _gamesRepository.GetById(editGame.Id);
            var game = _context.Game.Include(g => g.Devices).SingleOrDefault(g => g.Id == editGame.Id)!;
            
            var currentCover = game.Cover;
            if (game is null)
                return null;
            var hasNewCover = editGame.Cover != null;

            game.Name = editGame.Name;
            game.Description = editGame.Description;
            game.CategoryId = editGame.CategoryId;
            game.Devices = editGame.SelectedDevices.Select(d=> new GameDevice { DeviceId = d , GamesId = editGame.Id}).ToList();
            if (hasNewCover)
            {
                game.Cover = await SaveCover(editGame.Cover!);

            }
           var effectedRowUpdated =  _gamesRepository.Update(game);
            if(effectedRowUpdated > 0 )
            {
                if(hasNewCover)
                {
                    var cover = Path.Combine(_imagesPath, currentCover);
                    File.Delete(cover);
                }
            }
            else
            {
                var cover = Path.Combine(_imagesPath, game.Cover);
                File.Delete(cover);
            }
            return game;
        }
        public bool Delete(int id )
        {
            var game = _gamesRepository.GetById(id);
            if(game == null) return false;
            var effectedRows = _gamesRepository.Delete(game);
            if (effectedRows > 0 )
            {
                var cover = Path.Combine(_imagesPath, game.Cover);
                File.Delete(cover);
            }
            return true;
        }
        private async Task<string> SaveCover(IFormFile cover)
        {

            var coverName = $"{Guid.NewGuid()}{Path.GetExtension(cover?.FileName)}";
            var path = Path.Combine(_imagesPath, coverName);
            using var stream = File.Create(path);
            await cover!.CopyToAsync(stream);
            return coverName;
        }
    }
}
