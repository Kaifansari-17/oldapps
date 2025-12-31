namespace OldApps.Models
{
    public class AApp
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }

        public string AppFile { get; set; }
        public string AppIcon { get; set; }


        public IFormFile _AppFile { get; set; }

        public IFormFile _AppIcon { get; set; }

    }
}
