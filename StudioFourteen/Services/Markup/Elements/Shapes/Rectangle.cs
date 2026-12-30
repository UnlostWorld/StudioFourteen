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

namespace StudioFourteen.Services.Markup.Shapes;

using global::Dalamud.Bindings.ImGui;

public class Rectangle : ShapeBase
{
	public float CornerRadius { get; set; } = 6;

	public override void Draw(DrawContext context)
	{
		base.Draw(context);

		if (this.Visibility != Visibilities.Visible)
			return;

		ImDrawFlags flags = ImDrawFlags.RoundCornersAll;

		if (this.Fill.A > 0)
		{
			context.DrawList.AddRectFilled(
				this.LayoutPosition,
				this.LayoutPosition + this.LayoutSize,
				this.Fill.ToImGuiColor(),
				this.CornerRadius,
				flags);
		}

		context.DrawList.AddRect(
			this.LayoutPosition,
			this.LayoutPosition + this.LayoutSize,
			this.Stroke.ToImGuiColor(),
			this.CornerRadius,
			flags,
			this.Thickness);
	}
}
