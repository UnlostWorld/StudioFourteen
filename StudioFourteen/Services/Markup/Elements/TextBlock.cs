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
	public TextBlock()
	{
		this.Height = Size.Shrink;
	}

	public enum FontWeights
	{
		Normal,
		Bold,
	}

	public string? Text { get; set; }
	public Color Foreground { get; set; } = Color.White;
	public float FontSize { get; set; } = 16;
	public FontWeights FontWeight { get; set; } = FontWeights.Normal;

	public override void Layout(Vector2 position, Vector2 maxSize)
	{
		base.Layout(position, maxSize);

		if (this.Text == null)
			return;

		Vector2 textSize = ImGui.CalcTextSize(this.Text, false, maxSize.X);

		if (this.Height.IsShrink)
		{
			this.layoutSize.Y = textSize.Y;
		}

		////float horizPadding = (this.LayoutSize.X - textSize.X) / 2;
		////float vertPadding = (this.LayoutSize.Y - textSize.Y) / 2;

		////this.layoutPosition.X += horizPadding;
		////this.layoutPosition.Y += vertPadding;
	}

	public override void Draw(DrawContext context)
	{
		base.Draw(context);

		if (string.IsNullOrEmpty(this.Text))
			return;

		ImFontPtr? font = Studio.Interface.DefaultFont?.ImFont;
		if (this.FontWeight == FontWeights.Bold)
			font = Studio.Interface.BoldFont?.ImFont;

		if (font == null)
			return;

		context.DrawList.AddText(
			font.Value,
			this.FontSize,
			this.LayoutPosition,
			this.Foreground.ToImGuiColor(),
			this.Text);
	}
}