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
	private bool cursorState = false;
	private int blinkTimer = 0;

	[ObservableProperty] public partial int CursorBlinkRate { get; private set; } = 30;
	[ObservableProperty] public partial bool IsMouseDown { get; private set; }
	[ObservableProperty] public partial bool IsFocused { get; private set; }
	[ObservableProperty] public partial string Text { get; private set; }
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

		if (this.IsFocused && !this.IsMouseOver && ImGui.IsMouseDown(0))
		{
			this.IsFocused = false;
		}
		else if (this.IsFocused)
		{
			ImGui.GetIO().WantTextInput = true;
			ImGui.SetNextFrameWantCaptureKeyboard(true);
			////ImGui.SetNextFrameWantCaptureMouse(true);

			if (ImGui.IsKeyPressed(ImGuiKey.Space))
			{
				Studio.Log.Information("!!");
			}
		}

		if (this.IsFocused)
		{
			Vector2 cursorPos = this.layoutPosition + new Vector2(12, 7);
			Vector2 cursorSize = new(2, this.FontSize);

			this.blinkTimer--;

			if (this.blinkTimer <= 0)
			{
				this.blinkTimer = this.CursorBlinkRate;
				this.cursorState = !this.cursorState;
			}

			if (this.cursorState)
			{
				context.DrawList.AddRectFilled(
						cursorPos,
						cursorPos + cursorSize,
						this.Foreground.ToImGuiColor());
			}
		}

		if (!string.IsNullOrEmpty(this.Text))
		{
			context.DrawList.AddText(
				UiBuilder.DefaultFont,
				this.FontSize,
				this.LayoutPosition,
				this.Foreground.ToImGuiColor(),
				this.Text);
		}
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
		this.cursorState = !value;
		this.blinkTimer = 0;
	}
}