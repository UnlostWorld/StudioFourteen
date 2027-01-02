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

namespace StudioFourteen.Interface.Library;

using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using StudioFourteen.Interface.Library.Filters;
using StudioFourteen.Services.Library;
using StudioFourteen.Services.Library.Results;
using StudioFourteen.Services.Markup;
using StudioFourteen.Services.Markup.Controls;
using StudioFourteen.Services.Tick;

public partial class LibraryInspector : ControlBase
{
	private readonly DelayedFunction search;
	private readonly List<LibraryEntryBase> entries = new();
	private List<FilterBase> filters = new();

	public LibraryInspector()
	{
		this.search = new(this.SearchAsyncSafe, 250);
	}

	[ObservableProperty] public partial LibraryEntryBase? Value { get; set; }
	[ObservableProperty] public partial FastObservableCollection<LibraryEntryBase> Entries { get; set; } = new();

	protected override string? DefaultTemplate => "LibraryInspector";

	public override void Initialize(ElementBase? parent)
	{
		base.Initialize(parent);
		this.Search();

		foreach(FilterBase filter in this.filters)
		{
			filter.FilterChanged -= this.OnFilterChanged;
		}

		this.filters = this.GetDescendants<FilterBase>();

		foreach(FilterBase filter in this.filters)
		{
			filter.FilterChanged += this.OnFilterChanged;
		}
	}

	public void Search()
	{
		this.search.Invoke();
	}

	private async Task SearchAsyncSafe()
	{
		try
		{
			await this.SearchAsync();
		}
		catch (Exception ex)
		{
			Studio.Log.Error(ex, "Error searching library");
		}
	}

	private async Task SearchAsync()
	{
		await TickService.UiTick();

		Stopwatch sw = new();
		sw.Start();

		LibraryEntryBase? current = this.Value;
		foreach (FilterBase filter in this.filters)
		{
			filter.Freeze();
		}

		GroupResult group = new(Studio.Library.Root);

		// Run the filtering in another thread.
		await Task.Run(() =>
		{
			group.FilterEntries(this.filters);
			IEnumerable<Result>? results = group.Get(true);

			if (results == null)
				return;

			this.entries.Clear();
			foreach (Result result in results)
			{
				this.entries.Add(result.Entry);
			}
		});

		sw.Stop();
		Studio.Log.Information($"Search completed in {sw.ElapsedMilliseconds}ms. Found {this.entries.Count} results.");

		await TickService.UiTick();

		if (this.Entries == null)
			this.Entries = new();

		this.Entries.Replace(this.entries);

		this.Value = current;
	}

	private void OnFilterChanged(FilterBase sender)
	{
		this.Search();
	}
}