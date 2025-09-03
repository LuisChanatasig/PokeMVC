namespace PokeMVC.Models
{
    public class PokemonDetails
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public Sprites Sprites { get; set; }
        public List<PokemonTypeSlot> Types { get; set; }
        public int Weight { get; set; }
        public int Height { get; set; }
        public List<PokemonAbilitySlot> Abilities { get; set; }
        public List<PokemonStat> Stats { get; set; }
    }

    public class Sprites
    {
        public string Front_Default { get; set; }
        public string Back_Default { get; set; }
        public string Front_Shiny { get; set; }
        public string Back_Shiny { get; set; }
    }

    public class PokemonTypeSlot
    {
        public int Slot { get; set; }
        public PokemonType Type { get; set; }
    }

    public class PokemonType
    {
        public string Name { get; set; }
        public string Url { get; set; }
    }

    public class PokemonAbilitySlot
    {
        public PokemonAbility Ability { get; set; }
    }

    public class PokemonAbility
    {
        public string Name { get; set; }
    }

    public class PokemonStat
    {
        public int Base_Stat { get; set; }
        public Stat Stat { get; set; }
    }

    public class Stat
    {
        public string Name { get; set; }
    }
}
