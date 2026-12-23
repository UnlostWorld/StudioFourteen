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

using System.Numerics;
using CommunityToolkit.Mvvm.ComponentModel;

public partial class Vector3Control : ControlBase
{
	[ObservableProperty] public partial Vector3 Value { get; set; }

	[ObservableProperty] public partial float ValueX { get; set; }
	[ObservableProperty] public partial float ValueY { get; set; }
	[ObservableProperty] public partial float ValueZ { get; set; }

	protected override string? DefaultTemplate => "Vector3Control";

	partial void OnValueChanged(Vector3 value)
	{
		this.ValueX = value.X;
		this.ValueY = value.Y;
		this.ValueZ = value.Z;
	}

	partial void OnValueXChanged(float value)
	{
		Vector3 val = this.Value;
		val.X = value;
		this.Value = val;
	}

	partial void OnValueYChanged(float value)
	{
		Vector3 val = this.Value;
		val.Y = value;
		this.Value = val;
	}

	partial void OnValueZChanged(float value)
	{
		Vector3 val = this.Value;
		val.Z = value;
		this.Value = val;
	}
}
