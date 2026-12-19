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
using StudioFourteen.Services.Rendering;

public class TextBlock : UiElement
{
	public string? Text { get; set; }
	public Color Foreground { get; set; } = Color.White;

	public override void Layout(Vector2 position, Vector2 maxSize)
	{
		base.Layout(position, maxSize);

		Vector2 textSize = ImGui.CalcTextSize(this.Text, false, this.layoutSize.X);

		float horizPadding = (this.layoutSize.X - textSize.X) / 2;
		float vertPadding = (this.layoutSize.Y - textSize.Y) / 2;

		this.layoutPosition.X += horizPadding;
		this.layoutPosition.Y += vertPadding;
	}

	public override void Draw(DrawContext context)
	{
		base.Draw(context);

		context.DrawList.AddText(
			this.layoutPosition,
			this.Foreground.ToImGuiColor(),
			this.Text);
	}
}