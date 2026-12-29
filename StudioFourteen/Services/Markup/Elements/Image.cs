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

using System.IO;
using CommunityToolkit.Mvvm.ComponentModel;
using global::Dalamud.Interface.Textures;

public partial class Image : UiElement
{
	private ISharedImmediateTexture? texture;

	[ObservableProperty] public partial string? Source { get; set; }

	public override void Draw(DrawContext context)
	{
		base.Draw(context);

		if (this.texture == null)
			return;

		context.DrawList.AddImage(
			this.texture.GetWrapOrEmpty().Handle,
			this.LayoutPosition,
			this.LayoutPosition + this.LayoutSize);
	}

	public override void Dispose()
	{
		base.Dispose();
		this.texture = null;
	}

	partial void OnSourceChanged(string? value)
	{
		if (this.texture != null)
		{
			this.texture = null;
		}

		if (this.Source == null)
			return;

		string path = this.Source;

		if (!Path.IsPathRooted(path))
			path = Studio.Content.ResolvePath(path);

		string texName = Path.GetFileNameWithoutExtension(path);

		this.texture = Studio.TextureProvider.GetFromFile(path);
	}
}