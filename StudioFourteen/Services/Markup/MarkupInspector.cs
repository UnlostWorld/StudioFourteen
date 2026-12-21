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
using System.Numerics;
using System.Reflection;
using global::Dalamud.Bindings.ImGui;
using DalamudImGuiWindow = global::Dalamud.Interface.Windowing.Window;

public class MarkupInspector : DalamudImGuiWindow
{
	private ElementBase? selectedElement;

	public MarkupInspector()
		: base("S14 Markup Debugger")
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
		if (ImGui.BeginChild("L", new Vector2(256, -1)))
		{
			foreach(MarkupWindowHost host in Studio.Interface.Windows)
			{
				if (host.Window == null)
					continue;

				this.DrawTreeNode(host.Window);
			}

			ImGui.EndChild();
		}

		ImGui.SameLine();

		if (ImGui.BeginChild("R", new Vector2(-1, -1)))
		{
			if (this.Selected != null)
			{
				Type type = this.Selected.GetType();
				ImGui.Text($"{type.Name}");

				PropertyInfo[] props = type.GetProperties();
				ImGui.BeginDisabled();
				foreach(PropertyInfo prop in props)
				{
					object? propVal = prop.GetValue(this.Selected);
					Type propType = prop.PropertyType;

					string propDisplay = $"{propVal}";
					if (propVal is float f && f == float.MaxValue)
						propDisplay = "max";

					ImGui.InputText($"{prop.Name}", ref propDisplay);
				}

				ImGui.EndDisabled();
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

		string name = $"[{element.GetType().Name}] {element.Name}";
		bool expanded = ImGui.TreeNodeEx(name, flags);

		if (ImGui.IsItemClicked())
		{
			this.Selected = element;
		}

		if (expanded)
		{
			if (element is ContentElement contentElement && contentElement.Content != null)
			{
				this.DrawTreeNode(contentElement.Content);
			}
			else
			{
				foreach(ElementBase child in element.Children)
				{
					this.DrawTreeNode(child);
				}
			}

			ImGui.TreePop();
		}
	}
}