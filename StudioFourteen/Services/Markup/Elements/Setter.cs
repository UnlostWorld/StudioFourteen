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

	public void Apply(ElementBase element)
	{
		if (this.Value == null)
			return;

		if (this.Property == null)
			return;

		ElementBase? target = element;
		if (this.Target != null)
			target = element.GetChild(this.Target);

		if (target == null)
			return;

		target.PushProperty(this, this.Property, this.Value);
	}

	public void Revert(ElementBase element)
	{
		if (this.Property == null)
			return;

		ElementBase? target = element;
		if (this.Target != null)
			target = element.GetChild(this.Target);

		if (target == null)
			return;

		target.PopProperty(this, this.Property);
	}
}