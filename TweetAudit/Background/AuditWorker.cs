using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using System.Threading;
using System.Threading.Tasks;

namespace TweetAudit.Background
{
    public class AuditWorker : BackgroundService
    {
        private readonly ILogger<AuditWorker> _logger;
        private readonly ArchiveReader _reader;
        private readonly TweetEvaluator _evaluator;
        private readonly CsvWriter _writer;

        public AuditWorker(ILogger<AuditWorker> logger)
        {
            _logger = logger;
            _reader = new ArchiveReader();
            _evaluator = new TweetEvaluator();
            _writer = new CsvWriter();
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            try
            {
                _logger.LogInformation("AuditWorker started.");

                var archivePath = @"C:\Users\JIMMY\Downloads\Twitter\data\tweets.js";
                var outputPath = @"C:\Users\JIMMY\Desktop\flagged_tweets.csv";

                var tweets = await _reader.ReadArchiveAsync(archivePath);
                _logger.LogInformation("Read {Count} tweets from archive.", tweets.Count);

                var flaggedTweets = await _evaluator.EvaluateAsync(tweets);
                _logger.LogInformation("Flagged {Count} tweets for review.", flaggedTweets.Count);

                await _writer.WriteAsync(flaggedTweets, outputPath);
                _logger.LogInformation("CSV written to {Path}", outputPath);

                _logger.LogInformation("AuditWorker finished successfully.");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Audit process failed.");
            }
        }
    }
}