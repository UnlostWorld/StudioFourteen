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

using Dalamud.Interface.Utility;
using StudioFourteen.Services.Markup;
using StudioFourteen.Services.Markup.Shapes;

public class Blur : ShapeBase
{
	public float CornerRadius { get; set; } = 6;

	public override void Draw(DrawContext context)
	{
		base.Draw(context);

		if (this.Visibility != Visibilities.Visible)
			return;

		ImGuiHelpers.AddBlurBehind(
			context.DrawList,
			this.LayoutPosition,
			this.LayoutPosition + this.LayoutSize,
			1.5f,
			this.CornerRadius,
			default,
			default,
			0);
	}
}