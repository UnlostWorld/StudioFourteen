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
using CommunityToolkit.Mvvm.ComponentModel;
using StudioFourteen.Services.Markup.Controls;

public partial class Window : ContentElement
{
	private Thumb? titleThumb;

	public delegate void WindowEvent(Window sender);

	public event WindowEvent? Closing;

	public enum ResizeModes
	{
		Default,
		NoResize,
		FitToContent,
	}

	[ObservableProperty] public partial ResizeModes ResizeMode { get; set; } = ResizeModes.Default;
	[ObservableProperty] public partial bool IsOverlayWindow { get; set; } = false;
	[ObservableProperty] public partial bool IsForeground { get; set; }
	[ObservableProperty] public partial Vector2 Position { get; set; }

	public bool IsOpen { get; private set; }

	protected override string? DefaultTemplate => this.IsOverlayWindow ? null : "Window";

	public void Show()
	{
		this.Host?.IsOpen = true;
	}

	public void Hide()
	{
		this.Host?.IsOpen = false;
	}

	public void Close()
	{
		Studio.Interface.CloseWindow(this);
	}

	public override void Initialize(ElementBase? parent)
	{
		base.Initialize(parent);

		if(this.titleThumb != null)
			this.titleThumb.Drag -= this.OnTitleDrag;

		this.titleThumb = this.GetDescendant<Thumb>("WindowTitleThumb");

		if(this.titleThumb != null)
			this.titleThumb.Drag += this.OnTitleDrag;
	}

	public void NotifyOpening()
	{
		this.IsOpen = true;
	}

	public void NotifyClosing()
	{
		this.IsOpen = false;
		this.Closing?.Invoke(this);
	}

	public void TakeForeground()
	{
		this.Host?.TakeForeground();
	}

	protected virtual void BecameForeground()
	{
	}

	protected virtual void LostForeground()
	{
	}

	partial void OnIsForegroundChanged(bool value)
	{
		this.SetState("Foreground", value);
		this.SetState("Background", !value);

		if (value)
		{
			this.BecameForeground();
		}
		else
		{
			this.LostForeground();
		}
	}

	private void OnTitleDrag(Vector2 delta)
	{
		this.Position += delta;
	}
}