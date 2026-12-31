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

namespace StudioFourteen.Services.Library.GameData;

using Lumina.Data.Files;
using StudioFourteen.Interface;

public class TextureIconReference : Texture
{
	public TextureIconReference(string path)
	{
		this.Path = path;
	}

	public TextureIconReference(uint imageId)
		: this($"ui/icon/{imageId / 1000u * 1000:000000}/{imageId:000000}_hr1.tex")
	{
	}

	public TextureIconReference(ushort imageId)
		: this((uint)imageId)
	{
	}

	public TextureIconReference(int imageId)
		: this((uint)imageId)
	{
	}

	public string Path { get; init; }

	public override global::Dalamud.Interface.Textures.TextureWraps.IDalamudTextureWrap? DalamudTexture
	{
		get
		{
			TexFile? texFile = Studio.DataManager.GetFile<TexFile>(this.Path);
			if (texFile == null)
				return null;

			return Studio.TextureProvider.CreateFromTexFile(texFile);
		}
	}
}
