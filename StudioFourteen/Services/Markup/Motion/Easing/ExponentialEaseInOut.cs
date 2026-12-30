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

// Avalonia: MIT
// https://github.com/AvaloniaUI/Avalonia/tree/main/src/Avalonia.Base/Animation/Easings
namespace StudioFourteen.Services.Markup.Motion.Easing;

using System;

public class ExponentialEaseInOut : EasingFunctionBase
{
	public override float Ease(float p)
	{
		if (p < 0.5d)
		{
			return 0.5f * MathF.Pow(2f, (20f * p) - 10f);
		}
		else
		{
			return (-0.5f * MathF.Pow(2f, (-20f * p) + 10f)) + 1f;
		}
	}
}