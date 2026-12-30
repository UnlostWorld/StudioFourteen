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

namespace StudioFourteen.Services.Markup.Controls;

using System.Collections.Generic;
using System.Numerics;
using System.Xml;
using StudioFourteen.Services.Markup.Motion;
using StudioFourteen.Services.Markup.Motion.Easing;

public class Selector : ControlBase
{
	private SelectorThumb? thumb;

	public float Spacing { get; set; } = 0;
	public float AnimationDuration { get; set; } = 0.25f;

	protected override string? DefaultTemplate => "Selector";

	public override void Parse(XmlElement element)
	{
		base.Parse(element);

		SelectorTrack track = new();
		List<UiElement> els = this.GetChildren<UiElement>();
		foreach(UiElement el in els)
		{
			this.RemoveChild(el);
			SelectorItem item = new(this);
			item.Content = el;
			track.AddChild(item);
		}

		this.Content = track;
	}

	public void Select(SelectorItem el)
	{
		if (this.thumb != null)
		{
			this.thumb.Highlight(el);
			this.thumb.Visibility = Visibilities.Visible;
		}
	}

	protected override void OnApplyTemplate(Template template)
	{
		base.OnApplyTemplate(template);

		this.thumb = this.FindChild<SelectorThumb>();

		if (this.thumb != null)
		{
			this.thumb.AnimationDuration = this.AnimationDuration;
			this.thumb.Visibility = Visibilities.Collapsed;
		}
	}
}

public class SelectorThumb : ContentElement
{
	private readonly FloatAnimation leftAnimation;
	private readonly FloatAnimation rightAnimation;

	private SelectorItem? highlightingItem;

	public SelectorThumb()
	{
		this.leftAnimation = this.CreateAnimation<FloatAnimation>(nameof(SelectorThumb.DesiredLeft));
		this.leftAnimation.Easing = new SineEaseIn();
		this.rightAnimation = this.CreateAnimation<FloatAnimation>(nameof(SelectorThumb.DesiredRight));
		this.rightAnimation.Easing = new SineEaseOut();
	}

	public float AnimationDuration { get; set; }
	public float DesiredLeft { get; set; }
	public float DesiredRight { get; set; }

	public void Highlight(SelectorItem item)
	{
		this.highlightingItem = item;

		this.leftAnimation.From = this.LayoutPosition.X;
		this.leftAnimation.To = this.highlightingItem.LayoutPosition.X;
		this.leftAnimation.Duration = this.AnimationDuration;
		this.leftAnimation.Begin();

		this.rightAnimation.From = this.LayoutPosition.X + this.layoutSize.X;
		this.rightAnimation.To = this.highlightingItem.LayoutPosition.X + this.highlightingItem.LayoutSize.X;
		this.rightAnimation.Duration = this.AnimationDuration;
		this.rightAnimation.Begin();

		if (this.layoutPosition.X < this.highlightingItem.LayoutPosition.X)
		{
			this.leftAnimation.Easing = new SineEaseIn();
			this.rightAnimation.Easing = new SineEaseOut();
		}
		else
		{
			this.leftAnimation.Easing = new SineEaseOut();
			this.rightAnimation.Easing = new SineEaseIn();
		}
	}

	public override void Layout(Vector2 position, Vector2 maxSize)
	{
		if (this.highlightingItem != null)
		{
			position.X = this.DesiredLeft;
			position.Y = this.highlightingItem.LayoutPosition.Y;
			maxSize.X = this.DesiredRight - this.DesiredLeft;
			maxSize.Y = this.highlightingItem.LayoutSize.Y;
		}

		base.Layout(position, maxSize);
	}
}

public class SelectorTrack : UiElement
{
	public override void Layout(Vector2 position, Vector2 maxSize)
	{
		base.Layout(position, maxSize);

		Vector2 childPosition = this.LayoutPosition + this.Margin.TL;
		Vector2 childMaxSize = this.LayoutSize - this.Margin.HV;

		childMaxSize.X = (this.LayoutSize.X - this.Margin.Horizontal) / this.Children.Count;

		foreach(ElementBase element in this.Children)
		{
			if (element is UiElement uiElement)
			{
				uiElement.Layout(childPosition, childMaxSize);
				childPosition.X += childMaxSize.X;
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

public class SelectorItem(Selector selector) : Button
{
	protected override string? DefaultTemplate => "SelectorItem";

	protected override void OnClicked()
	{
		selector.Select(this);
	}
}