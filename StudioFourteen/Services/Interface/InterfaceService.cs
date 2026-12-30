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
using System.Threading.Tasks;
using global::Dalamud.Bindings.ImGui;
using global::Dalamud.Interface.ManagedFontAtlas;
using StudioFourteen.Services.Markup;

public class InterfaceService : IService
{
	private readonly global::Dalamud.Interface.Windowing.WindowSystem windowSystem = new("StudioFourteen");
	private readonly Queue<MarkupWindowHost> pendingWindowClosures = new();

	private Window? outlinerWindow;
	private Window? inspectorWindow;

	private IFontHandle? iconFont;

	public InterfaceService()
	{
		Studio.Tick.Add(Tick.TickChannels.Ui, this.OnUiTick);

		Task.Run(this.LoadFonts);
	}

	public List<MarkupWindowHost> Windows { get; init; } = new();

	public ILockedImFont? IconFont => this.iconFont?.Available == true ? this.iconFont?.Lock() : null;

	public void Open()
	{
		try
		{
			this.outlinerWindow = this.OpenWindow("UI/Outliner.ui");
			this.inspectorWindow = this.OpenWindow("UI/Inspector.ui");
			this.inspectorWindow.Hide();
		}
		catch (Exception ex)
		{
			Studio.Log.Error(ex, "Unable to open Studio interface");
		}
	}

	public void Close()
	{
		if (this.outlinerWindow != null)
			this.CloseWindow(this.outlinerWindow);

		if (this.inspectorWindow != null)
			this.CloseWindow(this.inspectorWindow);
	}

	public void Dispose()
	{
		this.Close();

		Studio.Tick.Remove(Tick.TickChannels.Ui, this.OnUiTick);

		while(this.pendingWindowClosures.TryDequeue(out MarkupWindowHost? window) && window != null)
		{
			this.windowSystem.RemoveWindow(window);
			window.Dispose();
		}

		this.iconFont?.Dispose();
	}

	public Window OpenWindow(string path)
	{
		MarkupWindowHost host = new(path);

		if (host.Window == null)
			throw new Exception("Failed to create window");

		this.Windows.Add(host);
		this.windowSystem.AddWindow(host);
		return host.Window;
	}

	public void CloseWindow(Window window)
	{
		if (window.Host == null)
			return;

		this.pendingWindowClosures.Enqueue(window.Host);
		this.Windows.Remove(window.Host);
	}

	private void LoadFonts()
	{
		this.LoadFont("Icons.ttf", 40);
	}

	private void LoadFont(string contentPath, float size)
	{
		string path = Studio.Content.ResolvePath(contentPath);
		if (!File.Exists(path))
			return;

		SafeFontConfig config = new();
		config.SizePx = size;
		config.GlyphRanges = [1, 200, 0];
		this.iconFont = Studio.PluginInterface.UiBuilder.FontAtlas.NewDelegateFontHandle(e =>
		{
			e.OnPreBuild(tk => tk.AddFontFromFile(path, config));
		});
	}

	private void OnUiTick()
	{
		try
		{
			this.windowSystem.Draw();
		}
		catch(Exception ex)
		{
			Studio.Log.Error(ex, "Error in window drawing.");
		}

		while(this.pendingWindowClosures.TryDequeue(out MarkupWindowHost? window) && window != null)
		{
			this.windowSystem.RemoveWindow(window);
			window.Dispose();
		}
	}
}