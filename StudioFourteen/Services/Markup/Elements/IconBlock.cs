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
using StudioFourteen.Services.Rendering;

public class IconBlock : UiElement
{
	public IconBlock()
	{
		this.Width = Size.Shrink;
		this.HorizontalAlignment = HorizontalAlignments.Center;
		this.Height = Size.Shrink;
		this.VerticalAlignment = VerticalAlignments.Center;
	}

	public enum Icons
	{
		Add = 'A',
		Animator,
		Back,
		Camera,
		Character,
		CharacterCustomize,
		CharacterEquipment,
		Clear,
		Close,
		Decrease,
		Delete,
		Rotate,
		Folder,
		Forward,
		Increase,
		Library,
		LightOn,
		Open,
		Redo,
		Undo,
		Save,
		Scale,
		SceneObject,
		Search,
		Skeleton,
		Translate,
		Warning = 'a',
	}

	public Icons Icon { get; set; } = Icons.Search;
	public Color Foreground { get; set; } = Color.White;

	public override Vector2 GetDesiredSize(Vector2 layoutSize)
	{
		float size = MathF.Min(layoutSize.X, layoutSize.Y);
		return new(size, size);
	}

	public override void Draw(DrawContext context)
	{
		base.Draw(context);

		if (this.Visibility != Visibilities.Visible)
			return;

		if (Studio.Interface.IconFont == null)
			return;

		context.DrawList.AddText(
			Studio.Interface.IconFont.ImFont,
			MathF.Min(this.LayoutSize.X, this.LayoutSize.Y) * 1.25f,
			this.LayoutPosition,
			this.Foreground.ToImGuiColor(),
			$"{(char)this.Icon}");
	}
}