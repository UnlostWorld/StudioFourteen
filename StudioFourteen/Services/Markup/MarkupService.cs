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
using System.Numerics;
using System.Reflection;
using System.Xml;
using global::Dalamud.Bindings.ImGui;
using StudioFourteen.Services.Markup.ValueParsers;

public class MarkupService : IService
{
	private readonly List<Type> elements = new()
	{
		typeof(ContentElement),
		typeof(Controls.Button),
		typeof(Resources),
		typeof(Shapes.Rectangle),
		typeof(Stack),
		typeof(Template),
		typeof(TextBlock),
		typeof(Window),
		typeof(Setter),
	};

	private readonly List<ParserBase> valueParsers = new()
	{
		new BoolParser(),
		new ColorParser(),
		new EnumParser(),
		new FloatParser(),
		new MarginParser(),
		new UiElementParser(),
	};

	private readonly global::Dalamud.Interface.Windowing.WindowSystem windowSystem = new("StudioFourteen");
	private readonly Dictionary<Type, ParserBase?> parserLookup = new();
	private readonly Dictionary<string, Type> elementLookup = new();

	private MarkupWindowHost? markupWindow;

	public MarkupService()
	{
		foreach(Type elementType in this.elements)
		{
			this.elementLookup.Add(elementType.Name, elementType);
		}

		Studio.Tick.Add(Tick.TickChannels.Ui, this.OnUiTick);
	}

	public void Test()
	{
		try
		{
			this.markupWindow = new("UI/TestWindow.ui");

			this.windowSystem.RemoveAllWindows();
			this.windowSystem.AddWindow(this.markupWindow);
		}
		catch(Exception ex)
		{
			Studio.Log.Error(ex, "Error creating test window");
		}
	}

	public ElementBase Parse(XmlElement xmlElement)
	{
		this.elementLookup.TryGetValue(xmlElement.Name, out Type? elementType);
		if (elementType == null)
			throw new Exception($"Unrecognized element type: {xmlElement.Name}");

		ElementBase? element = Activator.CreateInstance(elementType) as ElementBase;
		if (element == null)
			throw new Exception($"Failed to create element type: {xmlElement.Name}");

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
		Studio.Tick.Remove(Tick.TickChannels.Ui, this.OnUiTick);
	}

	private void OnUiTick()
	{
		ImGui.PushStyleVar(ImGuiStyleVar.WindowRounding, 12);

		// Hide the window resize grips
		ImGui.PushStyleColor(ImGuiCol.ResizeGrip, new Vector4(0, 0, 0, 0));
		ImGui.PushStyleColor(ImGuiCol.ResizeGripActive, new Vector4(0, 0, 0, 0));
		ImGui.PushStyleColor(ImGuiCol.ResizeGripHovered, new Vector4(0, 0, 0, 0));

		// Set window background
		ImGui.PushStyleColor(ImGuiCol.WindowBg, new Vector4(0.05f, 0.05f, 0.05f, 1.0f));

		try
		{
			this.windowSystem.Draw();
		}
		catch(Exception ex)
		{
			Studio.Log.Error(ex, "Error in window drawing.");
		}
		finally
		{
			ImGui.PopStyleColor();
			ImGui.PopStyleColor();
			ImGui.PopStyleColor();
			ImGui.PopStyleColor();
			ImGui.PopStyleVar();
		}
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