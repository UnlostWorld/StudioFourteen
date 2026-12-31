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
using CommunityToolkit.Mvvm.ComponentModel;

public abstract partial class ClippedElementBase : DrawnElementBase
{
	[ObservableProperty] public partial bool ClipToBounds { get; set; } = false;

	public override void Draw(DrawContext context)
	{
		if (this.ClipToBounds)
		{
			context.ClipMin = Vector2.Max(context.ClipMin, this.LayoutPosition);
			context.ClipMax = Vector2.Min(context.ClipMax, this.LayoutPosition + this.LayoutSize);

			if (this.Debug)
			{
				context.DrawList.AddRect(
					context.ClipMin,
					context.ClipMax,
					0xFFFFCC00);
			}

			context.DrawList.PushClipRect(
				context.ClipMin,
				context.ClipMax);
		}

		base.Draw(context);

		if (this.ClipToBounds)
		{
			context.DrawList.PopClipRect();
		}
	}
}