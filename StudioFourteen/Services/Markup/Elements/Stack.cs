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
	public float Spacing { get; set; } = 0;

	public override Vector2 GetDesiredSize()
	{
		Vector2 desiredSize = base.GetDesiredSize();

		if (this.Direction == Directions.Horizontal)
		{
			desiredSize.X = 0;
			foreach(ElementBase element in this.Children)
			{
				if (element is UiElement uiElement)
				{
					Vector2 childDesiredSize = uiElement.GetDesiredSize();
					desiredSize.X += childDesiredSize.X + this.Spacing;
				}
			}
		}
		else if (this.Direction == Directions.Vertical)
		{
			desiredSize.Y = 0;
			foreach(ElementBase element in this.Children)
			{
				if (element is UiElement uiElement)
				{
					Vector2 childDesiredSize = uiElement.GetDesiredSize();
					desiredSize.Y += childDesiredSize.Y + this.Spacing;
				}
			}
		}

		return desiredSize;
	}

	public override void Layout(Vector2 position, Vector2 maxSize)
	{
		base.Layout(position, maxSize);

		Vector2 childPosition = new(
			this.LayoutPosition.X + this.Padding.Left,
			this.LayoutPosition.Y + this.Padding.Top);

		Vector2 childMaxSize = new(
			this.LayoutSize.X - (this.Padding.Left + this.Padding.Right),
			this.LayoutSize.Y - (this.Padding.Top + this.Padding.Bottom));

		if (this.Direction == Directions.Z)
		{
			foreach(ElementBase element in this.Children)
			{
				if (element is UiElement uiElement)
				{
					uiElement.Layout(childPosition, childMaxSize);
				}
			}
		}
		else if (this.Direction == Directions.Vertical)
		{
			foreach(ElementBase element in this.Children)
			{
				if (element is UiElement uiElement)
				{
					uiElement.Layout(childPosition, childMaxSize);
					childPosition.Y += uiElement.LayoutSize.Y + this.Spacing;
					childMaxSize.Y -= uiElement.LayoutSize.Y + this.Spacing;
				}
			}
		}
		else if (this.Direction == Directions.Horizontal)
		{
			foreach(ElementBase element in this.Children)
			{
				if (element is UiElement uiElement)
				{
					uiElement.Layout(childPosition, childMaxSize);
					childPosition.X += uiElement.LayoutSize.X + this.Spacing;
					childMaxSize.X -= uiElement.LayoutSize.X + this.Spacing;
				}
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