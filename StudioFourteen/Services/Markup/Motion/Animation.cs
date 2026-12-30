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

using System;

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
