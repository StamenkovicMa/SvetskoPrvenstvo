namespace API.DTOs;

public record TeamSummaryDto(long Id, string Name, string? Coach, int Wins, int Losses, int Points);
public record GroupSummaryDto(long Id, string Code, List<TeamSummaryDto> Teams);
public record ChampionshipSummaryDto(long Id, string Name, string Location, DateTime StartsAt, DateTime EndsAt, DateTime Discount10Until, string? Description);
public record HomeDataDto(ChampionshipSummaryDto? Championship, List<GroupSummaryDto> Groups);
