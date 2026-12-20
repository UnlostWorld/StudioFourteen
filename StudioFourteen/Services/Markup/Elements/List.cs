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
using CommunityToolkit.Mvvm.ComponentModel;
using StudioFourteen.Services.Markup.Shapes;

public partial class List : Stack
{
	[ObservableProperty] public partial IEnumerable? Items { get; set; }

	public string? ItemTemplate { get; set; }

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
		// TODO: Virtualization.
		if (this.Items == null)
			return;

		foreach(object obj in this.Items)
		{
			ListItem item = new ListItem();
			item.Template = this.ItemTemplate;
			item.Value = obj;
			item.Parent = this;
			this.Children.Add(item);
			item.Content = new Rectangle();
			item.Initialize();
		}
	}
}

public partial class ListItem : ContentElement
{
	[ObservableProperty] public partial object? Value { get; set; }

	protected override void OnApplyTemplate(Template template)
	{
		base.OnApplyTemplate(template);
	}
}