using TrustChain.API.Models;

namespace TrustChain.API.Helpers;

public static class TrustScoreHelper
{
    public static decimal Calculate(IEnumerable<WorkerCredential> credentials)
    {
        var verified = credentials.Where(c => c.IsVerified).ToList();
        if (!verified.Any()) return 0;

        var avgRating = verified.Average(c => (double)c.Rating);
        var deliveryBonus = Math.Min(verified.Sum(c => c.DeliveryCount) / 1000.0, 20);
        var platformBonus = Math.Min(verified.Select(c => c.PlatformId).Distinct().Count() * 5, 20);

        var score = (avgRating / 5.0 * 60) + deliveryBonus + platformBonus;
        return Math.Min((decimal)Math.Round(score, 2), 100);
    }

    public static string GetGrade(decimal score) => score switch
    {
        >= 90 => "Platinum",
        >= 75 => "Gold",
        >= 60 => "Silver",
        >= 40 => "Bronze",
        _ => "Starter"
    };
}