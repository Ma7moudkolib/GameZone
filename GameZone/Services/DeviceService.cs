using GameZone.Data;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace GameZone.Services
{
    public class DeviceService(AppDbContext _context) : IDeviceService
    {

        public IEnumerable<SelectListItem> GetDevicesListItem()
        {
            return _context.Devices
                .Select(c => new SelectListItem { Value = c.Id.ToString(), Text = c.Name })
                .OrderBy(t => t.Text)
                .AsNoTracking()
                .ToList();
        }
    }
}
