using SImulator.ViewModel.Model;
using SImulator.ViewModel.Properties;
using SImulator.ViewModel.Services;
using SIUI.ViewModel;
using System.Globalization;
using System.Collections.ObjectModel;
using System.Windows.Input;
using Utils.Commands;

namespace SImulator.ViewModel;

public sealed partial class GameViewModel
{
    private readonly SimpleCommand _buzzWithoutShowman;
    private readonly Queue<PlayerInfo> _hostlessParticipants = new();
    private readonly List<(PlayerInfo Player, string Answer)> _hostlessDirectAnswers = new();
    private readonly Queue<(PlayerInfo Player, string Answer)> _hostlessReviews = new();
    private PlayerInfo? _hostlessAnswerer;
    private PlayerInfo? _hostlessStaker;
    private bool _hostlessAnswerRevealed;
    private bool _hostlessDirect;
    private bool _hostlessGroupReview;
    private int? _hostlessNumericDeviation;
    internal string[] HostlessWrongAnswers { get; set; } = [];
    internal string HostlessQuestionText { get; set; } = "";
    internal string HostlessNotes { get; set; } = "";
    public string HostlessReviewNotes => HostlessAnswerRevealed ? HostlessNotes : "";
    private LocalAnswerModel? _localAnswerModel;
    private readonly CancellationTokenSource _answerModelCancellation = new();
    private bool _checkingAnswer;
    private HostlessAssessment? _appeal;

    public sealed record HostlessAssessment(PlayerInfo Player, string Answer, decimal Factor, int Points);

    public ObservableCollection<HostlessAssessment> HostlessAssessments { get; } = new();

    public ICommand AppealHostlessAnswer { get; }
    public bool HostlessAppealsOpen { get; private set; }

    public bool CheckingHostlessAnswer
    {
        get => _checkingAnswer;
        private set { _checkingAnswer = value; OnPropertyChanged(); }
    }

    private async Task StartLocalAnswerModelAsync()
    {
        if (!PlayWithoutShowman || !Settings.Model.UseLocalAnswerModel)
        {
            return;
        }

        var model = new LocalAnswerModel();

        try
        {
            if (await model.StartAsync(_answerModelCancellation.Token))
            {
                _localAnswerModel = model;
                return;
            }
        }
        catch (System.ComponentModel.Win32Exception)
        {
            // Continue with group review for answers requiring the model.
        }

        model.Dispose();
        _platformService.ShowMessage(HostlessResources.ModelUnavailable, false);
    }

    /// <summary>
    /// Whether this game is controlled by the players.
    /// </summary>
    public bool PlayWithoutShowman { get; }

    public bool HostlessCanBuzz => PlayWithoutShowman && State == QuestionState.Pressing;

    public ICommand BuzzWithoutShowman => _buzzWithoutShowman;

    public ICommand SubmitHostlessAnswer { get; }

    public ICommand SkipHostlessAnswer { get; }

    public ICommand SubmitHostlessStake { get; }

    public ICommand ScoreReviewedAnswer { get; }

    public string HostlessAnswer { get; set; } = "";

    public string HostlessStake { get; set; } = "";

    public PlayerInfo? HostlessAnswerer
    {
        get => _hostlessAnswerer;
        private set
        {
            _hostlessAnswerer = value;
            OnPropertyChanged();
        }
    }

    public PlayerInfo? HostlessStaker
    {
        get => _hostlessStaker;
        private set
        {
            _hostlessStaker = value;
            OnPropertyChanged();
        }
    }

    public PlayerInfo? HostlessReviewPlayer { get; private set; }

    public string HostlessReviewAnswer { get; private set; } = "";

    public bool HostlessAnswerRevealed
    {
        get => _hostlessAnswerRevealed;
        internal set
        {
            _hostlessAnswerRevealed = value;
            OnPropertyChanged();
            OnPropertyChanged(nameof(HostlessReviewNotes));
        }
    }

