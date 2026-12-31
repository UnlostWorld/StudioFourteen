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
using System.Collections.Generic;
using System.Numerics;
using System.Xml;

public abstract class ContentElement : UiElement
{
	protected ContentPresenter? innerPresenter;

	private readonly Dictionary<string, bool> states = new();
	private readonly Dictionary<string, List<Setter>> stateSetters = new();

	private UiElement? content;

	public Margin Padding { get; set; }

	public UiElement? Content
	{
		get => this.content;
		set
		{
			if (this.content != null)
			{
				this.RemoveChild(this.content);
				this.content.Dispose();
				this.content = null;
			}

			this.content = value;

			if (this.content != null)
			{
				this.AddChild(this.content);
			}
		}
	}

	public override void Parse(XmlElement element)
	{
		base.Parse(element);

		if (this.Content == null)
		{
			this.content = this.GetChild<UiElement>();
		}
	}

	public override void Layout(Vector2 position, Vector2 maxSize)
	{
		base.Layout(position, maxSize);

		if (this.Visibility == Visibilities.Collapsed)
			return;

		if (this.Content != null)
		{
			Vector2 childPosition = new(
				this.LayoutPosition.X + this.Padding.Left,
				this.LayoutPosition.Y + this.Padding.Top);

			Vector2 childMaxSize = new(
				this.LayoutSize.X - (this.Padding.Left + this.Padding.Right),
				this.LayoutSize.Y - (this.Padding.Top + this.Padding.Bottom));

			this.Content.Layout(childPosition, childMaxSize);

			if (this.Height.IsShrink)
				this.layoutSize.Y = this.Content.LayoutSize.Y;

			if (this.Width.IsShrink)
				this.layoutSize.X = this.Content.LayoutSize.X;

			// If we shrunk, re-layout children so that any alignments can update
			// to the new boundaries.
			if (this.Height.IsShrink || this.Width.IsShrink)
			{
				childPosition = new(
					this.LayoutPosition.X + this.Padding.Left,
					this.LayoutPosition.Y + this.Padding.Top);

				childMaxSize = new(
					this.LayoutSize.X - (this.Padding.Left + this.Padding.Right),
					this.LayoutSize.Y - (this.Padding.Top + this.Padding.Bottom));

				this.Content.Layout(childPosition, childMaxSize);
			}
		}
	}

	public override void Draw(DrawContext context)
	{
		base.Draw(context);

		if (this.Visibility == Visibilities.Hidden)
			return;

		if (this.Content != null)
		{
			this.Content.Draw(context);
		}
	}

	protected void SetState(string state, bool enabled)
	{
		this.states[state] = enabled;

		if (this.Content == null)
			return;

		if (!this.stateSetters.ContainsKey(state))
			return;

		foreach(Setter setter in this.stateSetters[state])
		{
			if (enabled)
			{
				setter.Apply(this.Content);
			}
			else
			{
				setter.Revert(this.Content);
			}
		}
	}

	protected override void OnApplyTemplate(Template template)
	{
		base.OnApplyTemplate(template);

		UiElement? oldContent;
		if (this.innerPresenter != null)
		{
			oldContent = this.innerPresenter.Content;
			this.content = oldContent;
			this.innerPresenter.content = null;

			foreach(ElementBase el in this.Children)
			{
				el.Parent = null;
				el.Dispose();
			}

			this.Children.Clear();
		}

		UiElement? uiTemplate = template.GetChild<UiElement>();
		UiElement? uiTemplateInstance = uiTemplate?.Duplicate() as UiElement;

		if (uiTemplateInstance == null)
			throw new Exception("Failed to apply template to content element");

		oldContent = this.content;
		this.content = null;

		if (oldContent != null)
			this.Children.Remove(oldContent);

		this.Content = uiTemplateInstance;

		this.innerPresenter = this.Content.GetDescendant<ContentPresenter>();
		if (this.innerPresenter != null && oldContent != null)
			this.innerPresenter.Content = oldContent;

		List<Setter> setters = template.GetChildren<Setter>();

		foreach(Setter setter in setters)
		{
			if (setter.Condition == null)
				continue;

			if (!this.stateSetters.ContainsKey(setter.Condition))
				this.stateSetters.Add(setter.Condition, new List<Setter>());

			this.stateSetters[setter.Condition].Add(setter);

			if (this.states.TryGetValue(setter.Condition, out bool value) && value == true)
			{
				setter.Apply(this.Content);
			}
		}
	}
}
