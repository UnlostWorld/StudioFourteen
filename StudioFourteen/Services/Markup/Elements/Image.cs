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
using System.IO;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using global::Dalamud.Bindings.ImGui;
using global::Dalamud.Interface.Textures.TextureWraps;

public partial class Image : UiElement
{
	private IDalamudTextureWrap? texture;
	private bool isLoadingTexture = false;

	[ObservableProperty] public partial string? Source { get; set; }

	public async Task LoadTextureAsync()
	{
		if (this.texture != null)
		{
			this.texture.Dispose();
			this.texture = null;
		}

		if (this.Source == null)
			return;

		this.isLoadingTexture = true;

		string path = this.Source;
		string texName = Path.GetFileNameWithoutExtension(path);
		byte[] data = await File.ReadAllBytesAsync(path);
		this.texture = await Studio.TextureProvider.CreateFromImageAsync(data, $"S14_{texName}_{this.Name}");
		this.isLoadingTexture = false;
	}

	public override void Draw(DrawContext context)
	{
		base.Draw(context);

		if (this.texture == null)
			return;

		context.DrawList.AddImage(
			this.texture.Handle,
			this.LayoutPosition,
			this.LayoutPosition + this.LayoutSize);
	}

	public override void Dispose()
	{
		base.Dispose();

		this.texture?.Dispose();
		this.texture = null;
	}

	partial void OnSourceChanged(string? value)
	{
		if (this.isLoadingTexture)
			throw new Exception("I was too lazy to cancel the old load request, so threw an exception instead. wait longer.");

		Task.Run(this.LoadTextureAsync);
	}
}