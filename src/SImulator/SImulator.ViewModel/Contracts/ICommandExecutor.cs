namespace SImulator.ViewModel.Contracts;

public interface ICommandExecutor
{
    void OnStage(string stageName);

    void AskStake(string connectionId, int maximum);

    void AskTextAnswer();

    void AskTextAnswer(string connectionId);

    void AskOralAnswer(string connectionId);

    void Cancel();

    void Cancel(string connectionId);

    void AskPressButton();

    void SetAppeals(string connectionId, IReadOnlyList<WebAppeal> appeals) { }

    void SetQuestionSelection(string connectionId, WebQuestionSelection? selection) { }
}

public sealed record WebAppeal(Guid Id, string Name, string Answer, int Points);

public sealed record WebQuestionSelection(int Id, WebQuestionTheme[] Themes);

public sealed record WebQuestionTheme(string Name, int?[] Prices);
