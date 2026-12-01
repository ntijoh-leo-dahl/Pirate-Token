namespace PirateToken.lib;

public class Roller
{
    public static string GetTreasureReward(Random random)
    {
        double roll = random.NextDouble();

        if (roll < 1.0 / 1562500)
            return "Solid Gold Kasane Teto";

        roll -= 1.0 / 1562500;

        if (roll < 1.0 / 137500)
            return "Pirate Shop Access (2026 + 2027)";

        roll -= 1.0 / 137500;

        if (roll < 1.0 / 7813)
            return "Gold Lamborghini Urus SE";

        roll -= 1.0 / 7813;

        if (roll < 1.0 / 568)
            return "Rogue Wave and Tidewalker";

        roll -= 1.0 / 568;

        if (roll < 1.0 / 391)
            return "Sea Shanty";

        roll -= 1.0 / 391;

        if (roll < 1.0 / 272)
            return "Oscar's Wraps";

        roll -= 1.0 / 272;

        if (roll < 1.0 / 127)
        {
            string[] gizmos =
            {
                "Extraction Accelerator",
                "Portable Extractor",
                "Golden Firework",
                "Sprite Locator",
                "Lucky Locator"
            };

            return gizmos[random.Next(gizmos.Length)];
        }

        return "Nothing";
    }

    public static (int count, List<string> items) RollUntilPirateToken(Random random)
{
    int count = 0;
    List<string> items = new();

    while (true)
    {
        string reward = GetTreasureReward(random);

        count++;
        items.Add(reward);

        if (reward == "Pirate Token")
            break;
    }

    return (count, items);
}
}



