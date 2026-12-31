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
using SharpDX.Direct3D9;
using StudioFourteen.Services.Rendering;

public class TextBlock : UiElement
{
	public TextBlock()
	{
		this.Width = Size.Shrink;
		this.HorizontalAlignment = HorizontalAlignments.Left;
		this.Height = Size.Shrink;
		this.VerticalAlignment = VerticalAlignments.Center;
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

	protected ImFontPtr? Font
	{
		get
		{
			ImFontPtr? font = Studio.Interface.DefaultFont?.ImFont;
			if (this.FontWeight == FontWeights.Bold)
				font = Studio.Interface.BoldFont?.ImFont;

			return font;
		}
	}

	public override Vector2 GetDesiredSize(Vector2 layoutSize)
	{
		if (this.Text == null || this.Font == null)
			return layoutSize;

		return ImGui.CalcTextSizeA(this.Font.Value, this.FontSize, layoutSize.X, layoutSize.X, this.Text, out int remaining) + new Vector2(6, 0);
	}

	public override void Draw(DrawContext context)
	{
		base.Draw(context);

		if (string.IsNullOrEmpty(this.Text))
			return;

		if (this.Font == null)
			return;

		context.DrawList.AddText(
			this.Font.Value,
			this.FontSize,
			this.LayoutPosition,
			this.Foreground.ToImGuiColor(),
			this.Text,
			this.LayoutSize.X);
	}
}