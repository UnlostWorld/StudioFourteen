// .                    @@             _____ _______ _    _ _____ _____ ____
//          @       @@@@@             / ____|__   __| |  | |  __ \_   _/ __ \
//         @@@  @@@@                 | (___    | |  | |  | | |  | || || |  | |
//         @@@@@@@@@  @    @          \___ \   | |  | |  | | |  | || || |  | |
//        @@@@       @@@@@@@          ____) |  | |  | |__| | |__| || || |__| |
//    @@@@@             @@@          |_____/   |_|   \____/|_____/_____\____/
//     @@@      @@@      @@        ___     _    _   _  __   _____  ___  ___  _  _
//      @@    @@@@@@@    @@       |  _|  / _ \ | | | || _ \|_   _|| __|| __|| \| |
//      @@    @@@@@@@    @   @    | __| | (_) || |_| ||   /  | |  | _| | _| | .` |
//    @@@@      @@@      @@@@     |_|    \___/  \___/ |_|_\  |_|  |___||___||_|\_|
//     @@@@             @@@        https://github.com/UnlostWorld/StudioFourteen
//       @@@@@      @@@@@
//        @@@@@@@@@@@@@@                This software is licensed under the
//            @@@@  @                  GNU AFFERO GENERAL PUBLIC LICENSE v3

namespace StudioFourteen.Services.Markup.Motion;

using System.Reflection;
using StudioFourteen.Services.Markup.Motion.Easing;

public abstract class AnimationBase
{
	public delegate void AnimationEvent(AnimationBase sender);

	public event AnimationEvent? AnimationComplete;

	public PropertyInfo? TargetProperty { get; set; }
	public ElementBase? TargetElement { get; set; }

	public EasingFunctionBase? Easing { get; set; }

	public float Time { get; set; } = 0.0f;
	public float Duration { get; set; } = 1.0f;
	public bool IsComplete { get; private set; } = true;
	public bool Reverse { get; set; }

	public float Progress
	{
		get
		{
			return this.Time / this.Duration;
		}
	}

	public virtual void Begin()
	{
		this.Time = 0;
		this.IsComplete = false;
	}

	public void Advance(float deltaTime)
	{
		if (this.TargetElement == null || this.TargetProperty == null)
			return;

		if (this.IsComplete)
			return;

		this.Time += deltaTime;

		if (this.Time > this.Duration)
		{
			this.IsComplete = true;
			this.Time = this.Duration;
			this.AnimationComplete?.Invoke(this);
		}

		float p = this.Progress;

		if (this.Easing != null)
			p = this.Easing.Ease(p);

		if (this.Reverse)
			p = 1 - p;

		object? val = this.GetValue(p);

		if (val == null)
			return;

		this.TargetProperty.SetValue(this.TargetElement, val);
	}

	protected abstract object? GetValue(float progress);
}
