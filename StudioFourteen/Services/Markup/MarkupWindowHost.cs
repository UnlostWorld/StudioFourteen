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
using System.Xml;
using global::Dalamud.Bindings.ImGui;
using global::Dalamud.Interface.Windowing;
using StudioFourteen.Services.Content;

using DalamudImGuiWindow = global::Dalamud.Interface.Windowing.Window;

public class MarkupWindowHost : DalamudImGuiWindow, IDisposable
{
	private readonly XmlContentReference contentReference;
	private Window? window;

	public MarkupWindowHost(string path)
		: base(path)
	{
		this.contentReference = new(path);
		this.contentReference.Reloaded += this.OnContentReloaded;
		this.OnContentReloaded();
	}

	public void Dispose()
	{
		this.contentReference.Dispose();
	}

	public override void Draw()
	{
		Vector2 position = ImGui.GetWindowPos();
		Vector2 maxSize = ImGui.GetWindowSize();
		this.window?.Layout(position, maxSize);

		DrawContext context = default;
		context.DrawList = ImGui.GetWindowDrawList();
		this.window?.Draw(context);
	}

	private void OnContentReloaded()
	{
		XmlDocument doc = this.contentReference.Get();
		this.window = Studio.Markup.Get<Window>(doc);

		if (this.window == null)
			throw new Exception($"Could not find window element in window ui file: {this.contentReference.Path}");

		this.WindowName = this.window.Title ?? this.contentReference.Path;

		this.Flags = ImGuiWindowFlags.None;
		this.Flags |= ImGuiWindowFlags.NoCollapse;
		this.Flags |= ImGuiWindowFlags.NoTitleBar;
		this.BgAlpha = 0.85f;

		if (this.window.ResizeMode != Window.ResizeModes.Default)
		{
			this.Flags |= global::Dalamud.Bindings.ImGui.ImGuiWindowFlags.NoResize;
		}
		else
		{
			this.Flags &= ~global::Dalamud.Bindings.ImGui.ImGuiWindowFlags.NoResize;
		}

		WindowSizeConstraints constraints = new();
		constraints.MinimumSize = new Vector2(100, 100);
		constraints.MaximumSize = new Vector2(1920, 1080);
		this.SizeConstraints = constraints;

		/*Vector2 size = default;
		size.X = 800;
		size.Y = 600;
		this.Size = size;*/

		this.AllowBackgroundBlur = true;
		this.RequestFocus = true;

		this.window.Initialize();

		this.IsOpen = true;
	}
}