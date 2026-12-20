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

namespace StudioFourteen.Services.Markup;

using System.Numerics;
using global::Dalamud.Bindings.ImGui;
using global::Dalamud.Interface;
using StudioFourteen.Services.Rendering;

public class IconBlock : UiElement
{
	public FontAwesomeIcon Icon { get; set; } = FontAwesomeIcon.None;
	public Color Foreground { get; set; } = Color.White;
	public float IconSize { get; set; } = 12;

	public override Vector2 GetDesiredSize()
	{
		int remainder;
		Vector2 desiredSize = ImGui.CalcTextSizeA(
				UiBuilder.IconFont,
				this.IconSize,
				float.MaxValue,
				-1,
				this.Icon.ToIconString(),
				out remainder);

		if (this.Width != float.MaxValue)
		{
			desiredSize.X = this.Width;
		}

		if (this.Height != float.MaxValue)
		{
			desiredSize.Y = this.Height;
		}

		return desiredSize;
	}

	public override void Draw(DrawContext context)
	{
		base.Draw(context);

		if (this.Icon == FontAwesomeIcon.None)
			return;

		context.DrawList.AddText(
			UiBuilder.IconFont,
			this.IconSize,
			this.LayoutPosition,
			this.Foreground.ToImGuiColor(),
			this.Icon.ToIconString());
	}
}