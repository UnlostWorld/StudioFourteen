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
using StudioFourteen.Services.Numerics;

public partial class QuaternionControl : ControlBase
{
	private bool changedLock = false;

	[ObservableProperty] public partial Quaternion Value { get; set; }

	[ObservableProperty] public partial float ValueX { get; set; }
	[ObservableProperty] public partial float ValueY { get; set; }
	[ObservableProperty] public partial float ValueZ { get; set; }

	protected override string? DefaultTemplate => "QuaternionControl";

	partial void OnValueChanged(Quaternion value)
	{
		if (this.changedLock)
			return;

		this.changedLock = true;
		Vector3 euler = value.ToEuler();
		this.ValueX = euler.X;
		this.ValueY = euler.Y;
		this.ValueZ = euler.Z;
		this.changedLock = false;
	}

	partial void OnValueXChanged(float value)
	{
		if (this.changedLock)
			return;

		this.changedLock = true;
		Quaternion val = this.Value;
		val.FromEuler(new (this.ValueX, this.ValueY, this.ValueZ));
		this.Value = val;
		this.changedLock = false;
	}

	partial void OnValueYChanged(float value)
	{
		if (this.changedLock)
			return;

		this.changedLock = true;
		Quaternion val = this.Value;
		val.FromEuler(new (this.ValueX, this.ValueY, this.ValueZ));
		this.Value = val;
		this.changedLock = false;
	}

	partial void OnValueZChanged(float value)
	{
		if (this.changedLock)
			return;

		this.changedLock = true;
		Quaternion val = this.Value;
		val.FromEuler(new (this.ValueX, this.ValueY, this.ValueZ));
		this.Value = val;
		this.changedLock = false;
	}
}