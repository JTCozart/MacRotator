using MacRotator.Core;

namespace MacRotator.UI;

public sealed class StepViewModel : ObservableObject
{
    private StepState _state = StepState.Pending;
    private string _detail = "";

    public StepViewModel(string title) => Title = title;

    public string Title { get; }

    public StepState State
    {
        get => _state;
        set { if (SetField(ref _state, value)) Raise(nameof(Glyph)); }
    }

    public string Detail
    {
        get => _detail;
        set => SetField(ref _detail, value);
    }

    public string Glyph => State switch
    {
        StepState.Running => "▶",
        StepState.Succeeded => "✔",
        StepState.Warning => "!",
        StepState.Failed => "✖",
        _ => "○",
    };
}
