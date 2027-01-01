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
using StudioFourteen.Interface;
using StudioFourteen.Interface.Library;
using StudioFourteen.Services.Markup.Controls;
using StudioFourteen.Services.Markup.ValueConverters;
using StudioFourteen.Services.Markup.ValueParsers;

public class MarkupService : IService
{
	private readonly global::Dalamud.Interface.Windowing.WindowSystem windowSystem = new("StudioFourteenMarkupService");
	private readonly MarkupInspector debugWindow = new();

	private readonly List<Type> elements = new()
	{
		typeof(Blur),
		typeof(ContentPresenter),
		typeof(Controls.Button),
		typeof(Controls.NumberBox),
		typeof(Controls.QuaternionControl),
		typeof(Controls.Selector),
		typeof(Controls.SelectorItem),
		typeof(Controls.SelectorThumb),
		typeof(Controls.SelectorTrack),
		typeof(Controls.Stepper),
		typeof(Controls.TextBox),
		typeof(Controls.ToggleButton),
		typeof(Controls.TransformControl),
		typeof(Controls.Vector3Control),
		typeof(Grid),
		typeof(IconBlock),
		typeof(Image),
		typeof(Include),
		typeof(List),
		typeof(Pages),
		typeof(Resources),
		typeof(Setter),
		typeof(Shapes.Circle),
		typeof(Shapes.Rectangle),
		typeof(Stack),
		typeof(Template),
		typeof(Thumb),
		typeof(TextBlock),
		typeof(TextureImage),
		typeof(Window),

		typeof(Outliner),
		typeof(Inspector),
		typeof(InspectorLink),
		typeof(LibraryInspector),
	};

	private readonly List<ParserBase> valueParsers = new()
	{
		new BoolParser(),
		new CallbackParser(),
		new ColorParser(),
		new EnumParser(),
		new FloatParser(),
		new IntParser(),
		new MarginParser(),
		new SizeListParser(),
		new SizeParser(),
		new StringParser(),
		new UiElementParser(),
	};

	private readonly List<ValueConverter> valueConverters = new()
	{
		new IntToByteConverter(),
		new IntToShortConverter(),
		new IntToUShortConverter(),
	};

	private readonly Dictionary<Type, ParserBase?> parserLookup = new();
	private readonly Dictionary<string, Type> elementLookup = new();

	public MarkupService()
	{
		Studio.Tick.Add(Tick.TickChannels.Ui, this.OnUiTick);

		this.debugWindow = new();
		this.debugWindow.IsOpen = true;
		this.windowSystem.AddWindow(this.debugWindow);

		foreach(Type elementType in this.elements)
		{
			this.elementLookup.Add(elementType.Name, elementType);
		}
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