    internal void ReportGameError(Exception exc) => OnError(exc.ToString());

    internal void SetHostlessNumericAnswer(int deviation) => _hostlessNumericDeviation = deviation;

    internal void SetHostlessGroupReview() => _hostlessGroupReview = true;

    private int ApplyScore(PlayerInfo player, bool right, decimal factor = 1m)
    {
        var amount = IsCommonPrice ? (right ? Price : NegativePrice ?? Price) : player.Stake;

        if (right)
        {
            amount = (int)(amount * factor);
            player.Sum += amount;
            player.Right++;
            _gameLogger.Write("{0} +{1}", player.Name, amount);
        }
        else
        {
            amount = Settings.Model.SubstractOnWrong ? amount : 0;
            player.Sum -= amount;
            player.Wrong++;
        }

        if (!_isQuestion)
        {
            return right ? amount : -amount;
        }

        _answeringHistory.Push(Tuple.Create(player, amount, right));

        var index = Players.IndexOf(player);

        if (right)
        {
            PresentationController.PlayerIsRight(index);
        }
        else
        {
            _gameLogger.Write("{0} -{1}", player.Name, amount);
            PresentationController.PlayerIsWrong(index);
        }

        return right ? amount : -amount;
    }

    private void ResetHostlessQuestion()
    {
        if (!PlayWithoutShowman)
        {
            return;
        }

        HostlessAnswerer = null;
        HostlessStaker = null;
        HostlessAnswerRevealed = false;
        _hostlessParticipants.Clear();
        _hostlessDirectAnswers.Clear();
        _hostlessReviews.Clear();
        ShowHostlessReview();
        _hostlessDirect = false;
        _hostlessNumericDeviation = null;
        _hostlessGroupReview = false;
        HostlessWrongAnswers = [];
        HostlessQuestionText = "";
        HostlessNotes = "";
        HostlessAssessments.Clear();
        HostlessAppealsOpen = false;
        OnPropertyChanged(nameof(HostlessAppealsOpen));
        _appeal = null;
    }

    private void OpenHostlessInput(PlayerInfo player)
    {
        HostlessAnswer = "";
        OnPropertyChanged(nameof(HostlessAnswer));
        HostlessAnswerer = player;
        RunThinkingTimer_Executed(0);

        if (player.IsConnected && player.Id is { } connectionId)
        {
            _buttonManager?.TryGetCommandExecutor()?.AskTextAnswer(connectionId);
        }
    }

    internal void OpenHostlessDirectAnswers()
    {
        _hostlessDirect = true;
        State = QuestionState.Thinking;
        _hostlessParticipants.Clear();
        _hostlessDirectAnswers.Clear();

        var participants = QuestionForAll
            ? Players.Where(player => IsCommonPrice || player.Stake > 0)
            : Players.Where(player => ReferenceEquals(player, _selectedPlayer ?? Chooser)).Take(1);

        foreach (var player in participants)
        {
            _hostlessParticipants.Enqueue(player);
        }

        OpenNextHostlessDirectAnswer();
    }

    private async void OpenNextHostlessDirectAnswer()
    {
        UnselectPlayer();

        if (!_hostlessParticipants.TryDequeue(out var player))
        {
            CheckingHostlessAnswer = true;
            foreach (var (answerer, answer) in _hostlessDirectAnswers.ToArray())
            {
                await ScoreHostlessAnswerAsync(answerer, answer);
                if (_answerModelCancellation.IsCancellationRequested)
                {
                    return;
                }
            }

            CheckingHostlessAnswer = false;
            _hostlessDirectAnswers.Clear();
            _gameActions.MoveNext();
            return;
        }

        _selectedPlayer = player;
        player.IsSelected = true;
        ThinkingTimeMax = QuestionForAll ? Settings.Model.FinalQuestionThinkingTime : Settings.Model.SpecialQuestionThinkingTime;
        OpenHostlessInput(player);
    }

    private void SubmitHostlessText() => SubmitHostlessText(HostlessAnswer);

