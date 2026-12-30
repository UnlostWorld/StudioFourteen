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
using CommunityToolkit.Mvvm.ComponentModel;

public abstract partial class LayoutElementBase : AnimatedElementBase
{
	protected Vector2 layoutPosition;
	protected Vector2 layoutSize;

	public enum HorizontalAlignments
	{
		Left,
		Center,
		Right,
	}

	public enum VerticalAlignments
	{
		Top,
		Center,
		Bottom,
	}

	public enum Visibilities
	{
		Visible,
		Hidden,
		Collapsed,
	}

	[ObservableProperty] public partial Margin Margin { get; set; }
	[ObservableProperty] public partial float MinWidth { get; set; } = 0;
	[ObservableProperty] public partial Size Width { get; set; } = Size.Expand;
	[ObservableProperty] public partial float MinHeight { get; set; } = 0;
	[ObservableProperty] public partial Size Height { get; set; } = Size.Expand;
	[ObservableProperty] public partial HorizontalAlignments HorizontalAlignment { get; set; } = HorizontalAlignments.Center;
	[ObservableProperty] public partial VerticalAlignments VerticalAlignment { get; set; } = VerticalAlignments.Center;
	[ObservableProperty] public partial Visibilities Visibility { get; set; } = Visibilities.Visible;

	public Vector2 LayoutPosition => this.layoutPosition;
	public Vector2 LayoutSize => this.layoutSize;

	public Window? Root { get; private set; }
	public MarkupWindowHost? Host { get; private set; }

	public virtual void Layout(Vector2 position, Vector2 maxSize)
	{
		this.layoutPosition = position;

		if (this.Visibility == Visibilities.Collapsed)
		{
			this.layoutSize = Vector2.Zero;
			return;
		}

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

		this.LayoutAlign();
	}

	public virtual Vector2 GetDesiredSize(Vector2 layoutSize)
	{
		return layoutSize;
	}

	public virtual void LayoutAlign()
	{
		Vector2 finalSize = this.GetDesiredSize(this.layoutSize);

		Vector2 delta = this.LayoutSize - finalSize;

		if (this.Width.IsShrink)
			this.layoutSize.X = finalSize.X;

		if (this.Height.IsShrink)
			this.layoutSize.Y = finalSize.Y;

		if (this.HorizontalAlignment == HorizontalAlignments.Center)
		{
			this.layoutPosition.X += delta.X / 2;
		}
		else if (this.HorizontalAlignment == HorizontalAlignments.Right)
		{
			this.layoutPosition.X += delta.X;
		}

		if (this.VerticalAlignment == VerticalAlignments.Center)
		{
			this.layoutPosition.Y += delta.Y / 2;
		}
		else if (this.VerticalAlignment == VerticalAlignments.Bottom)
		{
			this.layoutPosition.Y += delta.Y;
		}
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

		if (!this.IsInitialized)
		{
			context.DrawList.AddRect(
				this.LayoutPosition,
				this.LayoutPosition + this.LayoutSize,
				0xFF0000FF);
		}
	}
}
