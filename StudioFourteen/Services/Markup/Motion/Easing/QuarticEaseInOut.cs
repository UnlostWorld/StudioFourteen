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

public class QuarticEaseInOut : EasingFunctionBase
{
	public override float Ease(float p)
	{
		if (p < 0.5d)
		{
			float p2 = p * p;
			return 8f * p2 * p2;
		}
		else
		{
			float f = p - 1f;
			float f2 = f * f;
			return (-8f * f2 * f2) + 1f;
		}
	}
}