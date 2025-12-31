using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace OldApps.Models
{
    public class AApp
    {
        [Key]
        public int Id { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }

        public string AppFile { get; set; }
        public string AppIcon { get; set; }

        [NotMapped]
        public IFormFile _AppFile { get; set; }
        [NotMapped]
        public IFormFile _AppIcon { get; set; }

    }
}
