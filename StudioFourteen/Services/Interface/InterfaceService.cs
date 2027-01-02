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

namespace StudioFourteen.Services.Interface;

using System;
using System.Collections.Generic;
using System.IO;
using System.Numerics;
using global::Dalamud.Interface.ManagedFontAtlas;
using StudioFourteen.Services.Markup;
using StudioFourteen.Services.Markup.Input;

public class InterfaceService : IService
{
	private readonly global::Dalamud.Interface.Windowing.WindowSystem windowSystem = new("StudioFourteen");
	private readonly Queue<WindowHost> pendingClosures = new();

	private readonly IFontHandle iconFont;
	private readonly IFontHandle defaultFont;
	private readonly IFontHandle boldFont;

	private Window? outlinerWindow;
	private Window? inspectorWindow;

	public InterfaceService()
	{
		Studio.Tick.Add(Tick.TickChannels.Ui, this.OnUiTick);

		this.iconFont = this.LoadFont("Fonts/Icons.ttf", 40);
		this.defaultFont = this.LoadFont("Fonts/Inter/Inter-Medium.ttf", 40);
		this.boldFont = this.LoadFont("Fonts/Inter/Inter-SemiBold.ttf", 40);
	}

	public List<WindowHost> Hosts { get; init; } = new();
	public InputManager Input { get; init; } = new();

	public ILockedImFont? IconFont => this.iconFont?.Available == true ? this.iconFont?.Lock() : null;
	public ILockedImFont? DefaultFont => this.defaultFont?.Available == true ? this.defaultFont?.Lock() : null;
	public ILockedImFont? BoldFont => this.boldFont?.Available == true ? this.boldFont?.Lock() : null;

	public WindowHost? WindowUnderMouse => this.Input.WindowHostUnderCursor;

	public void Open()
	{
		try
		{
			this.outlinerWindow = this.OpenWindow("UI/Outliner.ui");
			this.inspectorWindow = this.OpenWindow("UI/Inspector.ui");
		}
		catch (Exception ex)
		{
			Studio.Log.Error(ex, "Unable to open Studio interface");
		}
	}

	public void Close()
	{
		for(int i = this.Hosts.Count - 1; i >= 0; i--)
		{
			Window? wnd = this.Hosts[i].Window;
			if (wnd != null)
			{
				this.CloseWindow(wnd);
			}
		}
	}

	public void Dispose()
	{
		this.Close();

		Studio.Tick.Remove(Tick.TickChannels.Ui, this.OnUiTick);

		while(this.pendingClosures.TryDequeue(out WindowHost? window) && window != null)
		{
			this.windowSystem.RemoveWindow(window);
			window.Dispose();
		}

		this.iconFont?.Dispose();
		this.defaultFont?.Dispose();
		this.boldFont?.Dispose();
	}

	public Window? OpenWindow(string path, Vector2 initialPosition = default, Vector2 initialSize = default)
	{
		MarkupWindowHost host = new(path);
		this.Hosts.Add(host);
		this.windowSystem.AddWindow(host);
		host.Window?.NotifyOpening();

		if (initialPosition != default)
			host.Position = initialPosition;

		if (initialSize != default)
			host.Size = initialSize;

		return host.Window;
	}

	public void OpenWindow(Window window)
	{
		if (window.Name == null)
			throw new Exception("Windows must have a valid name");

		WindowHost host = new(window.Name);
		host.SetWindow(window);
		this.Hosts.Add(host);
		this.windowSystem.AddWindow(host);

		window.NotifyOpening();
	}

	public void CloseWindow(Window window)
	{
		if (window.Host == null)
			return;

		window.NotifyClosing();

		this.pendingClosures.Enqueue(window.Host);
		this.Hosts.Remove(window.Host);
	}

	private IFontHandle LoadFont(string contentPath, float size)
	{
		string path = Studio.Content.ResolvePath(contentPath);
		if (!File.Exists(path))
			throw new Exception($"Font: {contentPath} not found.");

		SafeFontConfig config = new();
		config.SizePx = size;
		config.GlyphRanges = [1, 200, 0];
		return Studio.PluginInterface.UiBuilder.FontAtlas.NewDelegateFontHandle(e =>
		{
			e.OnPreBuild(tk => tk.AddFontFromFile(path, config));
		});
	}

	private void OnUiTick()
	{
		try
		{
			this.windowSystem.Draw();
			this.Input.Process();
		}
		catch(Exception ex)
		{
			Studio.Log.Error(ex, "Error in window drawing.");
		}

		while(this.pendingClosures.TryDequeue(out WindowHost? window) && window != null)
		{
			this.windowSystem.RemoveWindow(window);
			window.Dispose();
		}
	}
}