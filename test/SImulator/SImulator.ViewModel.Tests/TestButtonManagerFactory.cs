using SImulator.ViewModel.ButtonManagers;

using SImulator.ViewModel.Contracts;
using SImulator.ViewModel.Core;
using SImulator.ViewModel.Model;
using System.Collections.Concurrent;

namespace SImulator.ViewModel.Tests;

internal sealed class TestButtonManagerFactory : ButtonManagerFactory
{
    public ConcurrentDictionary<string, WebQuestionSelection> Selections { get; } = new();

    public override Task<IButtonManager?> CreateAsync(AppSettings settings, IButtonManagerListener listener, IPlatformService platform) =>
        settings.UsePlayersKeys == PlayerKeysModes.WebNew
            ? Task.FromResult<IButtonManager?>(new TestWebButtons(listener, Selections))
            : base.CreateAsync(settings, listener, platform);

    private sealed class TestWebButtons(IButtonManagerListener listener, ConcurrentDictionary<string, WebQuestionSelection> selections)
        : ButtonManagerBase(listener), ICommandExecutor
    {
        public override bool ArePlayersManaged() => true;
        public override bool Start() => true;
        public override void Stop() { }
        public override ICommandExecutor TryGetCommandExecutor() => this;
        public void OnStage(string stageName) { }
        public void AskStake(string connectionId, int maximum) { }
        public void AskTextAnswer() { }
        public void AskTextAnswer(string connectionId) { }
        public void AskOralAnswer(string connectionId) { }
        public void Cancel() { }
        public void Cancel(string connectionId) { }
        public void AskPressButton() { }

        public void SetQuestionSelection(string connectionId, WebQuestionSelection? selection)
        {
            if (selection == null)
            {
                selections.TryRemove(connectionId, out _);
            }
            else
            {
                selections[connectionId] = selection;
            }
        }
    }
}
