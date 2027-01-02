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

namespace StudioFourteen.Services.Markup.Controls;

using System;
using System.Numerics;
using System.Xml;
using CommunityToolkit.Mvvm.ComponentModel;
using StudioFourteen.Services.Markup.Motion;
using StudioFourteen.Services.Markup.Motion.Easing;
using StudioFourteen.Services.Rendering;

public partial class Popup : Button
{
	private PopupWindow? popupWindow;

	protected override void OnClicked()
	{
		base.OnClicked();

		if (this.popupWindow == null)
		{
			this.popupWindow = new();
			this.popupWindow.Name = $"S14_Popup_{this.Name}";
			this.popupWindow.Popup = this;
			this.popupWindow.Closing += this.OnPopupWindowClosing;
			this.popupWindow.ResizeMode = Window.ResizeModes.NoResize;
		}

		Vector2 pos = this.LayoutPosition;
		pos.X -= 6;
		pos.Y -= 6;

		Vector2 size = this.LayoutSize;
		size.X += 12;
		size.Y += 12;

		Studio.Interface.OpenWindow(this.popupWindow);
		this.popupWindow.Begin(pos, size, new(600, 400));
		this.Visibility = Visibilities.Hidden;
	}

	private void OnPopupWindowClosing(Window sender)
	{
		this.Visibility = Visibilities.Visible;
	}
}

public partial class PopupWindow : Window
{
	private readonly float animationDuration = 0.25f;
	private readonly SizeAnimation widthAnimation;
	private readonly SizeAnimation heightAnimation;
	private readonly FloatAnimation cornerRadiusAnimation;
	private readonly Vector2Animation positionAnimation;
	private readonly ColorAnimation shadowAnimation;

	public PopupWindow()
	{
		this.widthAnimation = this.CreateAnimation<SizeAnimation>(nameof(Window.Width));
		this.widthAnimation.Duration = this.animationDuration;
		this.widthAnimation.Easing = new CubicEaseInOut();

		this.heightAnimation = this.CreateAnimation<SizeAnimation>(nameof(Window.Height));
		this.heightAnimation.Duration = this.animationDuration;
		this.heightAnimation.Easing = new CubicEaseInOut();

		this.positionAnimation = this.CreateAnimation<Vector2Animation>(nameof(Window.Position));
		this.positionAnimation.Duration = this.animationDuration;
		this.positionAnimation.Easing = new CubicEaseInOut();

		this.shadowAnimation = this.CreateAnimation<ColorAnimation>(nameof(PopupWindow.ShadowColor));
		this.shadowAnimation.Duration = this.animationDuration;
		this.shadowAnimation.Easing = new CubicEaseInOut();
		this.shadowAnimation.From = new Color(0, 0, 0, 0.0f);
		this.shadowAnimation.To = new Color(0, 0, 0, 0.25f);

		this.cornerRadiusAnimation = this.CreateAnimation<FloatAnimation>(nameof(PopupWindow.CornerRadius));
		this.cornerRadiusAnimation.From = 16;
		this.cornerRadiusAnimation.To = 25;
		this.cornerRadiusAnimation.Duration = this.animationDuration;
		this.cornerRadiusAnimation.Easing = new CubicEaseInOut();

		this.widthAnimation.AnimationComplete += this.OnAnimationComplete;
	}

	public Popup? Popup { get; set; }

	[ObservableProperty] public partial float CornerRadius { get; set; }
	[ObservableProperty] public partial Color ShadowColor { get; set; }

	protected override string? DefaultTemplate => "PopupWindow";

	public override void Initialize(ElementBase? parent)
	{
		base.Initialize(this.Popup);
	}

	public void Begin(Vector2 initialPosition, Vector2 initialSize, Vector2 destinationSize)
	{
		this.Width = new(initialSize.X);
		this.Height = new(initialSize.Y);
		this.Position = initialPosition;

		this.widthAnimation.From = new Size(initialSize.X);
		this.widthAnimation.To = new Size(destinationSize.X);
		this.widthAnimation.Reverse = false;
		this.widthAnimation.Begin();

		this.heightAnimation.From = new Size(initialSize.Y);
		this.heightAnimation.To = new Size(destinationSize.Y);
		this.heightAnimation.Reverse = false;
		this.heightAnimation.Begin();

		Vector2 offset = (destinationSize - initialSize) / 2;
		offset.Y = 0;

		this.positionAnimation.From = initialPosition;
		this.positionAnimation.To = new(initialPosition.X - offset.X, initialPosition.Y - offset.Y);
		this.positionAnimation.Reverse = false;
		this.positionAnimation.Begin();

		this.cornerRadiusAnimation.Reverse = false;
		this.cornerRadiusAnimation.Begin();

		this.shadowAnimation.Reverse = false;
		this.shadowAnimation.Begin();
	}

	protected override void OnApplyTemplate(Template template)
	{
		base.OnApplyTemplate(template);

		this.Content = this.Popup?.Content;
	}

	protected override void LostForeground()
	{
		base.LostForeground();

		this.widthAnimation.Reverse = true;
		this.widthAnimation.Begin();

		this.heightAnimation.Reverse = true;
		this.heightAnimation.Begin();

		this.cornerRadiusAnimation.Reverse = true;
		this.cornerRadiusAnimation.Begin();

		this.positionAnimation.Reverse = true;
		this.positionAnimation.Begin();

		this.shadowAnimation.Reverse = true;
		this.shadowAnimation.Begin();
	}

	private void OnAnimationComplete(AnimationBase sender)
	{
		if (sender.Reverse)
		{
			this.Close();
		}
	}
}