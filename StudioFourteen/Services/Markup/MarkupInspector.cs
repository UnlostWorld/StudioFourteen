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
using global::Dalamud.Bindings.ImGui;
using StudioFourteen.Services.Library;
using DalamudImGuiWindow = global::Dalamud.Interface.Windowing.Window;

public class MarkupInspector : DalamudImGuiWindow
{
	private ElementBase? selectedElement;
	private string search = string.Empty;

	public MarkupInspector()
		: base("S14 Markup Inspector")
	{
	}

	public ElementBase? Selected
	{
		get => this.selectedElement;
		set
		{
			if (value == this.selectedElement)
				return;

			this.selectedElement?.Debug = false;
			this.selectedElement = value;
			this.selectedElement?.Debug = true;
		}
	}

	public override void Draw()
	{
		/*if (Studio.Interface.IconFont != null)
		{
			ImGui.PushFont(Studio.Interface.IconFont.ImFont);
			ImGui.Text("ABCDEFGHIJKLMNOPQRSTUVWXYZ");
			ImGui.Text("abcdefghijklmnopqrstuvwxyz");
			ImGui.PopFont();
		}*/

		if (ImGui.BeginChild("L", new Vector2(450, -1)))
		{
			ImGui.InputText("Search", ref this.search);

			List<ElementBase> allElements = new(ElementBase.AllElements.Values);

			if (string.IsNullOrEmpty(this.search))
			{
				foreach(ElementBase element in allElements)
				{
					if (element.Parent == null || element is Window)
					{
						this.DrawTreeNode(element);
					}
				}
			}
			else
			{
				string[] query = SearchUtility.ToQuery(this.search);
				foreach(ElementBase element in ElementBase.AllElements.Values)
				{
					bool matches = SearchUtility.Matches(element.Name, query);
					matches |= SearchUtility.Matches(element.Guid.ToString(), query);
					matches |= SearchUtility.Matches(element.GetType().Name, query);

					if (matches)
					{
						this.DrawTreeNode(element);
					}
				}
			}

			ImGui.EndChild();
		}

		ImGui.SameLine();

		if (ImGui.BeginChild("R", new Vector2(-1, -1)))
		{
			if (this.Selected != null)
			{
				ImGui.Text($"{this.Selected}");
				Type type = this.Selected.GetType();
				this.DrawProperties(type, this.Selected);
			}

			ImGui.EndChild();
		}
	}

	private void DrawTreeNode(ElementBase element)
	{
		ImGuiTreeNodeFlags flags = ImGuiTreeNodeFlags.OpenOnArrow
			| ImGuiTreeNodeFlags.OpenOnDoubleClick
			| ImGuiTreeNodeFlags.SpanFullWidth;

		if (element.Children.Count <= 0)
			flags |= ImGuiTreeNodeFlags.Leaf;

		if (element == this.Selected)
			flags |= ImGuiTreeNodeFlags.Selected;

		string name = $"[{element.GetType().Name}] {element.Name} ({element.Children.Count})###{element.Guid}";
		bool expanded = ImGui.TreeNodeEx(name, flags);

		if (ImGui.IsItemClicked())
		{
			this.Selected = element;
		}

		if (expanded)
		{
			foreach(ElementBase child in element.Children)
			{
				this.DrawTreeNode(child);
			}

			ImGui.TreePop();
		}
	}

	private void DrawProperties(Type type, ElementBase element)
	{
		ImGui.Text($"{type.Name}");

		PropertyInfo[] props = type.GetProperties(
			BindingFlags.DeclaredOnly
			| BindingFlags.Public
			| BindingFlags.NonPublic
			| BindingFlags.Instance);

		ImGui.BeginDisabled();
		foreach(PropertyInfo prop in props)
		{
			object? propVal = prop.GetValue(element);
			Type propType = prop.PropertyType;

			string propDisplay = $"{propVal}";
			if (propVal is float f && f == float.MaxValue)
				propDisplay = "max";

			ImGui.InputText($"{prop.Name}", ref propDisplay);

			ValueBinding? binding = element.GetBinding(prop);
			if (binding != null)
			{
				if (!binding.IsAttached)
				{
					ImGui.TextColored(0xFF0099FF, $"> {binding.ModelPropertyName}");
				}
				else
				{
					ImGui.Text($"> {binding.Model?.GetType().Name}.{binding.ModelProperty?.Name}");
				}

				if (binding.ModelProperty != null)
				{
					Type modelPropertyType = binding.ModelProperty.PropertyType;
					Type viewPropertyType = binding.ViewProperty.PropertyType;

					if (modelPropertyType != viewPropertyType)
					{
						if (!modelPropertyType.IsAssignableTo(viewPropertyType)
							|| !viewPropertyType.IsAssignableTo(modelPropertyType))
						{
							ImGui.SameLine();

							if (binding.Converter != null)
							{
								ImGui.Text($"    [{binding.Converter}]");
							}
							else
							{
								ImGui.TextColored(0xFF0099FF, $"    [{modelPropertyType.Name} -> {viewPropertyType.Name}]");
							}
						}
					}
				}
			}
		}

		ImGui.EndDisabled();

		if (type.BaseType != null)
		{
			this.DrawProperties(type.BaseType, element);
		}
	}
}