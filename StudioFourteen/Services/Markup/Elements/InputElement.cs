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

using System.Numerics;
using CommunityToolkit.Mvvm.ComponentModel;
using StudioFourteen.Services.Markup.Input;

public partial class InputElementBase : DrawnElementBase
{
	[ObservableProperty] public virtual partial bool IsMouseOver { get; private set; }

	public virtual void RayCast(Vector2 position, ref InputElementBase? hitElement)
	{
		if (this.Visibility != Visibilities.Visible)
			return;

		bool hit = position.X > this.LayoutPosition.X
			&& position.X < this.LayoutPosition.X + this.LayoutSize.X
			&& position.Y > this.LayoutPosition.Y
			&& position.Y < this.LayoutPosition.Y + this.LayoutSize.Y;

		if (!hit)
			return;

		hitElement = this;

		foreach(ElementBase child in this.Children)
		{
			if (child is InputElementBase inputChild)
			{
				inputChild.RayCast(position, ref hitElement);
			}
		}
	}

	public virtual bool ProcessInput(InputContext context)
	{
		if (this.Parent is InputElementBase parentInput)
		{
			if (parentInput.ProcessInput(context))
			{
				return true;
			}
		}

		return false;
	}

	public virtual void OnMouseEnter()
	{
		this.IsMouseOver = true;

		if (this.Parent is InputElementBase parentInput)
		{
			parentInput.OnMouseEnter();
		}
	}

	public virtual void OnMouseExit()
	{
		this.IsMouseOver = false;

		if (this.Parent is InputElementBase parentInput)
		{
			parentInput.OnMouseExit();
		}
	}
}