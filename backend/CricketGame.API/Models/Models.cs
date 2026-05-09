namespace CricketGame.API.Models;

public class Country
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string FlagUrl { get; set; } = string.Empty;
    public string UniformColor { get; set; } = string.Empty;
    public ICollection<Player> Players { get; set; } = new List<Player>();
}

public class Player
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public int CountryId { get; set; }
    public Country? Country { get; set; }
    public string Role { get; set; } = string.Empty; // Batsman, Bowler, AllRounder
    public int JerseyNumber { get; set; }
    public string PlayerModel3DUrl { get; set; } = string.Empty;
    public PlayerStatistic? Statistics { get; set; }
}

public class GuestAccount
{
    public int Id { get; set; }
    public string Username { get; set; } = string.Empty;
    public string PasswordHash { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
    public ICollection<GameMatch> Matches { get; set; } = new List<GameMatch>();
}

public class GameMatch
{
    public int Id { get; set; }
    public int GuestAccountId { get; set; }
    public GuestAccount? GuestAccount { get; set; }
    public int PlayerCountryId { get; set; }
    public int OpponentCountryId { get; set; }
    public Toss? Toss { get; set; }
    public ICollection<Inning> Innings { get; set; } = new List<Inning>();
    public DateTime CreatedAt { get; set; }
    public string Status { get; set; } = "NotStarted"; // NotStarted, InProgress, Completed
}

public class Toss
{
    public int Id { get; set; }
    public int GameMatchId { get; set; }
    public GameMatch? GameMatch { get; set; }
    public string Winner { get; set; } = string.Empty; // "Player" or "Opponent"
    public string Decision { get; set; } = string.Empty; // "Bat" or "Bowl"
}

public class Inning
{
    public int Id { get; set; }
    public int GameMatchId { get; set; }
    public GameMatch? GameMatch { get; set; }
    public int BattingCountryId { get; set; }
    public int BowlingCountryId { get; set; }
    public int Runs { get; set; }
    public int Wickets { get; set; }
    public int Overs { get; set; }
}

public class PlayerStatistic
{
    public int Id { get; set; }
    public int PlayerId { get; set; }
    public Player? Player { get; set; }
    public int TotalMatches { get; set; }
    public int Runs { get; set; }
    public int Wickets { get; set; }
    public double Average { get; set; }
    public double StrikeRate { get; set; }
}
