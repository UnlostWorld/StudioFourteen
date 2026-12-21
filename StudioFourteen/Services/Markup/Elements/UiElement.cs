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

using System;
using System.Numerics;

public abstract class UiElement : ElementBase
{
	protected Vector2 layoutPosition;
	protected Vector2 layoutSize;

	public enum HorizontalAlignments
	{
		Stretch,
		Left,
		Center,
		Right,
	}

	public enum VerticalAlignments
	{
		Stretch,
		Left,
		Center,
		Right,
	}

	public Margin Margin { get; set; }
	public float MinWidth { get; set; } = 0;
	public float Width { get; set; } = float.MaxValue;
	public float MinHeight { get; set; } = 0;
	public float Height { get; set; } = float.MaxValue;

	public HorizontalAlignments HorizontalAlignment { get; set; } = HorizontalAlignments.Stretch;
	public VerticalAlignments VerticalAlignment { get; set; } = VerticalAlignments.Stretch;

	public Vector2 LayoutPosition => this.layoutPosition;
	public Vector2 LayoutSize => this.layoutSize;

	public Window? Root { get; private set; }
	public MarkupWindowHost? Host { get; private set; }

	public virtual Vector2 GetDesiredSize()
	{
		float desiredWidth = this.Width;
		if (this.HorizontalAlignment == HorizontalAlignments.Stretch)
		{
			desiredWidth = float.MaxValue;
		}
		else if (desiredWidth == float.MaxValue)
		{
			desiredWidth = 0;
		}

		float desiredHeight = this.Height;
		if (this.VerticalAlignment == VerticalAlignments.Stretch)
		{
			desiredHeight = float.MaxValue;
		}
		else if (desiredHeight == float.MaxValue)
		{
			desiredHeight = 0;
		}

		return new Vector2(
			desiredWidth + this.Margin.Left + this.Margin.Right,
			desiredHeight + this.Margin.Top + this.Margin.Bottom);
	}

	public virtual void Layout(Vector2 position, Vector2 maxSize)
	{
		this.layoutPosition = position;

		this.layoutSize = this.GetDesiredSize();

		this.layoutSize.X = MathF.Min(this.layoutSize.X, maxSize.X);
		this.layoutSize.Y = MathF.Min(this.layoutSize.Y, maxSize.Y);

		this.layoutPosition.X += this.Margin.Left;
		this.layoutPosition.Y += this.Margin.Top;

		if (this.Width != float.MaxValue)
			this.layoutSize.X = this.Width;

		if (this.Height != float.MaxValue)
			this.layoutSize.Y = this.Height;

		this.layoutSize.X -= this.Margin.Left + this.Margin.Right;
		this.layoutSize.Y -= this.Margin.Top + this.Margin.Bottom;
		this.layoutSize.X = MathF.Max(this.layoutSize.X, this.MinWidth);
		this.layoutSize.Y = MathF.Max(this.layoutSize.Y, this.MinHeight);
	}

	public virtual void Draw(DrawContext context)
	{
		this.Host = context.Host;
		this.Root = context.Root;

		/*context.DrawList.AddRect(
			this.LayoutPosition,
			this.LayoutPosition + this.LayoutSize,
			uint.MaxValue);*/
	}
}