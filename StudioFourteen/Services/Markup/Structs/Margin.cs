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

using System.Numerics;

public struct Margin
{
	public float Left;
	public float Right;
	public float Top;
	public float Bottom;

	public Margin(float l, float t, float r, float b)
	{
		this.Left = l;
		this.Top = t;
		this.Right = r;
		this.Bottom = b;
	}

	public Margin(float horizontal, float vertical)
	{
		this.Left = horizontal;
		this.Top = vertical;
		this.Right = horizontal;
		this.Bottom = vertical;
	}

	public Margin(float value)
	{
		this.Left = value;
		this.Top = value;
		this.Right = value;
		this.Bottom = value;
	}

	public static Margin Zero => new(0);

	public float Horizontal => this.Left + this.Right;
	public float Vertical => this.Top + this.Bottom;

	public Vector2 TL => new(this.Left, this.Top);
	public Vector2 BR => new(this.Right, this.Bottom);
	public Vector2 HV => new(this.Horizontal, this.Vertical);

	public static Margin Lerp(Margin from, Margin to, float p)
	{
		return new Margin(
			float.Lerp(from.Left, to.Left, p),
			float.Lerp(from.Top, to.Top, p),
			float.Lerp(from.Right, to.Right, p),
			float.Lerp(from.Bottom, to.Bottom, p));
	}

	public override string ToString()
	{
		return $"<{this.Left}, {this.Top}, {this.Right}, {this.Bottom}>";
	}
}