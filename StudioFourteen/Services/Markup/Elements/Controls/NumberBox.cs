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
using System.Data;
using CommunityToolkit.Mvvm.ComponentModel;

public partial class NumberBox : TextBox
{
	[ObservableProperty] public partial float Value { get; set; }
	[ObservableProperty] public partial bool ParseError { get; private set; }

	public override void Draw(DrawContext context)
	{
		if (!this.IsFocused)
			this.Text = this.Value.ToString("D3");

		base.Draw(context);

		try
		{
			string textValue = this.Text;
			object val = new DataTable().Compute(textValue, null);
			this.Value = Convert.ToSingle(this.Value);
			this.ParseError = false;
		}
		catch(Exception)
		{
			this.ParseError = true;
		}
	}
}