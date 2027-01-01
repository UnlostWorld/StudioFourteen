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

using CommunityToolkit.Mvvm.ComponentModel;
using StudioFourteen.Services.Input;
using StudioFourteen.Services.Markup.Input;

public abstract partial class ControlBase : ContentElement
{
	[ObservableProperty] public partial bool IsPressed { get; private set; }
	[ObservableProperty] public partial bool IsEnabled { get; set; } = true;

	public override bool ProcessInput(InputEvent evt)
	{
		if (evt is InputActionEvent buttonEvent)
		{
			if (buttonEvent.Action == InputActions.UI_PrimaryClick)
			{
				if (buttonEvent.State == InputStates.Activated)
				{
					this.IsPressed = true;
					evt.Capture(true);
				}
				else if (buttonEvent.State == InputStates.Deactivated)
				{
					if (this.IsPressed)
						this.OnPrimaryClick();

					this.IsPressed = false;
					evt.Capture(false);
				}
			}

			return true;
		}

		return base.ProcessInput(evt);
	}

	public override void OnCursorEnter()
	{
		base.OnCursorEnter();
		this.SetState("Highlighted", true);
	}

	public override void OnCursorExit()
	{
		base.OnCursorExit();
		this.SetState("Highlighted", false);

		if (this.IsPressed)
		{
			this.IsPressed = false;
		}
	}

	protected virtual void OnPrimaryClick()
	{
	}

	partial void OnIsEnabledChanged(bool value)
	{
		this.SetState("Disabled", !value);
	}

	partial void OnIsPressedChanged(bool value)
	{
		this.SetState("Pressed", value);
	}
}
