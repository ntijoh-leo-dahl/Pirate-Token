using Microsoft.AspNetCore.Mvc;
using PirateToken.lib;
using PirateToken.Models;

namespace PirateToken.Controllers;

[ApiController]
[Route("[controller]")]
public class PirateTokenController : ControllerBase
{
    [HttpPost(Name = "RollOdds")]
    public List<string> Get([FromBody] Amount amount)
    {
        List<string> rewards = new();

        for (int i = 0; i < amount.Value; i++)
        {
            rewards.Add(Roller.GetTreasureReward(Random.Shared));
        }

        return rewards;
    }

    [HttpPost("auto")]
    public IActionResult RollAuto([FromBody] Amount amount)
    {
        var result = Roller.RollUntilPirateToken(Random.Shared);

        int count = result.count;
        List<string> rewards = result.items;

        return Ok(new
        {
            count = count,
            rewards = rewards
        });
}
}