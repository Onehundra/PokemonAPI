
namespace PokemonAPI
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.
            builder.Services.AddAuthorization();

            // Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen();

            var app = builder.Build();

            var pokemons = new List<Pokemon>
            {
                new() { Id = 1, Name = "Bulbasaur", Type = "Grass", Level = 1, HP = 35, Attack = 20, Defense = 40, IsLegendary = false},
                new() { Id = 2, Name = "Charmander", Type = "Fire", Level = 1, HP = 30, Attack = 45, Defense = 25, IsLegendary = false },
                new() { Id = 3, Name = "Squirtle", Type = "Water", Level = 1, HP = 32, Attack = 25, Defense = 45, IsLegendary = false },
                new() { Id = 4, Name = "Pikachu", Type = "Electric", Level = 1, HP = 28, Attack = 55, Defense = 20, IsLegendary = false },
                new() { Id = 150, Name = "Mewtwo", Type = "Psychic", Level = 70, HP = 100, Attack = 110, Defense = 90, IsLegendary = true },
                
            };

            var trainers = new List<Trainer>
            {
                new() {Id = 1, Name = "Ash", BadgeCount = 0, HomeTown = "Pallet", PokemonList = new List<int> {1,2,3,} },
                new() {Id = 2, Name = "Bob", BadgeCount = 0, HomeTown = "Nasaret", PokemonList = new List<int> {1,2,} },
                new() {Id = 1, Name = "Rob", BadgeCount = 0, HomeTown = "Moscow", PokemonList = new List<int> {2,3,} }
            };



            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI();
            }

            app.UseHttpsRedirection();

            app.UseAuthorization();

            app.MapGet("/", () =>
            {
                return "Hello";
            });

            app.MapGet("/pokemons", () =>
            {
                return pokemons;
            });

            app.MapGet("/pokemon/{id}", (int id) =>
            {
                var pokemon = pokemons.FirstOrDefault(p=> p.Id == id);
                return pokemon;
            });

            app.MapGet("/pokemon/legendary", () =>
            {
                return pokemons.Where(p => p.IsLegendary);
            });

            app.MapPost("/pokemons", (Pokemon newPokemon) =>
            {
                pokemons.Add(newPokemon);
               return pokemons;
            });

            app.MapGet("/trainers", () =>
            {
                return trainers;
            });
            
            app.Run();
        }
    }
}
