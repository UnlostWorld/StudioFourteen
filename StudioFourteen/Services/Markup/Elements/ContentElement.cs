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

public class ContentElement : ElementBase
{
	public Margin Padding { get; set; }
	public ElementBase? Content { get; set; }

	public override void Parse(XmlElement element)
	{
		base.Parse(element);

		if (element.FirstChild != null)
		{
			if (this.Content != null)
				throw new Exception($"More than one content element defined on control: {element.Name}");

			if (element.FirstChild is XmlElement childElement)
			{
				this.Content = Studio.Markup.Parse(childElement);
			}
		}
	}

	public override void Layout(Vector2 position, Vector2 maxSize)
	{
		base.Layout(position, maxSize);

		if (this.Content != null)
		{
			Vector2 childPosition = new(
				position.X + this.Padding.Left,
				position.Y + this.Padding.Top);

			Vector2 childMaxSize = new(
				maxSize.X - (this.Padding.Left + this.Padding.Right),
				maxSize.Y - (this.Padding.Top + this.Padding.Bottom));

			this.Content.Layout(childPosition, childMaxSize);
		}
	}

	public override void Draw(DrawContext context)
	{
		base.Draw(context);

		if (this.Content != null)
		{
			this.Content.Draw(context);
		}
	}
}
