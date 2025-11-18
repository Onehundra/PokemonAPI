namespace PokemonAPI
{
    public class Trainer
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string HomeTown { get; set; }
        public int BadgeCount { get; set; }
        public List<int> PokemonList { get; set; } = new List<int>();
    }
}