    private void SubmitHostlessText(string text, string? connectionId = null)
    {
        var answer = text.Trim();

        if (answer.Length is 0 or > 512)
        {
            return;
        }

        if (LocalInfo.LayoutMode == LayoutMode.AnswerOptions)
        {
            var option = LocalInfo.AnswerOptions.Options.FirstOrDefault(
                option => string.Equals(option.Label, answer, StringComparison.OrdinalIgnoreCase));

            if (option == null)
            {
                if (connectionId == null)
                {
                    _platformService.ShowMessage(HostlessResources.ChooseListedOption, false);
                }
                else
                {
                    _buttonManager?.TryGetCommandExecutor()?.AskTextAnswer(connectionId);
                }

                return;
            }

            answer = option.Label;
        }

        FinishHostlessAnswer(answer);
    }

    private async void FinishHostlessAnswer(string answer)
    {
        if (HostlessAnswerer is not { } player || HostlessAnswerRevealed || IsPaused || _isDisposed)
        {
            return;
        }

        HostlessAnswerer = null;
        StopThinkingTimer_Executed(0);

        if (player.IsConnected && player.Id is { } connectionId)
        {
            _buttonManager?.TryGetCommandExecutor()?.Cancel(connectionId);
        }

        if (_hostlessDirect)
        {
            _hostlessDirectAnswers.Add((player, answer));
            OpenNextHostlessDirectAnswer();
            return;
        }

        CheckingHostlessAnswer = true;
        var right = await ScoreHostlessAnswerAsync(player, answer);
        if (_answerModelCancellation.IsCancellationRequested)
        {
            return;
        }

        CheckingHostlessAnswer = false;
        if (right is > 0)
        {
            Chooser = player;
            State = QuestionState.Normal;
            _gameActions.OnRightAnswer(!IsQuestionFinished);
            return;
        }

        ReturnToQuestion();

        if (_selectedPlayers.Count == Players.Count)
        {
            CloseHostlessBuzz();
        }
    }

    private async Task<decimal?> ScoreHostlessAnswerAsync(PlayerInfo player, string answer)
    {
        var basicVerdict = JudgeHostlessAnswer(answer);
        decimal? factor = basicVerdict.HasValue ? (basicVerdict.Value ? 1m : -1m) : null;

        if (Settings.Model.UseLocalAnswerModel && !_hostlessGroupReview && _hostlessNumericDeviation == null &&
            LocalInfo.LayoutMode != LayoutMode.AnswerOptions && !string.IsNullOrWhiteSpace(answer) &&
            !string.IsNullOrWhiteSpace(HostlessQuestionText))
        {
            factor = _localAnswerModel == null ? null : await _localAnswerModel.GradeAsync(
                HostlessQuestionText, QuestionAnswers, HostlessWrongAnswers, HostlessNotes, answer, _answerModelCancellation.Token);
        }

        if (_answerModelCancellation.IsCancellationRequested)
        {
            return null;
        }

        if (factor.HasValue)
        {
            var points = ApplyScore(player, factor > 0, factor.Value);
            if (!string.IsNullOrWhiteSpace(answer))
            {
                HostlessAssessments.Add(new(player, answer, factor.Value, points));
            }
        }
        else
        {
            _hostlessReviews.Enqueue((player, answer));
        }

        return factor;
    }

    private bool? JudgeHostlessAnswer(string answer)
    {
        if (string.IsNullOrWhiteSpace(answer))
        {
            return false;
        }

        if (_hostlessGroupReview)
        {
            return null;
        }

        var keys = QuestionAnswers.Where(key => !string.IsNullOrWhiteSpace(key)).ToArray();

        if (LocalInfo.LayoutMode == LayoutMode.AnswerOptions)
        {
            var options = LocalInfo.AnswerOptions.Options;
            keys = keys.Where(key => options.Any(option => option.Label == key)).ToArray();
            return keys.Length == 0 ? null : keys.Contains(answer, StringComparer.OrdinalIgnoreCase);
        }

        if (_hostlessNumericDeviation is int deviation)
        {
            var numbers = keys.Select(ParseNumber).OfType<double>().ToArray();
            var value = ParseNumber(answer);

            return numbers.Length == 0
                ? null
                : value.HasValue && numbers.Any(number => Math.Abs(value.Value - number) <= deviation);
        }

        return HostlessTextAnswerChecker.IsRight(answer, keys, HostlessWrongAnswers);
    }

