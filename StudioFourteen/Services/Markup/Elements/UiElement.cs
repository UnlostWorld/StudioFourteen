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

using System;
using System.Numerics;

public abstract class UiElement : ElementBase
{
	protected Vector2 layoutPosition = Vector2.Zero;
	protected Vector2 layoutSize = Vector2.Zero;

	public enum HorizontalAlignments
	{
		Stretch,
		Left,
		Middle,
		Right,
	}

	public Margin Margin { get; set; }
	public float Width { get; set; } = float.MaxValue;
	public float Height { get; set; } = float.MaxValue;

	public virtual void Layout(Vector2 position, Vector2 maxSize)
	{
		this.layoutPosition = position;
		this.layoutSize = new Vector2(
			MathF.Min(maxSize.X, this.Width),
			MathF.Min(maxSize.Y, this.Height));
	}

	public virtual void Draw(DrawContext context)
	{
	}
}