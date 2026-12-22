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

namespace StudioFourteen.Services.Markup.Controls;

using System.Numerics;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using global::Dalamud.Bindings.ImGui;
using global::Dalamud.Interface;
using StudioFourteen.Services.Markup;
using StudioFourteen.Services.Rendering;

using ImGui = global::Dalamud.Bindings.ImGui.ImGui;

public partial class TextBox : ControlBase
{
	[ObservableProperty] public partial bool IsMouseDown { get; private set; }
	[ObservableProperty] public partial bool IsFocused { get; private set; }
	[ObservableProperty] public partial string Text { get; private set; }
	[ObservableProperty] public partial string Hint { get; private set; }
	[ObservableProperty] public partial float FontSize { get; private set; } = 16;
	[ObservableProperty] public partial Color Foreground { get; set; } = Color.White;

	protected override string? DefaultTemplate => "TextBox";

	public override void Draw(DrawContext context)
	{
		base.Draw(context);

		if (!this.IsEnabled)
			return;

		Vector2 mousePos = ImGui.GetMousePos();
		this.IsMouseDown = this.IsMouseOver && ImGui.IsMouseDown(0);

		// TODO: Tie focus to the InputText focus state
		if (this.IsFocused && !this.IsMouseOver && ImGui.IsMouseDown(0))
		{
			this.IsFocused = false;
		}
		else if (this.IsFocused)
		{
		}

		string text = this.Text;

		if (text == null)
			text = string.Empty;

		if (this.Root == null)
			return;

		string hint = this.Hint;
		int maxLength = 1024;

		Margin padding = this.Padding;
		if (this.innerPresenter != null)
			padding = this.innerPresenter.Padding;

		Vector2 pos = this.LayoutPosition - this.Root.LayoutPosition + padding.TL;
		Vector2 size = this.layoutSize - padding.HV;

		ImGui.PushStyleColor(ImGuiCol.FrameBg, 0);

		try
		{
			ImGuiInputTextFlags flags = ImGuiInputTextFlags.None;

			ImGui.SetCursorPos(pos);
			ImGui.InputTextEx($"###{this.Name}", hint, ref text, maxLength, size, flags);
		}
		finally
		{
			ImGui.PopStyleColor();
		}

		this.Text = text;
	}

	protected override void OnApplyTemplate(Template template)
	{
		base.OnApplyTemplate(template);
	}

	partial void OnIsMouseDownChanged(bool value)
	{
		if (value)
		{
			this.IsFocused = true;
		}
	}

	partial void OnIsFocusedChanged(bool value)
	{
		this.SetState("Focused", value);
	}
}