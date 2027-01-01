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

namespace StudioFourteen.Services.Input;

using System.Numerics;

public class Input3DListener(
	InputActions xPos,
	InputActions xNeg,
	InputActions yPos,
	InputActions yNeg,
	InputActions zPos,
	InputActions zNeg,
	string? name = null)
	 : Input2DListener(xPos, xNeg, yPos, yNeg, name)
{
	public Input1DListener Z = new(zPos, zNeg, name);

	public new Vector3 Value => new(this.X.Value, this.Y.Value, this.Z.Value);

	public override void Enable()
	{
		base.Enable();
		this.Z.Enable();
	}

	public override void Disable()
	{
		base.Disable();
		this.Z.Disable();
	}
}