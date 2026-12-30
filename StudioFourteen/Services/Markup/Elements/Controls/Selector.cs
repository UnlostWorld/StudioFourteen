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

public class Selector : ControlBase
{
	public float Spacing { get; set; } = 0;

	protected override string? DefaultTemplate => "Selector";

	public override void Parse(XmlElement element)
	{
		base.Parse(element);

		SelectorTrack track = new();
		List<UiElement> els = this.GetChildren<UiElement>();
		foreach(UiElement el in els)
		{
			this.RemoveChild(el);
			SelectorItem item = new();
			item.Content = el;
			track.AddChild(item);
		}

		this.Content = track;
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

public class SelectorItem : ToggleButton
{
	protected override string? DefaultTemplate => "SelectorItem";
}