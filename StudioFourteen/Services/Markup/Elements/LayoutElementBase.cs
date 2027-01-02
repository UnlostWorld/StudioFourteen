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
	protected Vector2 layoutMaxPosition;
	protected Vector2 layoutMaxSize;
	protected Vector2 layoutDesiredSize;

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
	public Vector2 LayoutMaxPosition => this.layoutMaxPosition;
	public Vector2 LayoutMaxSize => this.layoutMaxSize;
	public Vector2 LayoutDesiredSize => this.layoutDesiredSize;

	public virtual void Layout(Vector2 position, Vector2 maxSize)
	{
		this.layoutMaxSize = maxSize;
		this.layoutMaxPosition = position;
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

		this.layoutSize.X = MathF.Max(this.layoutSize.X, this.MinWidth);
		this.layoutSize.Y = MathF.Max(this.layoutSize.Y, this.MinHeight);

		this.layoutDesiredSize = this.GetDesiredSize(this.layoutSize);

		if (this.Width.IsExpand)
			this.layoutDesiredSize.X = this.layoutSize.X;

		if (this.Height.IsExpand)
			this.layoutDesiredSize.Y = this.layoutSize.Y;

		this.layoutSize = this.layoutDesiredSize;

		Vector2 delta = this.layoutMaxSize - this.layoutSize;

		if (this.Width.IsShrink)
		{
			if (this.HorizontalAlignment == HorizontalAlignments.Center)
			{
				this.layoutPosition.X += delta.X / 2;
			}
			else if (this.HorizontalAlignment == HorizontalAlignments.Right)
			{
				this.layoutPosition.X += delta.X;
			}
		}

		if (this.Height.IsShrink)
		{
			if (this.VerticalAlignment == VerticalAlignments.Center)
			{
				this.layoutPosition.Y += delta.Y / 2;
			}
			else if (this.VerticalAlignment == VerticalAlignments.Bottom)
			{
				this.layoutPosition.Y += delta.Y;
			}
		}
	}

	public virtual Vector2 GetDesiredSize(Vector2 layoutSize)
	{
		Vector2 size = layoutSize;
		if (this.Width.IsValue)
			size.X = this.Width.Value;

		if (this.Height.IsValue)
			size.Y = this.Height.Value;

		return size;
	}
}
