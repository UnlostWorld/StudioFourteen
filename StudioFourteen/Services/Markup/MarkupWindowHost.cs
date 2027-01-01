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
using System.Numerics;
using System.Xml;
using global::Dalamud.Bindings.ImGui;
using global::Dalamud.Interface.Windowing;
using StudioFourteen.Services.Content;
using StudioFourteen.Services.Input;
using StudioFourteen.Services.Markup.Input;

using DalamudImGuiWindow = global::Dalamud.Interface.Windowing.Window;

public class MarkupWindowHost : DalamudImGuiWindow, IDisposable
{
	private readonly Input0DListener primaryClickListener = new(InputActions.UI_PrimaryClick);
	private readonly Input0DListener secondaryClickListener = new(InputActions.UI_SecondaryClick);
	private readonly Input0DListener tertiaryClickListener = new(InputActions.UI_TertiaryClick);
	private readonly Input1DListener scrollListener = new(InputActions.UI_ScrollUp, InputActions.UI_ScrollDown);

	private readonly XmlContentReference contentReference;
	private Exception? markupException;

	public MarkupWindowHost(string path)
		: base(path)
	{
		this.contentReference = new(path);
		this.contentReference.Reloaded += this.ReloadMarkup;
		this.ReloadMarkup();

		this.primaryClickListener.Enable();
		this.secondaryClickListener.Enable();
		this.tertiaryClickListener.Enable();
		this.scrollListener.Enable();
	}

	public Window? Window { get; private set; }
	public InputElementBase? ElementUnderMouse { get; private set; }

	public void Dispose()
	{
		this.contentReference.Dispose();
		this.Window?.Dispose();
	}

	public override void Draw()
	{
		if (this.Window != null)
		{
			this.Window.IsForeground = ImGui.IsWindowFocused();

			if (this.Window.IsOverlayWindow)
			{
				this.Position = Vector2.Zero;
				this.Size = ImGui.GetMainViewport().Size;
			}

			this.DoLayout();
			this.DoInput();
			this.DoDraw();
		}
		else if (this.markupException != null)
		{
			ImGui.Text(this.markupException.Message);
		}
	}

	public void ReloadMarkup()
	{
		this.WindowName = this.contentReference.Path;
		this.markupException = null;
		this.Flags = ImGuiWindowFlags.None;

		try
		{
			XmlDocument doc = this.contentReference.Get();
			this.Window = Studio.Markup.Get<Window>(doc);

			if (this.Window == null)
				throw new Exception($"Could not find window element in window ui file: {this.contentReference.Path}");
		}
		catch(Exception ex)
		{
			Studio.Log.Error(ex, "Failed to load window");
			this.markupException = ex;
			this.IsOpen = true;
			return;
		}

		this.Flags |= ImGuiWindowFlags.NoCollapse;
		this.Flags |= ImGuiWindowFlags.NoTitleBar;
		this.Flags |= ImGuiWindowFlags.NoBackground;
		this.Flags |= ImGuiWindowFlags.NoMove;
		this.Flags |= ImGuiWindowFlags.NoScrollbar;
		this.Flags |= ImGuiWindowFlags.NoScrollWithMouse;
		this.AllowClickthrough = true;
		this.IsClickthrough = true;
		this.AllowBackgroundBlur = false;

		if (this.Window.ResizeMode != Window.ResizeModes.Default)
		{
			this.Flags |= global::Dalamud.Bindings.ImGui.ImGuiWindowFlags.NoResize;
		}
		else
		{
			this.Flags &= ~global::Dalamud.Bindings.ImGui.ImGuiWindowFlags.NoResize;
		}

		WindowSizeConstraints constraints = new();
		constraints.MinimumSize = new Vector2(100, 100);
		constraints.MaximumSize = new Vector2(1920, 1080);
		this.SizeConstraints = constraints;

		Vector2 size = default;

		if (this.Window.Width.IsValue)
			size.X = this.Window.Width.Value;

		if (this.Window.Height.IsValue)
			size.Y = this.Window.Height.Value;

		this.Size = size;

		this.RequestFocus = true;

		try
		{
			this.Window.Initialize();
		}
		catch(Exception ex)
		{
			Studio.Log.Error(ex, "Failed to initialize window content");
		}

		this.IsOpen = true;
	}

	private void DoLayout()
	{
		Vector2 position = ImGui.GetWindowPos();
		Vector2 maxSize = ImGui.GetWindowSize();
		this.Window?.Layout(position, maxSize);
	}

	private void DoDraw()
	{
		if (this.Window == null)
			return;

		DrawContext context = default;
		context.Host = this;
		context.DrawList = ImGui.GetWindowDrawList();
		context.Root = this.Window;
		context.ClipMin = Vector2.Zero;
		context.ClipMax = new(float.MaxValue, float.MaxValue);
		this.Window.Draw(context);
	}

	private void DoInput()
	{
		InputElementBase? hitElement = null;

		if (!ImGui.GetIO().WantCaptureMouse && Studio.Input.Mouse != null)
		{
			Vector2 imViewport = ImGui.GetMainViewport().Size;
			Vector2 mousePos = Studio.Input.Mouse.GetPosition();
			mousePos *= imViewport;

			this.Window?.RayCast(mousePos, ref hitElement);
		}

		if (hitElement != this.ElementUnderMouse)
		{
			this.ElementUnderMouse?.OnMouseExit();
			this.ElementUnderMouse = hitElement;
			this.ElementUnderMouse?.OnMouseEnter();
		}

		if (this.ElementUnderMouse != null)
		{
			if (this.primaryClickListener.Changed)
			{
				this.ElementUnderMouse.ProcessInput(new InputActionEvent(this.primaryClickListener));
				ImGui.SetWindowFocus();
			}

			if (this.secondaryClickListener.Changed)
				this.ElementUnderMouse.ProcessInput(new InputActionEvent(this.secondaryClickListener));

			if (this.tertiaryClickListener.Changed)
				this.ElementUnderMouse.ProcessInput(new InputActionEvent(this.tertiaryClickListener));

			if (this.scrollListener.Changed)
				this.ElementUnderMouse.ProcessInput(new ScrollEvent(this.scrollListener.Value));
		}
	}
}