using MacRotator.Core;

namespace MacRotator.Tests.Fakes;

public sealed class RecordingProgress : IProgress<RotationStep>
{
    public List<RotationStep> Steps { get; } = [];

    public void Report(RotationStep value) => Steps.Add(value);

    public StepState FinalStateOf(int stepNumber) => Steps.Last(step => step.Number == stepNumber).State;
}
