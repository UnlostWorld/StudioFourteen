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
using global::Dalamud.Bindings.ImGui;
using StudioFourteen.Services.Markup.Input;

public abstract partial class ControlBase : ContentElement
{
	[ObservableProperty] public partial bool IsMouseOver { get; private set; }
	[ObservableProperty] public partial bool IsEnabled { get; set; } = true;

	protected override void ProcessInput(InputContext context)
	{
		base.ProcessInput(context);

		if (!this.IsEnabled)
			return;

		this.IsMouseOver = context.MousePosition.X > this.LayoutPosition.X
			&& context.MousePosition.X < this.LayoutPosition.X + this.LayoutSize.X
			&& context.MousePosition.Y > this.LayoutPosition.Y
			&& context.MousePosition.Y < this.LayoutPosition.Y + this.LayoutSize.Y;
	}

	partial void OnIsMouseOverChanged(bool value)
	{
		this.SetState("MouseOver", value);

		// Flip the Click Through flag when the mouse enters interactive elements
		// on overlay windows.
		if (this.Host != null && this.Root?.IsOverlayWindow == true)
		{
			this.Host.IsClickthrough = !value;
		}
	}

	partial void OnIsEnabledChanged(bool value)
	{
		this.SetState("Disabled", !value);
	}
}
