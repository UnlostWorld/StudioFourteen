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
using System.Collections;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Numerics;
using System.Xml;
using CommunityToolkit.Mvvm.ComponentModel;
using global::Dalamud.Bindings.ImGui;

public partial class List : Stack
{
	private readonly List<ListItem> listItems = new();

	private readonly float scrollDrag = 1.25f;
	private readonly float scrollIntensity = 128;
	private readonly float scrollMaxInertia = 128;
	private readonly float scrollMaxPerFrame = 16;
	private float scrollInertia = 0.0f;

	public List()
	{
		this.ClipToBounds = true;
		this.Direction = Directions.Vertical;
	}

	[ObservableProperty] public partial IList? Items { get; set; }
	[ObservableProperty] public partial string? ItemTemplate { get; set; }

	public float InternalHeight { get; private set; }
	public float ExternalHeight => this.LayoutSize.Y;

	public float Scroll
	{
		get
		{
			return this.ChildOffset.Y - (this.ListIndexOffset * (this.LayoutChildMaxSize.Y + this.Spacing));
		}

		set
		{
			this.ListIndexOffset = -(int)(value / (this.LayoutChildMaxSize.Y + this.Spacing));
			Vector2 offset = this.ChildOffset;
			offset.Y = value + (this.ListIndexOffset * (this.LayoutChildMaxSize.Y + this.Spacing));
			this.ChildOffset = offset;
		}
	}

	[ObservableProperty] private partial int ListIndexOffset { get; set; } = 0;

	public override void Parse(XmlElement element)
	{
		base.Parse(element);

		for (int i = 0; i < 20; i++)
		{
			ListItem item = new();
			item.Template = this.ItemTemplate;
			this.listItems.Add(item);
			this.AddChild(item);
		}
	}

	public override void Layout(Vector2 position, Vector2 maxSize)
	{
		base.Layout(position, maxSize);

		if (this.Items != null)
		{
			this.InternalHeight = this.Items.Count * this.LayoutChildMaxSize.Y;
		}
		else
		{
			this.InternalHeight = maxSize.Y;
		}
	}

	public override void Draw(DrawContext context)
	{
		base.Draw(context);

		Vector2 mousePos = ImGui.GetMousePos();
		if (mousePos.X > this.LayoutPosition.X
			&& mousePos.X < this.LayoutPosition.X + this.LayoutSize.X
			&& mousePos.Y > this.LayoutPosition.Y
			&& mousePos.Y < this.LayoutPosition.Y + this.LayoutSize.Y)
		{
			// mouse is over
			this.scrollInertia += ImGui.GetIO().MouseWheel * this.scrollIntensity;
			this.scrollInertia = MathF.Min(this.scrollInertia, this.scrollMaxInertia);
		}

		if (MathF.Abs(this.scrollInertia) > 0)
		{
			this.scrollInertia = this.scrollInertia / this.scrollDrag;
			float step = 0;

			if (this.scrollInertia > 0)
			{
				step = MathF.Min(this.scrollInertia, this.scrollMaxPerFrame);
			}
			else
			{
				step = MathF.Max(this.scrollInertia, -this.scrollMaxPerFrame);
			}

			float newScroll = this.Scroll + step;
			newScroll = MathF.Min(newScroll, 0);
			newScroll = MathF.Max(newScroll, -(this.InternalHeight - this.ExternalHeight));
			this.Scroll = newScroll;
		}
	}

	partial void OnItemsChanged(IList? oldValue, IList? newValue)
	{
		if (oldValue is INotifyCollectionChanged oldNotifyCollection)
		{
			oldNotifyCollection.CollectionChanged -= this.OnItemsCollectionChanged;
		}

		if (newValue is INotifyCollectionChanged newNotifyCollection)
		{
			newNotifyCollection.CollectionChanged += this.OnItemsCollectionChanged;
		}

		this.Populate();
	}

	partial void OnItemTemplateChanged(string? value)
	{
		foreach(ListItem item in this.listItems)
		{
			item.Template = value;
		}
	}

	private void OnItemsCollectionChanged(object? sender, NotifyCollectionChangedEventArgs e)
	{
		this.Populate();
	}

	private void Populate()
	{
		if (this.Items == null)
			return;

		for(int i = 0; i < this.listItems.Count; i++)
		{
			ListItem item = this.listItems[i];

			int itemIndex = i + this.ListIndexOffset;
			if (itemIndex >= 0 && itemIndex < this.Items.Count)
			{
				item.Visibility = Visibilities.Visible;
				item.DataContext = this.Items[itemIndex];
			}
			else
			{
				item.Visibility = Visibilities.Collapsed;
				item.DataContext = null;
			}
		}
	}

	partial void OnListIndexOffsetChanged(int oldValue, int newValue)
	{
		Populate();
	}
}

public partial class ListItem : ContentElement
{
	public ListItem()
	{
		this.Height = Size.Shrink;
	}
}