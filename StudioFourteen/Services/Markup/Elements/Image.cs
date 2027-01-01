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
using System.Numerics;
using CommunityToolkit.Mvvm.ComponentModel;
using global::Dalamud.Bindings.ImGui;
using global::Dalamud.Interface.Textures;
using StudioFourteen.Services.Rendering;

public partial class Image : UiElement
{
	private ISharedImmediateTexture? texture;

	[ObservableProperty] public partial string? Source { get; set; }
	[ObservableProperty] public partial float NineSliceBorder { get; set; } = 0;
	[ObservableProperty] public partial bool NoClipping { get; set; } = false;
	[ObservableProperty] public partial Color Color { get; set; } = Color.White;

	public override void Dispose()
	{
		base.Dispose();
		this.texture = null;
	}

	public override void Draw(DrawContext context)
	{
		base.Draw(context);

		if (this.texture == null || this.Visibility != Visibilities.Visible)
			return;

		ImTextureID handle = this.texture.GetWrapOrEmpty().Handle;
		Vector2 min = this.LayoutPosition;
		Vector2 max = this.LayoutPosition + this.LayoutSize;
		uint color = this.Color.ToImGuiColor();

		if (this.NineSliceBorder == 0)
		{
			context.DrawList.AddImage(handle, min, max, color);
		}
		else
		{
			/*
				00 - 01 - 02 - 03
				| TL | TC | TR |
				04 - 05 - 06 - 07
				| CL | CC | CR |
				08 - 09 - 10 - 11
				| BL | BC | BR |
				12 - 13 - 14 - 15
			*/

			Vector2 border = new(this.NineSliceBorder, this.NineSliceBorder);

			Vector2 p00 = min;
			Vector2 p01 = new(min.X + border.X, 	min.Y);
			Vector2 p02 = new(max.X - border.X, 	min.Y);
			Vector2 p04 = new(min.X, 				min.Y + border.Y);
			Vector2 p05 = new(min.X + border.X, 	min.Y + border.Y);
			Vector2 p06 = new(max.X - border.X, 	min.Y + border.Y);
			Vector2 p07 = new(max.X,				min.Y + border.Y);
			Vector2 p08 = new(min.X, 				max.Y - border.Y);
			Vector2 p09 = new(min.X + border.X, 	max.Y - border.Y);
			Vector2 p10 = new(max.X - border.X, 	max.Y - border.Y);
			Vector2 p11 = new(max.X,				max.Y - border.Y);
			Vector2 p13 = new(min.X + border.X,		max.Y);
			Vector2 p14 = new(max.X - border.X,		max.Y);
			Vector2 p15 = max;

			Vector2 u00 = new(0, 		0);
			Vector2 u01 = new(0.333f, 	0);
			Vector2 u02 = new(0.666f, 	0);
			Vector2 u04 = new(0, 		0.333f);
			Vector2 u05 = new(0.333f, 	0.333f);
			Vector2 u06 = new(0.666f, 	0.333f);
			Vector2 u07 = new(1.000f, 	0.333f);
			Vector2 u08 = new(0,		0.666f);
			Vector2 u09 = new(0.333f, 	0.666f);
			Vector2 u10 = new(0.666f, 	0.666f);
			Vector2 u11 = new(1,		0.666f);
			Vector2 u13 = new(0.333f,	1);
			Vector2 u14 = new(0.666f,	1);
			Vector2 u15 = new(1,		1);

			if (this.NoClipping)
				context.DrawList.PushClipRectFullScreen();

			context.DrawList.AddImage(handle, p00, p05, u00, u05, color);
			context.DrawList.AddImage(handle, p01, p06, u01, u06, color);
			context.DrawList.AddImage(handle, p02, p07, u02, u07, color);
			context.DrawList.AddImage(handle, p04, p09, u04, u09, color);
			context.DrawList.AddImage(handle, p05, p10, u05, u10, color);
			context.DrawList.AddImage(handle, p06, p11, u06, u11, color);
			context.DrawList.AddImage(handle, p08, p13, u08, u13, color);
			context.DrawList.AddImage(handle, p09, p14, u09, u14, color);
			context.DrawList.AddImage(handle, p10, p15, u10, u15, color);

			if (this.NoClipping)
			{
				context.DrawList.PopClipRect();
			}
		}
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