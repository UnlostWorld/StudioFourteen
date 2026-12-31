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
	public bool ClipToBounds { get; set; } = false;

	/// <summary>
	/// Gets the size of the largest child in the latest layout pass.
	/// </summary>
	protected Vector2 LayoutChildMaxSize { get; private set; } = Vector2.Zero;
	protected Vector2 ChildOffset { get; set; } = Vector2.Zero;

	public override void Layout(Vector2 position, Vector2 maxSize)
	{
		base.Layout(position, maxSize);

		if (this.Visibility == Visibilities.Collapsed)
			return;

		Vector2 childPosition = new(
			this.LayoutPosition.X + this.Padding.Left,
			this.LayoutPosition.Y + this.Padding.Top);

		childPosition += this.ChildOffset;

		Vector2 childMaxSize = new(
			this.LayoutSize.X - (this.Padding.Left + this.Padding.Right),
			this.LayoutSize.Y - (this.Padding.Top + this.Padding.Bottom));

		this.LayoutChildMaxSize = Vector2.Zero;

		if (this.Direction == Directions.Z)
		{
			foreach(ElementBase element in this.Children)
			{
				if (element is UiElement uiElement)
				{
					uiElement.Layout(childPosition, childMaxSize);
					this.LayoutChildMaxSize = Vector2.Max(this.LayoutChildMaxSize, uiElement.LayoutSize);
				}
			}
		}
		else if (this.Direction == Directions.Vertical)
		{
			float totalHeight = this.Padding.Top;
			int index = 0;
			foreach(ElementBase element in this.Children)
			{
				if (element is UiElement uiElement)
				{
					uiElement.VerticalAlignment = VerticalAlignments.Top;
					uiElement.Layout(childPosition, childMaxSize);
					this.LayoutChildMaxSize = Vector2.Max(this.LayoutChildMaxSize, uiElement.LayoutSize);

					float offset = uiElement.Margin.Top + uiElement.LayoutSize.Y + uiElement.Margin.Bottom + this.Spacing;

					childPosition.Y += offset;
					childMaxSize.Y -= offset;
					totalHeight += offset;
					index++;
				}
			}

			if (this.Height.IsShrink)
			{
				this.layoutSize.Y = totalHeight + this.Padding.Bottom + this.Margin.Bottom;
			}
		}
		else if (this.Direction == Directions.Horizontal)
		{
			float totalWidth = this.Padding.Left;
			int index = 0;
			foreach(ElementBase element in this.Children)
			{
				if (element is UiElement uiElement)
				{
					uiElement.HorizontalAlignment = HorizontalAlignments.Left;
					uiElement.Layout(childPosition, childMaxSize);
					this.LayoutChildMaxSize = Vector2.Max(this.LayoutChildMaxSize, uiElement.LayoutSize);

					float offset = uiElement.Margin.Left + uiElement.LayoutSize.X + uiElement.Margin.Right + this.Spacing;

					childPosition.X += offset;
					childMaxSize.X -= offset;
					totalWidth += offset;
					index++;
				}
			}

			if (this.Width.IsShrink)
			{
				this.layoutSize.X = totalWidth + this.Padding.Right + this.Margin.Right;
			}
		}
	}

	public override void Draw(DrawContext context)
	{
		base.Draw(context);

		if (this.Visibility != Visibilities.Visible)
			return;

		if (this.ClipToBounds)
		{
			context.DrawList.PushClipRect(
				this.LayoutPosition,
				this.LayoutPosition + this.LayoutSize);
		}

		foreach(ElementBase element in this.Children)
		{
			if (element is UiElement uiElement)
			{
				uiElement.Draw(context);
			}
		}

		if (this.ClipToBounds)
		{
			context.DrawList.PopClipRect();
		}
	}
}