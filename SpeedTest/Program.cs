// See https://aka.ms/new-console-template for more information

using System.Globalization;
using SpeedTest;
using SpreadSheet;

var base64EncodedCredential = Environment.GetEnvironmentVariable("GOOGLE_SHEET_CREDENTIAL") ?? "";
var spreadsheetId = Environment.GetEnvironmentVariable("SPREADSHEET_ID_FOR_SPEED_TEST") ?? "";

if (new[] { base64EncodedCredential, spreadsheetId }.Any(s => string.IsNullOrEmpty(s)))
{
    Console.WriteLine("Environment Variables is not set.");
    Environment.Exit(1);
}

var output = new Executor().Exec();
if (output == null)
{
    Console.WriteLine("SpeedTest Result is null.");
    Environment.Exit(1);
}

var utcNow = DateTime.UtcNow;
var timeZoneInfo = TimeZoneInfo.FindSystemTimeZoneById("Tokyo Standard Time");
var jstNow = TimeZoneInfo.ConvertTimeFromUtc(utcNow, timeZoneInfo);

var insertRow = new List<object>()
{
    jstNow.ToString("yyyy/MM/dd HH:mm:ss", CultureInfo.InvariantCulture),
    output.Ping.Jitter.ToString("F", CultureInfo.InvariantCulture),
    output.Ping.Latency.ToString("F", CultureInfo.InvariantCulture),
    output.PacketLoss.ToString("F", CultureInfo.InvariantCulture),
    ((double)output.Download.Bandwidth * 8 / 1000 / 1000).ToString("F", CultureInfo.InvariantCulture),
    ((double)output.Upload.Bandwidth * 8 / 1000 / 1000).ToString("F", CultureInfo.InvariantCulture),
    output.Server.Name,
};

var sheetClient = new Client(base64EncodedCredential);
sheetClient.Append(spreadsheetId, "Sheet1!A1:F", insertRow);
