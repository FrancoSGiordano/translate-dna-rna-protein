namespace Web.Models
{
    public class DogmaViewModel
    {
        public string Input { get; set; } = string.Empty;
        public string ExperimentalProtein { get; set; } = string.Empty;
        public string PreRna { get; set; } = string.Empty;              
        public string MatureRna { get; set; } = string.Empty;
        public List<string> Introns { get; set; } = new();
        public string Protein { get; set; } = string.Empty;
        public string Error { get; set; } = string.Empty;
        public double? MatchPercentage { get; set; } 
    }
}
