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

public partial class Button : ControlBase
{
	public Callback? Clicked { get; set; }

	[ObservableProperty] public partial bool IsMouseDown { get; private set; }

	protected override string? DefaultTemplate => "Button";

	protected override void ProcessInput(InputContext context)
	{
		base.ProcessInput(context);

		if (this.IsMouseOver)
		{
			this.IsMouseDown = context.MouseLeft;
		}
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
}