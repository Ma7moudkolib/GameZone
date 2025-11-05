using GameZone.Models;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.Rendering;
using GameZone.Attributes;
using GameZone.Settings;

namespace GameZone.ViewModels
{
    public class CreateGameFormViewModel : BaseGameFormViewModel
    {
        [AllowedExtentions(FileSettings.AllowedExtentions)]
        [MaxFileSize(FileSettings.MaxFileSizeInBytes)]
        public IFormFile Cover { get; set; } = default!;
    }
}
