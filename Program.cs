var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

app.UseStaticFiles();
app.MapGet("/api/results", () =>
{
    int totalPgVotes = VoteCounter.lukaVotes + VoteCounter.shaiVotes + VoteCounter.curryVotes;
    int totalSgVotes = VoteCounter.edwardsVotes + VoteCounter.bookerVotes + VoteCounter.mitchellVotes;
    int totalSfVotes = VoteCounter.tatumVotes + VoteCounter.lebronVotes + VoteCounter.durantVotes;
    int totalPfVotes = VoteCounter.giannisVotes + VoteCounter.davisVotes + VoteCounter.zionVotes;
    int totalCVotes = VoteCounter.jokicVotes + VoteCounter.embiidVotes + VoteCounter.wembyVotes;

    var results = new[]
    {
        new {
            position = "Point Guard",
            players = new[] {
                new { name = "Stephen Curry", votes = VoteCounter.curryVotes, percentage = totalPgVotes > 0 ? (int)Math.Round((double)VoteCounter.curryVotes / totalPgVotes * 100) : 0 },
                new { name = "Luka Doncic", votes = VoteCounter.lukaVotes, percentage = totalPgVotes > 0 ? (int)Math.Round((double)VoteCounter.lukaVotes / totalPgVotes * 100) : 0 },
                new { name = "Shai Gilgeous-Alexander", votes = VoteCounter.shaiVotes, percentage = totalPgVotes > 0 ? (int)Math.Round((double)VoteCounter.shaiVotes / totalPgVotes * 100) : 0 }
            }
        },
        new {
            position = "Shooting Guard",
            players = new[] {
                new { name = "Anthony Edwards", votes = VoteCounter.edwardsVotes, percentage = totalSgVotes > 0 ? (int)Math.Round((double)VoteCounter.edwardsVotes / totalSgVotes * 100) : 0 },
                new { name = "Devin Booker", votes = VoteCounter.bookerVotes, percentage = totalSgVotes > 0 ? (int)Math.Round((double)VoteCounter.bookerVotes / totalSgVotes * 100) : 0 },
                new { name = "Donovan Mitchell", votes = VoteCounter.mitchellVotes, percentage = totalSgVotes > 0 ? (int)Math.Round((double)VoteCounter.mitchellVotes / totalSgVotes * 100) : 0 }
            }
        },
        new {
            position = "Small Forward",
            players = new[] {
                new { name = "LeBron James", votes = VoteCounter.lebronVotes, percentage = totalSfVotes > 0 ? (int)Math.Round((double)VoteCounter.lebronVotes / totalSfVotes * 100) : 0 },
                new { name = "Jayson Tatum", votes = VoteCounter.tatumVotes, percentage = totalSfVotes > 0 ? (int)Math.Round((double)VoteCounter.tatumVotes / totalSfVotes * 100) : 0 },
                new { name = "Kevin Durant", votes = VoteCounter.durantVotes, percentage = totalSfVotes > 0 ? (int)Math.Round((double)VoteCounter.durantVotes / totalSfVotes * 100) : 0 }
            }
        },
        new {
            position = "Power Forward",
            players = new[] {
                new { name = "Giannis Antetokounmpo", votes = VoteCounter.giannisVotes, percentage = totalPfVotes > 0 ? (int)Math.Round((double)VoteCounter.giannisVotes / totalPfVotes * 100) : 0 },
                new { name = "Zion Williamson", votes = VoteCounter.zionVotes, percentage = totalPfVotes > 0 ? (int)Math.Round((double)VoteCounter.zionVotes / totalPfVotes * 100) : 0 },
                new { name = "Anthony Davis", votes = VoteCounter.davisVotes, percentage = totalPfVotes > 0 ? (int)Math.Round((double)VoteCounter.davisVotes / totalPfVotes * 100) : 0 }
            }
        },
        new {
            position = "Center",
            players = new[] {
                new { name = "Nikola Jokic", votes = VoteCounter.jokicVotes, percentage = totalCVotes > 0 ? (int)Math.Round((double)VoteCounter.jokicVotes / totalCVotes * 100) : 0 },
                new { name = "Joel Embiid", votes = VoteCounter.embiidVotes, percentage = totalCVotes > 0 ? (int)Math.Round((double)VoteCounter.embiidVotes / totalCVotes * 100) : 0 },
                new { name = "Victor Wembanyama", votes = VoteCounter.wembyVotes, percentage = totalCVotes > 0 ? (int)Math.Round((double)VoteCounter.wembyVotes / totalCVotes * 100) : 0 }
            }
        }
    };
    return Results.Json(results);
});

app.MapPost("/api/vote", (VoteRequest request) =>
{
    if (request == null)
        return Results.BadRequest("Invalid vote data");

    if (request.pg == "Luka Doncic") VoteCounter.lukaVotes++;
    else if (request.pg == "Shai Gilgeous-Alexander") VoteCounter.shaiVotes++;
    else if (request.pg == "Stephen Curry") VoteCounter.curryVotes++;

    if (request.sg == "Anthony Edwards") VoteCounter.edwardsVotes++;
    else if (request.sg == "Devin Booker") VoteCounter.bookerVotes++;
    else if (request.sg == "Donovan Mitchell") VoteCounter.mitchellVotes++;

    if (request.sf == "Jayson Tatum") VoteCounter.tatumVotes++;
    else if (request.sf == "LeBron James") VoteCounter.lebronVotes++;
    else if (request.sf == "Kevin Durant") VoteCounter.durantVotes++;

    if (request.pf == "Giannis Antetokounmpo") VoteCounter.giannisVotes++;
    else if (request.pf == "Anthony Davis") VoteCounter.davisVotes++;
    else if (request.pf == "Zion Williamson") VoteCounter.zionVotes++;

    if (request.c == "Nikola Jokic") VoteCounter.jokicVotes++;
    else if (request.c == "Joel Embiid") VoteCounter.embiidVotes++;
    else if (request.c == "Victor Wembanyama") VoteCounter.wembyVotes++;

    return Results.Ok();
});

app.Run();

public static class VoteCounter
{
    public static int curryVotes = 0, lukaVotes = 0, shaiVotes = 0;
    public static int edwardsVotes = 0, bookerVotes = 0, mitchellVotes = 0;
    public static int lebronVotes = 0, tatumVotes = 0, durantVotes = 0;
    public static int giannisVotes = 0, zionVotes = 0, davisVotes = 0;
    public static int jokicVotes = 0, embiidVotes = 0, wembyVotes = 0;
}
public class VoteRequest
{
    public string pg { get; set; } = "";
    public string sg { get; set; } = "";
    public string sf { get; set; } = "";
    public string pf { get; set; } = "";
    public string c { get; set; } = "";
}