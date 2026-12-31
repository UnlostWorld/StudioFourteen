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
using StudioFourteen.Services.Markup.Input;
using StudioFourteen.Services.Rendering;

using ImGui = global::Dalamud.Bindings.ImGui.ImGui;

public partial class TextBox : ControlBase
{
	[ObservableProperty] public partial bool IsMouseDown { get; private set; }
	[ObservableProperty] public partial bool IsFocused { get; private set; }
	[ObservableProperty] public partial string Text { get; set; }
	[ObservableProperty] public partial string Hint { get; set; }
	[ObservableProperty] public partial float FontSize { get; set; } = 16;
	[ObservableProperty] public partial Color Foreground { get; set; } = Color.White;

	protected override string? DefaultTemplate => "TextBox";

	public override void Draw(DrawContext context)
	{
		base.Draw(context);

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

			if(this.IsMouseDown && !this.IsFocused)
				ImGui.SetKeyboardFocusHere();

			ImGui.SetCursorPos(pos);
			ImGui.InputTextEx($"###{this.Name}", hint, ref text, maxLength, size, flags);

			this.IsFocused = ImGui.IsItemFocused() && ImGui.IsWindowFocused() && ImGui.GetIO().WantTextInput;
		}
		finally
		{
			ImGui.PopStyleColor();
		}

		this.Text = text;
	}

	protected override void ProcessInput(InputContext context)
	{
		base.ProcessInput(context);

		if (!this.IsEnabled)
			return;

		if (this.IsMouseOver)
		{
			this.IsMouseDown = context.MouseLeft;
		}
	}

	protected override void OnApplyTemplate(Template template)
	{
		base.OnApplyTemplate(template);
	}

	partial void OnIsFocusedChanged(bool value)
	{
		this.SetState("Focused", value);
	}
}