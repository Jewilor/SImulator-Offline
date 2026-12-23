using System.Collections.Generic;
using System.Threading.Tasks;
using System;

namespace SImulator.Implementation.ButtonManagers.WebNew;

public interface IGameRepository
{
    ICollection<string> BannedNames { get; }

    ConnectionPersonData[] Players { get; }

    string StageName { get; set; }

    Task<bool> TryAddPlayerAsync(string id, string userName);

    Task<bool> TryRemovePlayerAsync(string playerName);

    GameInfo? TryGetGameById(int gameId);

    void OnPlayerPress(string playerName);

    void OnPlayerAnswer(string connectionId, string playerName, string answer, bool isPreliminary);

    void OnPlayerPass(string connectionId, string playerName);

    void OnPlayerStake(string playerName, int stake);

    Task<string?> TryAppealAsync(string connectionId, Guid assessmentId);

    Task<bool> TrySelectQuestionAsync(string connectionId, int selectionId, int themeIndex, int questionIndex);
}
