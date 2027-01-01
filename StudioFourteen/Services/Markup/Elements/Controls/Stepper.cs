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
using StudioFourteen.Services.Rendering;

public partial class Stepper : TextBox
{
	[ObservableProperty] public partial int Value { get; set; }
	[ObservableProperty] public partial bool ParseError { get; private set; }

	[ObservableProperty] public partial Color Marker { get; set; } = Color.Transparent;

	protected override string? DefaultTemplate => "Stepper";

	public override void Draw(DrawContext context)
	{
		if (!this.IsFocused)
			this.Text = this.Value.ToString();

		base.Draw(context);

		try
		{
			string textValue = this.Text;
			object val = new DataTable().Compute(textValue, null);
			this.Value = Convert.ToInt32(this.Value);
			this.ParseError = false;
		}
		catch(Exception)
		{
			this.ParseError = true;
		}
	}

	public void Increase()
	{
		this.Value++;
	}

	public void Decrease()
	{
		this.Value--;
	}

	partial void OnMarkerChanged(Color value)
	{
		this.SetState("HasMarker", value.A > 0);
	}
}