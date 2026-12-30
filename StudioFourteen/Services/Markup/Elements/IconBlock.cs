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
using StudioFourteen.Services.Rendering;

public class IconBlock : UiElement
{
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
		Save,
		Scale,
		SceneObject,
		Search,
		Skeleton,
		Translate,
		Undo = 'a',
		Warning,
	}

	public Icons Icon { get; set; } = Icons.Search;
	public Color Foreground { get; set; } = Color.White;
	public float IconSize { get; set; } = 28;

	public override void Layout(Vector2 position, Vector2 maxSize)
	{
		base.Layout(position, maxSize);

		this.layoutSize.X = this.IconSize * 0.8f;
		this.layoutSize.Y = this.IconSize * 0.8f;
	}

	public override void Draw(DrawContext context)
	{
		base.Draw(context);

		if (Studio.Interface.IconFont == null)
			return;

		context.DrawList.AddText(
			Studio.Interface.IconFont.ImFont,
			this.IconSize,
			this.LayoutPosition,
			this.Foreground.ToImGuiColor(),
			$"{(char)this.Icon}");
	}
}