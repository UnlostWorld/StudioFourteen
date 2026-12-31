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

using CommunityToolkit.Mvvm.ComponentModel;
using global::Dalamud.Interface.Textures.TextureWraps;
using StudioFourteen.Interface;

public partial class TextureImage : UiElement
{
	private IDalamudTextureWrap? dalamudTexture;

	[ObservableProperty] public partial Texture? Texture { get; set; }

	public override void Dispose()
	{
		base.Dispose();
		this.dalamudTexture?.Dispose();
		this.dalamudTexture = null;
	}

	public override void Draw(DrawContext context)
	{
		base.Draw(context);

		if (this.dalamudTexture == null)
			return;

		context.DrawList.AddImage(
			this.dalamudTexture.Handle,
			this.LayoutPosition,
			this.LayoutPosition + this.LayoutSize);
	}

	partial void OnTextureChanged(Texture? value)
	{
		this.dalamudTexture?.Dispose();
		this.dalamudTexture = value?.DalamudTexture;
	}
}