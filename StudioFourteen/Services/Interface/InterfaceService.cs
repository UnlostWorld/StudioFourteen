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
using StudioFourteen.Services.Markup;

public class InterfaceService : IService
{
	private readonly global::Dalamud.Interface.Windowing.WindowSystem windowSystem = new("StudioFourteen");
	private readonly Queue<Window> pendingWindowClosures = new();

	private Window? outlinerWindow;
	private Window? inspectorWindow;

	public InterfaceService()
	{
		Studio.Tick.Add(Tick.TickChannels.Ui, this.OnUiTick);
	}

	public List<Window> Windows { get; init; } = new();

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

		while(this.pendingWindowClosures.TryDequeue(out Window? window) && window != null)
		{
			if (window.Host != null)
			{
				this.windowSystem.RemoveWindow(window.Host);
				window.Host.Dispose();
			}
		}
	}

	public Window OpenWindow(string path)
	{
		MarkupWindowHost host = new(path);

		if (host.Window == null)
			throw new Exception("Failed to create window");

		this.Windows.Add(host.Window);
		this.windowSystem.AddWindow(host);
		return host.Window;
	}

	public void CloseWindow(Window window)
	{
		this.pendingWindowClosures.Enqueue(window);
		this.Windows.Remove(window);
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

		while(this.pendingWindowClosures.TryDequeue(out Window? window) && window != null)
		{
			if (window.Host != null)
			{
				this.windowSystem.RemoveWindow(window.Host);
				window.Host.Dispose();
			}
		}
	}
}