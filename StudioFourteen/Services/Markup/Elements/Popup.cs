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

using System.Xml;
using CommunityToolkit.Mvvm.ComponentModel;

public partial class Popup : ContentElement
{
	private static Popup? openPopup;
	private PopupWindow? popupWindow;

	[ObservableProperty] public partial bool Open { get; set; }

	public override void Parse(XmlElement element)
	{
		base.Parse(element);

		this.Visibility = Visibilities.Collapsed;
	}

	partial void OnOpenChanged(bool value)
	{
		if (value && openPopup == null)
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
			}

			openPopup = this;
			Studio.Interface.OpenWindow(this.popupWindow);
		}
		else if (!value && openPopup == this)
		{
			openPopup = null;

			if (this.popupWindow != null)
			{
				Studio.Interface.CloseWindow(this.popupWindow);
			}
		}
	}
}

public class PopupWindow : Window
{
	public Popup? Popup { get; set; }

	protected override string? DefaultTemplate => base.DefaultTemplate;

	public override void Initialize(ElementBase? parent)
	{
		base.Initialize(this.Popup);
	}
}