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

using global::Dalamud.Bindings.ImGui;
using StudioFourteen.Services.Markup.Input;

public class DrawnElementBase : LayoutElementBase
{
	public Window? Root { get; private set; }
	public MarkupWindowHost? Host { get; private set; }

	public virtual void Draw(DrawContext context)
	{
		this.Host = context.Host;
		this.Root = context.Root;

		// Hack: lets just read the ImGui mouse data.
		ImGuiIOPtr ptr = ImGui.GetIO();
		InputContext inputContext = default;
		inputContext.MouseLeft = ImGui.IsMouseDown(ImGuiMouseButton.Left);
		inputContext.MouseMiddle = ImGui.IsMouseDown(ImGuiMouseButton.Middle);
		inputContext.MouseRight = ImGui.IsMouseDown(ImGuiMouseButton.Right);
		inputContext.MousePosition = ImGui.GetMousePos();
		inputContext.MouseWheel = ptr.MouseWheel > 0 ? 1 : (ptr.MouseWheel < 0 ? -1 : 0);
		this.ProcessInput(inputContext);

		if (this.Visibility != Visibilities.Visible)
			return;

		if (this.Debug)
		{
			context.DrawList.AddRect(
				this.LayoutPosition,
				this.LayoutPosition + this.LayoutSize,
				uint.MaxValue);
		}

		if (!this.IsInitialized)
		{
			context.DrawList.AddRect(
				this.LayoutPosition,
				this.LayoutPosition + this.LayoutSize,
				0xFF0000FF);
		}

		foreach(ElementBase child in this.Children)
		{
			if (child is DrawnElementBase drawnChild)
			{
				drawnChild.Draw(context);
			}
		}
	}

	protected virtual void ProcessInput(InputContext context)
	{
	}
}