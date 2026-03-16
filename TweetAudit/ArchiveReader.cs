using System.Text.Json;

namespace TweetAudit.Background
{
    public class ArchiveReader
    {
        public async Task<List<Tweet>> ReadArchiveAsync(string filePath)
        {
            if (string.IsNullOrWhiteSpace(filePath))
                throw new ArgumentException("filePath must not be null or whitespace.", nameof(filePath));

            var fullPath = Path.GetFullPath(filePath);

            if (!File.Exists(fullPath))
                throw new FileNotFoundException($"Archive file not found: {fullPath}", fullPath);
            var rawContent = await File.ReadAllTextAsync(filePath);

            // Remove the JS prefix if it exists
            var jsonStartIndex = rawContent.IndexOf('[');
            var jsonContent = rawContent.Substring(jsonStartIndex);

            var tweetsWrapper = JsonSerializer.Deserialize<List<TweetWrapper>>(jsonContent);

            var tweets = tweetsWrapper?
                .Select(t => new Tweet
                {
                    Id = t.tweet.id,
                    Text = t.tweet.full_text,
                    Url = $"https://x.com/i/web/status/{t.tweet.id}"
                })
                .ToList() ?? new List<Tweet>();

            return tweets;
        }

        private class TweetWrapper
        {
            public InnerTweet tweet { get; set; } = new();
        }

        private class InnerTweet
        {
            public string id { get; set; } = string.Empty;
            public string full_text { get; set; } = string.Empty;
        }
    }
}