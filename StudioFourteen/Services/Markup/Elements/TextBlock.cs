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

public class TextBlock : UiElement
{
	public TextBlock()
	{
		this.VerticalAlignment = VerticalAlignments.Center;
		this.HorizontalAlignment = HorizontalAlignments.Center;
	}

	public string? Text { get; set; }
	public Color Foreground { get; set; } = Color.White;
	public float FontSize { get; set; } = 16;

	public override Vector2 GetDesiredSize()
	{
		int remainder;
		Vector2 desiredSize = new Vector2(0, 0);

		if (this.Text != null)
		{
			desiredSize = ImGui.CalcTextSizeA(
					UiBuilder.DefaultFont,
					this.FontSize,
					float.MaxValue,
					-1,
					this.Text,
					out remainder);
		}

		if (this.Width != float.MaxValue)
		{
			desiredSize.X = this.Width;
		}

		if (this.Height != float.MaxValue)
		{
			desiredSize.Y = this.Height;
		}

		if (this.VerticalAlignment == VerticalAlignments.Stretch)
			desiredSize.Y = float.MaxValue;

		if (this.HorizontalAlignment == HorizontalAlignments.Stretch)
			desiredSize.X = float.MaxValue;

		return desiredSize;
	}

	public override void Layout(Vector2 position, Vector2 maxSize)
	{
		base.Layout(position, maxSize);

		if (this.Text == null)
			return;

		Vector2 textSize = ImGui.CalcTextSize(this.Text, false, maxSize.X);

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

		context.DrawList.AddText(
			UiBuilder.DefaultFont,
			this.FontSize,
			this.LayoutPosition,
			this.Foreground.ToImGuiColor(),
			this.Text);
	}
}