using GameZone.Models;
using Microsoft.EntityFrameworkCore;

namespace GameZone.Data.Games
{
    public class GamesRepository
    {
        private readonly AppDbContext _context;
        public GamesRepository(AppDbContext context)
        {
            _context = context;
        }
        public List<Game> GetAll()
        {
            return _context.Game
                .Include(g=>g.Category)
                .Include(g=>g.Devices)
                .ThenInclude(d=>d.Devices)
                .AsNoTracking().ToList();
        }
        public Game GetById(int id)
        {
            return _context.Game
               .Include(g => g.Category)
               .Include(g => g.Devices)
               .ThenInclude(d => d.Devices)
               .AsNoTracking().FirstOrDefault(g=>g.Id == id)!;
        }
        public int Delete(Game game) 
        {
           
            _context.Game.Remove(game);
            return _context.SaveChanges();
        }
        public void Add(Game game) { 
          _context.Game.Add(game);
          _context.SaveChanges();
        }
        public int Update(Game game)
        {
            _context.Game.Update(game);
            return _context.SaveChanges();
        }
    }
}
