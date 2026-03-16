using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace TweetAudit.Background
{
    public class TweetEvaluator
    {
        private readonly List<string> _blockedWords = new()
        {
            "Tech",
            "Davido"
        };

        public Task<List<Tweet>> EvaluateAsync(List<Tweet> tweets)
        {
            var flagged = tweets
                .Where(t => _blockedWords
                .Any(word => t.Text.Contains(word, System.StringComparison.OrdinalIgnoreCase)))
                .ToList();

            return Task.FromResult(flagged);
        }
    }
}