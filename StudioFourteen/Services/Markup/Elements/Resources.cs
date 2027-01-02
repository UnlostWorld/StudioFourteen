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
using System.Xml;
using StudioFourteen.Services.Content;

public class Resources : ElementBase
{
	private readonly Dictionary<string, Resource> resourceLookup = new();
	private XmlContentReference? contentReference;
	private Resources? contentResources;

	public string? Source { get; set; }

	public int LoadedResourceCount => this.resourceLookup.Count;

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

	public Resource? FindResource(string name)
	{
		if (this.resourceLookup.TryGetValue(name, out Resource? value) && value != null)
			return value;

		ElementBase? element = this.FindResourceElement(name);
		if (element != null)
		{
			Resource resource = new(this, name, element);
			this.resourceLookup.Add(name, resource);
			return resource;
		}

		return null;
	}

	public ElementBase? FindResourceElement(string name)
	{
		ElementBase? element = this.GetChild(name);
		if (element != null)
			return element;

		foreach(ElementBase child in this.Children)
		{
			if (child is Resources resourceChild)
			{
				element = resourceChild.FindResourceElement(name);
				if (element != null)
					return element;
			}
		}

		element = this.contentResources?.FindResourceElement(name);
		if (element != null)
			return element;

		return null;
	}

	private void OnSourceLoaded()
	{
		if (this.contentReference == null)
			return;

		bool isReload = this.contentResources != null;

		if (this.contentResources != null)
		{
			this.DisposeChild(this.contentResources);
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

		this.ReloadResources(this);
	}

	private void ReloadResources(Resources source)
	{
		foreach((string name, Resource resource) in this.resourceLookup)
		{
			resource.Resolve();
		}

		if (this.Parent is Resources parentResources)
		{
			parentResources.ReloadResources(source);
		}
	}
}

public class Resource
{
	public string Name;
	public Resources Origin;
	public ElementBase Value;

	public Resource(Resources origin, string name, ElementBase value)
	{
		this.Origin = origin;
		this.Name = name;
		this.Value = value;
	}

	public delegate void ResourceEvent(Resource sender);

	public event ResourceEvent? Changed;

	public void Resolve()
	{
		ElementBase? newValue = this.Origin.FindResourceElement(this.Name);
		if (newValue != null && newValue != this.Value)
		{
			this.Value = newValue;
			this.Changed?.Invoke(this);
		}
	}
}