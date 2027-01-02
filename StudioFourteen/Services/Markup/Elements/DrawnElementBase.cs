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

using StudioFourteen.Services.Markup.Input;

public class DrawnElementBase : LayoutElementBase
{
	public Window? Root { get; private set; }
	public WindowHost? Host { get; set; }

	public virtual void Draw(DrawContext context)
	{
		this.Host = context.Host;
		this.Root = context.Root;

		if (this.Visibility != Visibilities.Visible)
			return;

		if (this.Debug)
		{
			context.DrawList.AddRect(
				this.layoutPosition,
				this.layoutPosition + this.layoutSize,
				0xFFFFFFFF);

			context.DrawList.AddRect(
				this.layoutMaxPosition,
				this.layoutMaxPosition + this.layoutMaxSize,
				0xFFFFFFDD);
		}

		if (!this.IsInitialized)
		{
			context.DrawList.AddRect(
				this.layoutPosition,
				this.layoutPosition + this.layoutSize,
				0xFF0000FF);
		}

		foreach(ElementBase child in this.Children)
		{
			if (child is DrawnElementBase drawnChild)
			{
				drawnChild.Draw(context);
			}
		}
	}
}