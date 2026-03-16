using System.Text;

namespace TweetAudit.Background
{
    public class CsvWriter
    {
        public async Task WriteAsync(List<Tweet> tweets, string outputPath)
        {
            var sb = new StringBuilder();

            // CSV Header
            sb.AppendLine("Id,Text,Url");

            foreach (var tweet in tweets)
            {
                var safeText = tweet.Text.Replace("\"", "\"\"");
                sb.AppendLine($"{tweet.Id},\"{safeText}\",{tweet.Url}");
            }

            await File.WriteAllTextAsync(outputPath, sb.ToString());
        }
    }
}