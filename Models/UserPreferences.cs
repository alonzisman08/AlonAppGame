namespace AlonAppGame.Models
{
    public class UserPreferences
    {
        public List<string> Regions { get; set; } = new();
        public List<string> Seasons { get; set; } = new();
        public List<string> TrailLengthRanges { get; set; } = new();
        public List<string> DurationRanges { get; set; } = new();
        public bool HasWater { get; set; }
        public List<string> DifficultyLevels { get; set; } = new();
    }
}
