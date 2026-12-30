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

public class Resources : ElementBase
{
	private XmlContentReference? contentReference;
	private Resources? contentResources;

	public string? Source { get; set; }

	public override void Parse(XmlElement element)
	{
		base.Parse(element);

		if (!string.IsNullOrEmpty(this.Source))
		{
			if (string.IsNullOrEmpty(this.Name))
				this.Name = this.Source;

			this.contentReference?.Dispose();
			this.contentReference?.Reloaded -= this.OnSourceLoaded;

			this.contentReference = new(this.Source);
			this.contentReference.Reloaded += this.OnSourceLoaded;
			this.OnSourceLoaded();
		}
	}

	/// <summary>
	/// Look for a resource in this resource collection. if the resource is not found,
	/// look in any child resource collections.
	/// </summary>
	/// <param name="name">the name of the resource to find.</param>
	/// <returns>the resource, or null.</returns>
	public ElementBase? FindResource(string name)
	{
		// TODO: we should look at flattening the resources up to a dictionary
		// for performance.
		ElementBase? result = this.GetChild(name);
		if (result != null)
				return result;

		foreach(ElementBase child in this.Children)
		{
			if (child is Resources resourceChild)
			{
				result = resourceChild.FindResource(name);
				if (result != null)
					return result;
			}
		}

		result = this.contentResources?.FindResource(name);
		if (result != null)
			return result;

		return null;
	}

	private void OnSourceLoaded()
	{
		if (this.contentReference == null)
			return;

		bool isReload = this.contentResources != null;

		if (this.contentResources != null)
		{
			this.RemoveChild(this.contentResources);
			this.contentResources.Dispose();
		}

		XmlDocument? doc = this.contentReference.Get();
		if (doc == null)
			throw new Exception($"Invalid resource source: {this.Source}");

		this.contentResources = Studio.Markup.Get<Resources>(doc);
		if (this.contentResources == null)
			throw new Exception($"Invalid resource source: {this.Source}");

		if (this.contentResources != null)
		{
			this.contentResources.Name = this.Source;
			this.AddChild(this.contentResources);
		}

		if (isReload)
		{
			ElementBase? el = this;
			while(el != null)
			{
				el = el.Parent;

				if (el is Window wnd)
				{
					wnd.Host?.ReloadMarkup();
				}
			}
		}
	}
}