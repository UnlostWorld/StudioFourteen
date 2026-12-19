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

public class ContentElement : UiElement
{
	public Margin Padding { get; set; }
	public UiElement? Content { get; set; }

	public override void Parse(XmlElement element)
	{
		base.Parse(element);

		if (this.Content == null)
		{
			this.Content = this.GetChild<UiElement>();
		}
	}

	public override void Layout(Vector2 position, Vector2 maxSize)
	{
		base.Layout(position, maxSize);

		if (this.Content != null)
		{
			Vector2 childPosition = new(
				this.LayoutPosition.X + this.Padding.Left,
				this.LayoutPosition.Y + this.Padding.Top);

			Vector2 childMaxSize = new(
				this.LayoutSize.X - (this.Padding.Left + this.Padding.Right),
				this.LayoutSize.Y - (this.Padding.Top + this.Padding.Bottom));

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

	protected override void OnApplyTemplate(ElementBase template)
	{
		base.OnApplyTemplate(template);

		UiElement? uiTemplate = template.GetChild<UiElement>();
		UiElement? uiTemplateInstance = uiTemplate?.Duplicate() as UiElement;

		if (uiTemplateInstance == null)
			throw new Exception("Failed to apply template to content element");

		UiElement? oldContent = this.Content;

		this.Content = uiTemplateInstance;
		this.Content.Parent = this;

		ContentElement? presenter = this.Content.GetDescendant<ContentElement>();
		if (presenter == null)
			throw new Exception("Content element template missing a content presenter");

		presenter.Content = oldContent;
	}
}
