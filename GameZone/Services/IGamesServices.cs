using GameZone.Models;
using GameZone.ViewModels;

namespace GameZone.Services
{
    public interface IGamesServices
    {
        IEnumerable<Game> GetAll();
        Task Create(CreateGameFormViewModel gameModel);
        Game GetById(int id);
        Task<Game?> Update(EditGameFormViewModel editGame);
        bool Delete(int id);
    }
}
