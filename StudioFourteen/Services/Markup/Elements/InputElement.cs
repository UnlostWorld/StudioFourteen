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

using CommunityToolkit.Mvvm.ComponentModel;
using StudioFourteen.Services.Markup.Input;

public partial class InputElementBase : DrawnElementBase
{
	[ObservableProperty] public virtual partial bool IsMouseOver { get; private set; }

	public virtual void ProcessInput(InputContext context)
	{
		// Check if the parent element also thinks the mouse is within its bounds
		// we do this for the cases where elements are being clipped and exist outside of their bounds
		bool isOverParent = true;
		if (this.Parent is InputElementBase parentInput)
		{
			isOverParent = parentInput.IsMouseOver;
		}

		this.IsMouseOver = isOverParent
			&& context.MousePosition.X > this.LayoutPosition.X
			&& context.MousePosition.X < this.LayoutPosition.X + this.LayoutSize.X
			&& context.MousePosition.Y > this.LayoutPosition.Y
			&& context.MousePosition.Y < this.LayoutPosition.Y + this.LayoutSize.Y;

		foreach(ElementBase child in this.Children)
		{
			if (child is InputElementBase inputChild)
			{
				inputChild.ProcessInput(context);
			}
		}
	}

	protected virtual void OnMouseOver(bool isMouseOver)
	{
		// Flip the Click Through flag when the mouse enters interactive elements
		// on overlay windows.
		if (this.Host != null && this.Root?.IsOverlayWindow == true)
		{
			this.Host.IsClickthrough = !isMouseOver;
		}
	}

	partial void OnIsMouseOverChanged(bool value)
	{
		this.OnMouseOver(value);
	}
}