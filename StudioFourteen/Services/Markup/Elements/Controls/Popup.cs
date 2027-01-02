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
		this.popupWindow.Begin(pos, size, new(350, 400));
		this.Visibility = Visibilities.Hidden;
	}

	private void OnPopupWindowClosing(Window sender)
	{
		this.Visibility = Visibilities.Visible;
		this.Content = this.popupWindow?.Content;
	}
}

public partial class PopupWindow : Window
{
	private readonly float animationDuration = 0.25f;
	private readonly FloatAnimation cornerRadiusAnimation;
	private readonly ColorAnimation shadowAnimation;
	private readonly MarginAnimation marginAnimation;

	public PopupWindow()
	{
		this.shadowAnimation = this.CreateAnimation<ColorAnimation>(nameof(PopupWindow.ShadowColor));
		this.shadowAnimation.Duration = this.animationDuration;
		this.shadowAnimation.From = new Color(0, 0, 0, 0.0f);
		this.shadowAnimation.To = new Color(0, 0, 0, 0.25f);

		this.cornerRadiusAnimation = this.CreateAnimation<FloatAnimation>(nameof(PopupWindow.CornerRadius));
		this.cornerRadiusAnimation.From = 16;
		this.cornerRadiusAnimation.To = 25;
		this.cornerRadiusAnimation.Duration = this.animationDuration;

		this.marginAnimation = this.CreateAnimation<MarginAnimation>(nameof(PopupWindow.AnimatedMargin));
		this.marginAnimation.Duration = this.animationDuration;
		this.marginAnimation.Easing = new SineEaseOut();
		this.marginAnimation.To = Margin.Zero;
		this.marginAnimation.AnimationComplete += this.OnAnimationComplete;
	}

	public Popup? Popup { get; set; }

	[ObservableProperty] public partial float CornerRadius { get; set; }
	[ObservableProperty] public partial Color ShadowColor { get; set; }
	[ObservableProperty] public partial Margin AnimatedMargin { get; set; }

	protected override string? DefaultTemplate => "PopupWindow";

	public override void Initialize(ElementBase? parent)
	{
		base.Initialize(this.Popup);
	}

	public void Begin(Vector2 initialPosition, Vector2 initialSize, Vector2 destinationSize)
	{
		this.Width = new(destinationSize.X);
		this.Height = new(destinationSize.Y);

		Vector2 offset = destinationSize - initialSize;

		this.AnimatedMargin = new(offset.X / 2, 0, offset.X / 2, offset.Y);
		offset.Y = 0;
		this.Position = initialPosition - (offset / 2);

		this.marginAnimation.From = this.AnimatedMargin;
		this.marginAnimation.Reverse = false;
		this.marginAnimation.Begin();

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
		if (this.Debug)
			return;

		base.LostForeground();

		this.marginAnimation.Reverse = true;
		this.marginAnimation.Begin();

		this.cornerRadiusAnimation.Reverse = true;
		this.cornerRadiusAnimation.Begin();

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