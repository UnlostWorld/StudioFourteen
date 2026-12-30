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
using System.Collections.Specialized;
using System.Numerics;
using CommunityToolkit.Mvvm.ComponentModel;

public partial class List : Stack
{
	[ObservableProperty] public partial IEnumerable? Items { get; set; }

	public string? ItemTemplate { get; set; }
	public Size ItemWidth { get; set; } = Size.Expand;
	public Size ItemHeight { get; set; } = Size.Expand;

	partial void OnItemsChanged(IEnumerable? oldValue, IEnumerable? newValue)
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

	private void OnItemsCollectionChanged(object? sender, NotifyCollectionChangedEventArgs e)
	{
		this.Populate();
	}

	private void Populate()
	{
		if (this.Items == null)
			return;

		if (this.Children.Count > 0)
		{
			for (int i = this.Children.Count - 1; i >= 0; i--)
			{
				this.RemoveChild(this.Children[i]);
			}
		}

		foreach(object obj in this.Items)
		{
			// TODO: Virtualization.
			if (this.Children.Count < 20)
			{
				ListItem item = new ListItem();
				item.Height = this.ItemHeight;
				item.Width = this.ItemWidth;
				item.Template = this.ItemTemplate;
				item.DataContext = obj;
				this.AddChild(item);
			}
		}
	}
}

public partial class ListItem : ContentElement
{
}