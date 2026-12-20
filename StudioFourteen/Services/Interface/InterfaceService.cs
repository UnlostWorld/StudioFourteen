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
using System.Numerics;
using global::Dalamud.Bindings.ImGui;
using StudioFourteen.Services.Markup;

public class InterfaceService : IService
{
	private readonly global::Dalamud.Interface.Windowing.WindowSystem windowSystem = new("StudioFourteen");

	public InterfaceService()
	{
		Studio.Tick.Add(Tick.TickChannels.Ui, this.OnUiTick);
	}

	public void Test()
	{
		try
		{
			this.OpenWindow("UI/Outliner.ui");
		}
		catch(Exception ex)
		{
			Studio.Log.Error(ex, "Error creating test window");
		}
	}

	public void Dispose()
	{
		Studio.Tick.Remove(Tick.TickChannels.Ui, this.OnUiTick);
	}

	public Window OpenWindow(string path)
	{
		MarkupWindowHost host = new(path);

		if (host.Window == null)
			throw new Exception("Failed to create window");

		this.windowSystem.AddWindow(host);
		return host.Window;
	}

	public void CloseWindow(Window window)
	{
		if (window.Host == null)
			return;

		this.windowSystem.RemoveWindow(window.Host);
		window.Host.Dispose();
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
	}
}