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

public partial class TransformControl : ControlBase
{
	private bool changedLock = false;

	[ObservableProperty] public partial Transform Value { get; set; }

	[ObservableProperty] public partial Vector3 Translation { get; set; }
	[ObservableProperty] public partial Quaternion Rotation { get; set; }
	[ObservableProperty] public partial Vector3 Scale { get; set; }

	protected override string? DefaultTemplate => "TransformControl";

	partial void OnValueChanged(Transform value)
	{
		if (this.changedLock)
			return;

		this.changedLock = true;

		Vector3 translation;
		Quaternion rotation;
		Vector3 scale;
		if (this.Value.ToTRS(out translation, out rotation, out scale))
		{
			this.Translation = translation;
			this.Rotation = rotation;
			this.Scale = scale;
		}

		this.changedLock = false;
	}

	partial void OnTranslationChanged(Vector3 value)
	{
		if (this.changedLock)
			return;

		this.changedLock = true;
		this.Value = Transform.FromTRS(this.Translation, this.Rotation, this.Scale);
		this.changedLock = false;
	}

	partial void OnRotationChanged(Quaternion value)
	{
		if (this.changedLock)
			return;

		this.changedLock = true;
		this.Value = Transform.FromTRS(this.Translation, this.Rotation, this.Scale);
		this.changedLock = false;
	}

	partial void OnScaleChanged(Vector3 value)
	{
		if (this.changedLock)
			return;

		this.changedLock = true;
		this.Value = Transform.FromTRS(this.Translation, this.Rotation, this.Scale);
		this.changedLock = false;
	}
}