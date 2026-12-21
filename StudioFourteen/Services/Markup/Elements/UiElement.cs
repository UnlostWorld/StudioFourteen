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

	public Margin Margin { get; set; }
	public float MinWidth { get; set; } = 0;
	public Size Width { get; set; } = Size.Expand;
	public float MinHeight { get; set; } = 0;
	public Size Height { get; set; } = Size.Expand;

	public Vector2 LayoutPosition => this.layoutPosition;
	public Vector2 LayoutSize => this.layoutSize;

	public Window? Root { get; private set; }
	public MarkupWindowHost? Host { get; private set; }

	public virtual void Layout(Vector2 position, Vector2 maxSize)
	{
		this.layoutPosition = position;

		this.layoutSize = maxSize;
		this.layoutSize.X -= this.Margin.Left + this.Margin.Right;
		this.layoutSize.Y -= this.Margin.Top + this.Margin.Bottom;

		this.layoutPosition.X += this.Margin.Left;
		this.layoutPosition.Y += this.Margin.Top;

		if (this.Width.IsValue)
			this.layoutSize.X = this.Width.Value;

		if (this.Height.IsValue)
			this.layoutSize.Y = this.Height.Value;

		////if (this.Height.IsExpand)
		////	this.layoutSize.X -= this.Margin.Left + this.Margin.Right;

		////if (this.Width.IsExpand)
		////	this.layoutSize.Y -= this.Margin.Top + this.Margin.Bottom;

		this.layoutSize.X = MathF.Max(this.layoutSize.X, this.MinWidth);
		this.layoutSize.Y = MathF.Max(this.layoutSize.Y, this.MinHeight);
	}

	public virtual void Draw(DrawContext context)
	{
		this.Host = context.Host;
		this.Root = context.Root;

		if (this.Debug)
		{
			context.DrawList.AddRect(
				this.LayoutPosition,
				this.LayoutPosition + this.LayoutSize,
				uint.MaxValue);
		}
	}
}