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
using ImGui = global::Dalamud.Bindings.ImGui.ImGui;

public class Button : ControlBase
{
	private bool isMouseOver;
	private bool isMouseDown;

	public Callback? Clicked { get; set; }

	public bool IsMouseOver
	{
		get => this.isMouseOver;
		set
		{
			if (this.isMouseOver != value)
			{
				this.isMouseOver = value;
				this.SetState("MouseOver", value);
			}
		}
	}

	public bool IsMouseDown
	{
		get => this.isMouseDown;
		set
		{
			if (this.isMouseDown != value)
			{
				this.isMouseDown = value;

				if (this.isMouseDown)
				{
					this.Clicked?.Invoke(this);
				}

				this.SetState("MouseDown", value);
			}
		}
	}

	protected override string? DefaultTemplate => "Button";

	public override void Draw(DrawContext context)
	{
		base.Draw(context);

		if (!this.IsEnabled)
			return;

		Vector2 mousePos = ImGui.GetMousePos();

		this.IsMouseOver = mousePos.X > this.LayoutPosition.X
			&& mousePos.X < this.LayoutPosition.X + this.LayoutSize.X
			&& mousePos.Y > this.LayoutPosition.Y
			&& mousePos.Y < this.LayoutPosition.Y + this.LayoutSize.Y;

		this.IsMouseDown = this.IsMouseOver && ImGui.IsMouseDown(0);
	}
}