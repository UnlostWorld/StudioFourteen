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
using StudioFourteen.Services.Markup.Input;

public abstract partial class ControlBase : ContentElement
{
	[ObservableProperty] public partial bool IsMouseDown { get; private set; }
	[ObservableProperty] public partial bool IsEnabled { get; set; } = true;

	public override bool ProcessInput(InputContext context)
	{
		if (!this.IsEnabled)
			return false;

		base.ProcessInput(context);

		if (this.IsMouseOver)
		{
			this.IsMouseDown = context.MouseLeft;
		}

		return true;
	}

	public override void OnMouseEnter()
	{
		base.OnMouseEnter();
		this.SetState("MouseOver", true);
	}

	public override void OnMouseExit()
	{
		base.OnMouseEnter();
		this.SetState("MouseOver", false);

		if (this.IsMouseDown)
		{
			this.IsMouseDown = false;
		}
	}

	protected virtual void OnMouseDown(bool isMouseDown)
	{
		this.SetState("MouseDown", isMouseDown);

		if (this.IsMouseOver && !isMouseDown)
		{
			this.OnMouseClick();
		}
	}

	protected virtual void OnMouseClick()
	{
	}

	partial void OnIsEnabledChanged(bool value)
	{
		this.SetState("Disabled", !value);
	}

	partial void OnIsMouseDownChanged(bool value)
	{
		this.OnMouseDown(value);
	}
}
