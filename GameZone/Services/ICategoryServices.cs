using Microsoft.AspNetCore.Mvc.Rendering;

namespace GameZone.Services
{
    public interface ICategoryServices
    {
        public IEnumerable<SelectListItem> GetCategoriesListItem();
    }
}
