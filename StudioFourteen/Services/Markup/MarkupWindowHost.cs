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
using StudioFourteen.Services.Content;

public class MarkupWindowHost : WindowHost
{
	private readonly XmlContentReference contentReference;

	public MarkupWindowHost(string path)
		: base(path)
	{
		this.contentReference = new(path);
		this.contentReference.Reloaded += this.ReloadMarkup;
		this.ReloadMarkup();
	}

	public override void Dispose()
	{
		this.contentReference.Dispose();
	}

	public void ReloadMarkup()
	{
		this.WindowName = this.contentReference.Path;

		try
		{
			XmlDocument doc = this.contentReference.Get();
			Window? wnd = Studio.Markup.Get<Window>(doc);

			if (wnd == null)
				throw new Exception($"Could not find window element in window ui file: {this.contentReference.Path}");

			this.SetWindow(wnd);
		}
		catch(Exception ex)
		{
			Studio.Log.Error(ex, "Failed to load window");
			return;
		}
	}
}