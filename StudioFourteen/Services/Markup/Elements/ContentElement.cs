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
	private UiElement? templateInstance;

	public Margin Padding { get; set; }

	public UiElement? Content
	{
		get => this.content;
		set
		{
			if (this.content != null)
			{
				this.innerPresenter?.Content = null;
				this.DisposeChild(this.content);
				this.content = null;
			}

			this.content = value;

			if (this.content != null)
			{
				if (this.innerPresenter != null)
				{
					this.innerPresenter.Content = value;
				}
				else
				{
					this.AddChild(this.content);
				}
			}
		}
	}

	public LayoutElementBase? Child => this.templateInstance ?? this.GetChild<LayoutElementBase>();

	public override void Parse(XmlElement element)
	{
		base.Parse(element);

		if (this.Content == null)
		{
			this.content = this.GetChild<UiElement>();
		}
	}

	public override Vector2 GetDesiredSize(Vector2 layoutSize)
	{
		if (this.Child != null)
		{
			Vector2 size = this.Child.GetDesiredSize(layoutSize);

			if (this.Width.IsValue)
				size.X = this.Width.Value;

			if (this.Height.IsValue)
				size.Y = this.Height.Value;

			return size;
		}

		return base.GetDesiredSize(layoutSize);
	}

	public override void Layout(Vector2 position, Vector2 maxSize)
	{
		base.Layout(position, maxSize);

		if (this.Child != null)
		{
			Vector2 childPosition = this.LayoutPosition + this.Padding.TL;
			Vector2 childMaxSize = this.LayoutSize - this.Padding.HV;

			this.Child.Layout(childPosition, childMaxSize);

			/*if (this.Height.IsShrink)
				this.layoutSize.Y = child.LayoutSize.Y + this.Padding.Vertical;

			if (this.Width.IsShrink)
				this.layoutSize.X = child.LayoutSize.X + this.Padding.Horizontal;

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

				child.Layout(childPosition, childMaxSize);
			}*/
		}
	}

	protected void SetState(string state, bool enabled)
	{
		this.states[state] = enabled;

		if (this.templateInstance == null)
			return;

		if (!this.stateSetters.ContainsKey(state))
			return;

		foreach(Setter setter in this.stateSetters[state])
		{
			if (enabled)
			{
				setter.Apply(this.templateInstance);
			}
			else
			{
				setter.Revert(this.templateInstance);
			}
		}
	}

	protected override void OnApplyTemplate(Template template)
	{
		base.OnApplyTemplate(template);

		if (this.templateInstance != null)
			this.DisposeChild(this.templateInstance);

		UiElement? uiTemplate = template.GetChild<UiElement>();
		if (uiTemplate == null)
			throw new Exception("No UI Element in template for content element");

		this.templateInstance = uiTemplate.Duplicate() as UiElement;

		if (this.templateInstance == null)
			throw new Exception("Failed to duplicate ui template element");

		////if (this.Content != null)
		////	this.DisposeChild(this.Content);

		this.innerPresenter = this.templateInstance.GetDescendant<ContentPresenter>();
		this.AddChild(this.templateInstance);

		if (this.Content == null)
			return;

		if (this.innerPresenter != null)
			this.innerPresenter.Content = this.Content;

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
				setter.Apply(this.templateInstance);
			}
		}
	}
}
