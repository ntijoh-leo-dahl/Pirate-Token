namespace PirateToken.Models;

public class Inventory
{
    public int Id { get; set; } // Primary key

    // Weekly rewards
    public int SolidGoldKasaneTeto { get; set; }
    public int GoldLamborghiniUrusSE { get; set; }
    public int RogueWaveAndTidewalker { get; set; }
    public int SeaShanty { get; set; }
    public int OscarsWraps { get; set; }

    // Pirate Shop
    public int PirateShopAccess { get; set; }

    // Gizmos
    public int ExtractionAccelerator { get; set; }
    public int PortableExtractor { get; set; }
    public int GoldenFirework { get; set; }
    public int SpriteLocator { get; set; }
    public int LuckyLocator { get; set; }
}