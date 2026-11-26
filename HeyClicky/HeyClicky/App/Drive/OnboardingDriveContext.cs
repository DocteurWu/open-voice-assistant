using System;
using System.Threading.Tasks;
using HeyClicky.App.Shell;
using Windows.UI;

namespace HeyClicky.App.Drive;

public sealed class OnboardingDriveContext
{
	public required Displays.Monitor Display { get; set; }

	public required Color Accent { get; set; }

	public required Func<string, Task> SpeakLine { get; set; }

	public required Func<int> AudioPlaybackBeganCount { get; set; }

	public required Func<bool> IsResponding { get; set; }

	public string? FirstName { get; set; }

	public required Action StepCompleted { get; set; }

	public required Action<string, double> PlayChime { get; set; }

	public Action<string, float>? PlayDrawingSound { get; set; }
}
