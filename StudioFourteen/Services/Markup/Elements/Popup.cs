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
using System.Xml;
using CommunityToolkit.Mvvm.ComponentModel;

public partial class Popup : ContentElement
{
	private PopupWindow? popupWindow;

	[ObservableProperty] public partial bool Open { get; set; }

	public override void Parse(XmlElement element)
	{
		base.Parse(element);

		this.Visibility = Visibilities.Collapsed;
	}

	partial void OnOpenChanged(bool value)
	{
		if (value && this.popupWindow?.IsOpen != true)
		{
			if (this.popupWindow == null)
			{
				this.popupWindow = new();
				this.popupWindow.Name = $"S14_Popup_{this.Name}";
				this.popupWindow.Content = this.Content;
				this.popupWindow.DataContext = this.DataContext;
				this.popupWindow.Width = new(200);
				this.popupWindow.Height = new(200);
				this.popupWindow.Popup = this;
				this.popupWindow.Closing += this.OnPopupWindowClosing;
			}

			Studio.Interface.OpenWindow(this.popupWindow);
		}
		else if (!value && this.popupWindow?.IsOpen == true)
		{
			this.popupWindow.Close();
		}
	}

	private void OnPopupWindowClosing(Window sender)
	{
		this.Open = false;
	}
}

public class PopupWindow : Window
{
	public Popup? Popup { get; set; }

	protected override string? DefaultTemplate => "PopupWindow";

	public override void Initialize(ElementBase? parent)
	{
		base.Initialize(this.Popup);
	}

	protected override void LostForeground()
	{
		base.LostForeground();
		this.Close();
	}
}