    private static double? ParseNumber(string text) => double.TryParse(
        text.Replace(',', '.'), NumberStyles.Float, CultureInfo.InvariantCulture, out var value) &&
        double.IsFinite(value) ? value : null;

    private void CloseHostlessBuzz()
    {
        if (!HostlessCanBuzz)
        {
            return;
        }

        State = QuestionState.Normal;
        StopQuestionTimer_Executed(0);
        StopButtons();
        PresentationController.NoAnswer();
        _gameActions.OnRightAnswer(!IsQuestionFinished);
    }

    private bool OpenHostlessStakes()
    {
        _hostlessParticipants.Clear();

        foreach (var player in Players)
        {
            player.Stake = 0;

            if (player.Sum > 0)
            {
                _hostlessParticipants.Enqueue(player);
            }
        }

        OpenNextHostlessStake();
        return HostlessStaker != null;
    }

    private void OpenNextHostlessStake()
    {
        HostlessStake = "";
        OnPropertyChanged(nameof(HostlessStake));
        HostlessStaker = _hostlessParticipants.TryDequeue(out var player) ? player : null;
    }

    private void SaveHostlessStake()
    {
        if (HostlessStaker is not { } player)
        {
            return;
        }

        if (!int.TryParse(HostlessStake, out var stake) || stake < 1 || stake > player.Sum)
        {
            _platformService.ShowMessage(string.Format(HostlessResources.StakeRange, player.Sum), false);
            return;
        }

        player.Stake = stake;
        OpenNextHostlessStake();

        if (HostlessStaker == null)
        {
            _gameActions.MoveNext();
        }
    }

    private void ShowHostlessReview()
    {
        var hasReview = _hostlessReviews.TryPeek(out var review);
        HostlessReviewPlayer = hasReview ? review.Player : null;
        HostlessReviewAnswer = hasReview ? review.Answer : "";
        OnPropertyChanged(nameof(HostlessReviewPlayer));
        OnPropertyChanged(nameof(HostlessReviewAnswer));
    }

    private void AppealAssessment(object? argument)
    {
        if (!HostlessAppealsOpen || HostlessReviewPlayer != null ||
            argument is not HostlessAssessment assessment || !HostlessAssessments.Contains(assessment))
        {
            return;
        }

        _appeal = assessment;
        HostlessReviewPlayer = assessment.Player;
        HostlessReviewAnswer = assessment.Answer;
        OnPropertyChanged(nameof(HostlessReviewPlayer));
        OnPropertyChanged(nameof(HostlessReviewAnswer));
    }

    private void ResolveHostlessReview(decimal factor)
    {
        if (_appeal is { } appeal)
        {
            _appeal = null;
            appeal.Player.Sum -= appeal.Points;
            if (appeal.Factor > 0)
            {
                appeal.Player.Right--;
            }
            else
            {
                appeal.Player.Wrong--;
            }

            ApplyScore(appeal.Player, factor > 0, factor);
            HostlessAssessments.Remove(appeal);
            ShowHostlessReview();
            return;
        }

        if (HostlessReviewPlayer == null || !_hostlessReviews.TryDequeue(out var review))
        {
            return;
        }

        ApplyScore(review.Player, factor > 0, factor);

        if (factor > 0 && !_hostlessDirect)
        {
            Chooser = review.Player;
        }

        ShowHostlessReview();

        if (HostlessReviewPlayer == null && _continuation == null)
        {
            EndQuestion();
        }
    }
}
