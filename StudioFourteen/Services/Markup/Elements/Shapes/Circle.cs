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

namespace StudioFourteen.Services.Markup.Shapes;

using System;
using System.Numerics;

public class Circle : ShapeBase
{
	public override void Draw(DrawContext context)
	{
		base.Draw(context);

		if (this.Visibility != Visibilities.Visible)
			return;

		Vector2 pos = this.LayoutPosition + (this.LayoutSize / 2);
		float radius = MathF.Min(this.layoutSize.X, this.LayoutSize.Y) / 2;

		if (this.Fill.A > 0)
		{
			context.DrawList.AddCircleFilled(
				pos,
				radius,
				this.Fill.ToImGuiColor());
		}

		context.DrawList.AddCircle(
			pos,
			radius,
			this.Stroke.ToImGuiColor());
	}
}
