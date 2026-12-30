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
using System.Xml;
using CommunityToolkit.Mvvm.ComponentModel;
using StudioFourteen.Services.Content;

public partial class Include : ContentElement
{
	private XmlContentReference? contentReference;

	[ObservableProperty] public partial string? Source { get; set; }

	protected virtual void OnSourceLoaded()
	{
		if (this.contentReference == null)
			return;

		this.Content?.Dispose();

		XmlDocument? doc = this.contentReference.Get();
		if (doc == null)
			throw new Exception($"Invalid resource source: {this.Source}");

		this.Content = Studio.Markup.Get<UiElement>(doc);
		if (this.Content == null)
			throw new Exception($"Invalid resource source: {this.Source}");

		this.Content.Parent = this;
		this.Content.Initialize();
	}

	partial void OnSourceChanged(string? value)
	{
		this.contentReference?.Dispose();
		this.contentReference?.Reloaded -= this.OnSourceLoaded;
		this.contentReference = null;

		if (!string.IsNullOrEmpty(this.Source))
		{
			this.contentReference = new(this.Source);
			this.contentReference.Reloaded += this.OnSourceLoaded;
			this.OnSourceLoaded();
		}
	}
}