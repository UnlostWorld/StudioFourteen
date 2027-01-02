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
using global::Dalamud.Bindings.ImGui;
using global::Dalamud.Interface.Windowing;

using DalamudImGuiWindow = global::Dalamud.Interface.Windowing.Window;

public class WindowHost : DalamudImGuiWindow, IDisposable
{
	public WindowHost(string name)
		: base(name)
	{
	}

	public Window? Window { get; private set; }

	public virtual void Dispose()
	{
		this.Window?.Dispose();
	}

	public override void Draw()
	{
		if (this.Window != null)
		{
			this.Window.IsForeground = ImGui.IsWindowFocused();

			if (this.Window.IsOverlayWindow)
			{
				this.Position = Vector2.Zero;
				this.Size = ImGui.GetMainViewport().Size;
			}

			if (this.Window.Position == default)
				this.Window.Position = ImGui.GetWindowPos();

			this.Position = this.Window.Position;

			if (this.Size == null)
				this.Size = ImGui.GetWindowSize();

			Vector2 size = this.Size.Value;
			if (this.Window.Width.IsValue)
				size.X = this.Window.Width.Value;

			if (this.Window.Height.IsValue)
				size.Y = this.Window.Height.Value;

			this.Size = size;

			this.DoLayout();
			this.DoDraw();
		}
	}

	public void TakeForeground()
	{
		this.BringToFront();
		this.RequestFocus = true;
	}

	public void SetWindow(Window window)
	{
		if (this.Window != null)
		{
			this.Window.Dispose();
			this.Window = null;
		}

		this.Window = window;
		window.Host = this;

		this.Flags = ImGuiWindowFlags.None;
		this.Flags |= ImGuiWindowFlags.NoCollapse;
		this.Flags |= ImGuiWindowFlags.NoTitleBar;
		this.Flags |= ImGuiWindowFlags.NoBackground;
		this.Flags |= ImGuiWindowFlags.NoMove;
		this.Flags |= ImGuiWindowFlags.NoScrollbar;
		this.Flags |= ImGuiWindowFlags.NoScrollWithMouse;
		this.AllowClickthrough = this.Window.IsOverlayWindow;
		this.IsClickthrough = this.Window.IsOverlayWindow;
		this.AllowBackgroundBlur = false;
		this.DisableWindowSounds = true;

		if (this.Window.ResizeMode != Window.ResizeModes.Default)
		{
			this.Flags |= ImGuiWindowFlags.NoResize;
		}
		else
		{
			this.Flags &= ~ImGuiWindowFlags.NoResize;
		}

		WindowSizeConstraints constraints = new();
		constraints.MinimumSize = new Vector2(15, 15);
		constraints.MaximumSize = ImGui.GetMainViewport().Size;
		this.SizeConstraints = constraints;

		Vector2 size = default;

		if (this.Window.Width.IsValue)
			size.X = this.Window.Width.Value;

		if (this.Window.Height.IsValue)
			size.Y = this.Window.Height.Value;

		this.Size = size;

		this.RequestFocus = true;

		try
		{
			this.Window.Initialize(null);
		}
		catch(Exception ex)
		{
			Studio.Log.Error(ex, "Failed to initialize window content");
		}

		this.IsOpen = true;
	}

	private void DoLayout()
	{
		Vector2 position = ImGui.GetWindowPos();
		Vector2 maxSize = ImGui.GetWindowSize();
		this.Window?.Layout(position, maxSize);
	}

	private void DoDraw()
	{
		if (this.Window == null)
			return;

		DrawContext context = default;
		context.Host = this;
		context.DrawList = ImGui.GetWindowDrawList();
		context.Root = this.Window;
		context.ClipMin = Vector2.Zero;
		context.ClipMax = new(float.MaxValue, float.MaxValue);
		this.Window.Draw(context);
	}
}
