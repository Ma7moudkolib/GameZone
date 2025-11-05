using GameZone.Data;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace GameZone.Services
{
    public class CategoryServices(AppDbContext _context) : ICategoryServices
    {
        public IEnumerable<SelectListItem> GetCategoriesListItem()
        {
            return _context.Category
                .Select(c => new SelectListItem { Value = c.Id.ToString(), Text = c.Name })
                .OrderBy(t => t.Text)
                .AsNoTracking()
                .ToList();
        }
    }
}
