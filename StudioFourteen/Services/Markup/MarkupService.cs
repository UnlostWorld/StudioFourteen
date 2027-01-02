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
using StudioFourteen.Services.Markup.ValueConverters;
using StudioFourteen.Services.Markup.ValueParsers;
using StudioFourteen.Utilities;

public class MarkupService : IService
{
	private readonly global::Dalamud.Interface.Windowing.WindowSystem windowSystem = new("StudioFourteenMarkupService");
	private readonly MarkupInspector debugWindow = new();

	private readonly List<ParserBase> valueParsers;
	private readonly List<ValueConverter> valueConverters;
	private readonly Dictionary<Type, ParserBase?> parserLookup = new();
	private readonly Dictionary<string, Type> elementLookup = new();

	public MarkupService()
	{
		Studio.Tick.Add(Tick.TickChannels.Ui, this.OnUiTick);

		this.debugWindow = new();
		this.debugWindow.IsOpen = true;
		this.windowSystem.AddWindow(this.debugWindow);

		List<Type> elementTypes = Types.GetAllTypes<ElementBase>();
		foreach(Type elementType in elementTypes)
		{
			this.elementLookup.Add(elementType.Name, elementType);
		}

		this.valueParsers = Types.CreateInstancesOfAllTypes<ParserBase>();
		this.valueConverters = Types.CreateInstancesOfAllTypes<ValueConverter>();
	}

	public ElementBase Parse(XmlElement xmlElement, ElementBase? parent = null)
	{
		this.elementLookup.TryGetValue(xmlElement.Name, out Type? elementType);
		if (elementType == null)
			throw new Exception($"Unrecognized element type: {xmlElement.Name}");

		ElementBase? element = Activator.CreateInstance(elementType) as ElementBase;
		if (element == null)
			throw new Exception($"Failed to create element type: {xmlElement.Name}");

		element.Parent = parent;
		element.Parse(xmlElement);
		return element;
	}

	public object? Parse(string value, Type targetType)
	{
		ParserBase? parser = this.GetParser(targetType);
		if (parser == null)
			throw new Exception($"No parser found to handle value type: {targetType}");

		return parser.Parse(value, targetType);
	}

	public T? Get<T>(XmlDocument document)
	{
		foreach(object? node in document.ChildNodes)
		{
			if (node is XmlElement element)
			{
				ElementBase el = this.Parse(element);
				if (el is T tEl)
				{
					return tEl;
				}
			}
		}

		return default;
	}

	public void Dispose()
	{
		Studio.Tick.Add(Tick.TickChannels.Ui, this.OnUiTick);
	}

	public ValueConverter? GetConverter(Type from, Type to)
	{
		foreach(ValueConverter converter in this.valueConverters)
		{
			if (converter.CanConvert(from, to))
			{
				return converter;
			}
		}

		return null;
	}

	private void OnUiTick()
	{
		this.windowSystem.Draw();
	}

	private ParserBase? GetParser(Type targetType)
	{
		lock(this.parserLookup)
		{
			if (this.parserLookup.TryGetValue(targetType, out ParserBase? parser))
				return parser;

			foreach (ParserBase otherParser in this.valueParsers)
			{
				if (otherParser.CanParse(targetType))
				{
					this.parserLookup.Add(targetType, otherParser);
					return otherParser;
				}
			}

			this.parserLookup.Add(targetType, null);
		}

		return null;
	}
}