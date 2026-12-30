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
using System;
using System.Numerics;

public abstract class AnimationBase
{
	public PropertyInfo? TargetProperty { get; set; }
	public ElementBase? TargetElement { get; set; }

	public float Time { get; set; } = 0.0f;
	public float Duration { get; set; } = 1.0f;
	public bool IsComplete { get; private set; }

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
		}

		object? val = this.GetValue(this.Progress);

		if (val == null)
			return;

		this.TargetProperty.SetValue(this.TargetElement, val);
	}

	protected abstract object? GetValue(float progress);
}

public abstract class Animation<T> : AnimationBase
{
	public T? From { get; set; } = default;
	public T? To { get; set; } = default;

	public override void Begin()
	{
		if (this.From == null && this.TargetProperty != null)
		{
			this.From = (T?)this.TargetProperty.GetValue(this.TargetElement);
		}

		if (this.From == null)
			throw new Exception("Animation missing 'from' value");

		if (this.To == null)
			throw new Exception("Animation missing 'to' value");

		base.Begin();
	}

	protected sealed override object? GetValue(float progress)
	{
		if (this.From == null || this.To == null)
			return null;

		return this.Lerp(progress);
	}

	protected abstract T Lerp(float progress);
}

public class FloatAnimation : Animation<float>
{
	protected override float Lerp(float progress) => float.Lerp(this.From, this.To, progress);
}

public class Vector2Animation : Animation<Vector2>
{
	protected override Vector2 Lerp(float progress) => Vector2.Lerp(this.From, this.To, progress);
}