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
using StudioFourteen.Services.Markup.Input;

public partial class Window : ContentElement
{
	private Thumb? titleThumb;

	public enum ResizeModes
	{
		Default,
		NoResize,
		FitToContent,
	}

	[ObservableProperty] public partial ResizeModes ResizeMode { get; set; } = ResizeModes.Default;
	[ObservableProperty] public partial bool IsOverlayWindow { get; set; } = false;
	[ObservableProperty] public partial bool IsForeground { get; set; }

	protected override string? DefaultTemplate => this.IsOverlayWindow ? null : "Window";

	public void Show()
	{
		this.Host?.IsOpen = true;
	}

	public void Hide()
	{
		this.Host?.IsOpen = false;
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

	partial void OnIsForegroundChanged(bool value)
	{
		this.SetState("Foreground", value);
		this.SetState("Background", !value);
	}

	private void OnTitleDrag(Vector2 delta)
	{
		if (this.Host == null)
			return;

		this.Host.Position += delta;
	}
}