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

public class Setter : ElementBase
{
	public string? Condition { get; set; }
	public string? Target { get; set; }
	public string? Property { get; set; }
	public string? Value { get; set; }

	public void Apply(UiElement element)
	{
		if (this.Target == null || this.Property == null || this.Value == null)
			return;

		ElementBase? target = element.GetChild(this.Target);
		if (target == null)
			return;

		target.PushProperty(this, this.Property, this.Value);
	}

	public void Revert(UiElement element)
	{
		if (this.Target == null || this.Property == null)
			return;

		ElementBase? target = element.GetChild(this.Target);
		if (target == null)
			return;

		target.PopProperty(this, this.Property);
	}
}