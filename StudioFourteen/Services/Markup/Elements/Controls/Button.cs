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
using CommunityToolkit.Mvvm.ComponentModel;
using ImGui = global::Dalamud.Bindings.ImGui.ImGui;

public partial class Button : ControlBase
{
	public Callback? Clicked { get; set; }

	[ObservableProperty] public partial bool IsMouseOver { get; set; }
	[ObservableProperty] public partial bool IsMouseDown { get; set; }

	protected override string? DefaultTemplate => "Button";

	public override void Draw(DrawContext context)
	{
		base.Draw(context);

		if (!this.IsEnabled)
			return;

		Vector2 mousePos = ImGui.GetMousePos();

		this.IsMouseOver = mousePos.X > this.LayoutPosition.X
			&& mousePos.X < this.LayoutPosition.X + this.LayoutSize.X
			&& mousePos.Y > this.LayoutPosition.Y
			&& mousePos.Y < this.LayoutPosition.Y + this.LayoutSize.Y;

		this.IsMouseDown = this.IsMouseOver && ImGui.IsMouseDown(0);
	}

	protected virtual void OnClicked()
	{
		this.Clicked?.Invoke(this);
	}

	partial void OnIsMouseDownChanged(bool value)
	{
		this.SetState("MouseDown", value);

		if (value)
		{
			this.OnClicked();
		}
	}

	partial void OnIsMouseOverChanged(bool value)
	{
		this.SetState("MouseOver", value);
	}
}