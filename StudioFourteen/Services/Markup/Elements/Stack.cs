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

public class Stack : UiElement
{
	public enum Directions
	{
		Z,
		Vertical,
		Horizontal,
	}

	public Directions Direction { get; set; } = Directions.Z;
	public Margin Padding { get; set; }

	public override void Layout(Vector2 position, Vector2 maxSize)
	{
		base.Layout(position, maxSize);

		Vector2 childPosition = new(
			this.layoutPosition.X + this.Padding.Left,
			this.layoutPosition.Y + this.Padding.Top);

		Vector2 childMaxSize = new(
			this.layoutSize.X - (this.Padding.Left + this.Padding.Right),
			this.layoutSize.Y - (this.Padding.Top + this.Padding.Bottom));

		Vector2 childOffset = Vector2.Zero;

		if (this.Direction == Directions.Vertical)
		{
			childMaxSize.Y = childMaxSize.Y / this.Children.Count;
			childOffset.Y = childMaxSize.Y;
		}

		foreach(ElementBase element in this.Children)
		{
			if (element is UiElement uiElement)
			{
				uiElement.Layout(childPosition, childMaxSize);
				childPosition.Y += childOffset.Y;
			}
		}
	}

	public override void Draw(DrawContext context)
	{
		base.Draw(context);

		foreach(ElementBase element in this.Children)
		{
			if (element is UiElement uiElement)
			{
				uiElement.Draw(context);
			}
		}
	}
}