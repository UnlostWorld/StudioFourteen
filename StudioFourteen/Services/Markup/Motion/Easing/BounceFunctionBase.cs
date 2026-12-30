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

public abstract class BounceFunctionBase : EasingFunctionBase
{
	protected float Bounce(float p)
	{
		if (p < 4f / 11.0f)
		{
			return (121f * p * p) / 16.0f;
		}
		else if (p < 8f / 11.0f)
		{
			return (363f / 40.0f * p * p) - (99f / 10.0f * p) + (17f / 5.0f);
		}
		else if (p < 9d / 10.0d)
		{
			return (4356f / 361.0f * p * p) - (35442f / 1805.0f * p) + (16061f / 1805.0f);
		}
		else
		{
			return (54f / 5.0f * p * p) - (513f / 25.0f * p) + (268f / 25.0f);
		}
	}
}