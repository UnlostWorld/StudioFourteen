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
using System.Xml;
using CommunityToolkit.Mvvm.ComponentModel;
using StudioFourteen.Services.Markup.Motion;
using StudioFourteen.Services.Markup.Motion.Easing;

public partial class Pages : UiElement
{
	private readonly FloatAnimation oldPageAnimation;
	private readonly FloatAnimation newPageAnimation;
	private UiElement? oldPage = null;
	private UiElement? newPage = null;

	public Pages()
	{
		this.oldPageAnimation = this.CreateAnimation<FloatAnimation>(nameof(Pages.OldPageXOffset));
		this.oldPageAnimation.Easing = new SineEaseInOut();
		this.oldPageAnimation.AnimationComplete += this.OnAnimationComplete;
		this.newPageAnimation = this.CreateAnimation<FloatAnimation>(nameof(Pages.NewPageXOffset));
		this.newPageAnimation.Easing = new SineEaseInOut();
		this.newPageAnimation.AnimationComplete += this.OnAnimationComplete;
	}

	[ObservableProperty] public partial int PageIndex { get; set; } = 0;
	[ObservableProperty] public partial Margin Padding { get; set; }
	[ObservableProperty] public partial float AnimationDuration { get; set; } = 0.25f;

	public float OldPageXOffset { get; set; }
	public float NewPageXOffset { get; set; }

	public override void Parse(XmlElement element)
	{
		base.Parse(element);

		for (int i = 0; i < this.Children.Count; i++)
		{
			if (this.Children[i] is UiElement uiChild)
			{
				uiChild.Visibility = i == this.PageIndex ? Visibilities.Visible : Visibilities.Hidden;
			}
		}
	}

	public override void Layout(Vector2 position, Vector2 maxSize)
	{
		base.Layout(position, maxSize);

		if (this.Visibility == Visibilities.Collapsed)
			return;

		Vector2 childMaxSize = new(
			this.LayoutSize.X - (this.Padding.Left + this.Padding.Right),
			this.LayoutSize.Y - (this.Padding.Top + this.Padding.Bottom));

		foreach(ElementBase element in this.Children)
		{
			Vector2 childPosition = new(
				this.LayoutPosition.X + this.Padding.Left,
				this.LayoutPosition.Y + this.Padding.Top);

			if (element is UiElement uiElement)
			{
				if (uiElement == this.oldPage)
				{
					childPosition.X += this.OldPageXOffset;

					if (this.oldPageAnimation.IsComplete)
					{
						uiElement.Visibility = Visibilities.Hidden;
					}
				}
				else if (uiElement == this.newPage)
				{
					childPosition.X += this.NewPageXOffset;
				}

				uiElement.Layout(childPosition, childMaxSize);
			}
		}
	}

	public override void Draw(DrawContext context)
	{
		base.Draw(context);

		if (this.Visibility != Visibilities.Visible)
			return;

		foreach(ElementBase element in this.Children)
		{
			if (element is UiElement uiElement)
			{
				uiElement.Draw(context);
			}
		}
	}

	partial void OnPageIndexChanged(int oldValue, int newValue)
	{
		this.newPage = null;
		this.oldPage = null;

		if (oldValue >= 0 && oldValue < this.Children.Count)
			this.oldPage = this.Children[oldValue] as UiElement;

		if (newValue >= 0 && newValue < this.Children.Count)
			this.newPage = this.Children[newValue] as UiElement;

		if (this.oldPage == this.newPage)
			return;

		float width = this.LayoutSize.X + 50;

		if (this.oldPage != null)
		{
			this.oldPageAnimation.From = 0;
			this.oldPageAnimation.To = oldValue < newValue ? -width : width;
					this.oldPageAnimation.Duration = this.AnimationDuration;
			this.oldPageAnimation.Begin();
			this.ClipToBounds = true;
		}

		if (this.newPage != null)
		{
			this.newPageAnimation.From = oldValue > newValue ? -width : width;
			this.newPageAnimation.To = 0;
			this.newPageAnimation.Duration = this.AnimationDuration;
			this.newPageAnimation.Begin();
			this.ClipToBounds = true;

			this.newPage.Visibility = Visibilities.Visible;
		}
	}

	private void OnAnimationComplete(AnimationBase sender)
	{
		this.ClipToBounds = false;
	}
}