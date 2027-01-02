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

namespace StudioFourteen.Services.Markup.Input;

using System;
using System.Numerics;
using global::Dalamud.Bindings.ImGui;
using StudioFourteen.Services.Input;

public class InputManager
{
	private readonly Input0DListener primaryClickListener = new(InputActions.UI_PrimaryClick);
	private readonly Input0DListener secondaryClickListener = new(InputActions.UI_SecondaryClick);
	private readonly Input0DListener tertiaryClickListener = new(InputActions.UI_TertiaryClick);
	private readonly Input1DListener scrollListener = new(InputActions.UI_ScrollUp, InputActions.UI_ScrollDown);

	private Vector2 lastMousePos = Vector2.Zero;
	private InputElementBase? capturedInputElement;

	public InputManager()
	{
		this.primaryClickListener.Enable();
		this.secondaryClickListener.Enable();
		this.tertiaryClickListener.Enable();
		this.scrollListener.Enable();
	}

	public MarkupWindowHost? WindowHostUnderCursor { get; private set; }
	public InputElementBase? ElementUnderCursor { get; private set; }

	public void Process()
	{
		InputElementBase? hitElement = null;
		MarkupWindowHost? hitHost = null;
		Vector2 cursorPos = Vector2.Zero;

		if (Studio.Input.Mouse != null)
		{
			Vector2 imViewport = ImGui.GetMainViewport().Size;
			cursorPos = Studio.Input.Mouse.GetPosition();
			cursorPos *= imViewport;

			// TODO: Sort windows by Z.
			foreach(MarkupWindowHost host in Studio.Interface.Windows)
			{
				host.Window?.RayCast(cursorPos, ref hitElement);
			}

			hitHost = hitElement?.Host;
		}

		// A bit of a hack, if the window we hit with our raycast does not have the
		// ImGui hover flag, then some other ImGui window is probably in front of it.
		if (hitHost != null)
		{
			if (!hitHost.IsClickthrough && !hitHost.IsHovered)
			{
				hitHost = null;
				hitElement = null;
			}
		}

		if (this.capturedInputElement != null)
			hitElement = this.capturedInputElement;

		if (hitElement != this.ElementUnderCursor)
		{
			this.ElementUnderCursor?.OnCursorExit();
			this.ElementUnderCursor = hitElement;
			this.ElementUnderCursor?.OnCursorEnter();
		}

		if (hitHost != this.WindowHostUnderCursor)
		{
			this.WindowHostUnderCursor = hitHost;
		}

		if (this.ElementUnderCursor != null)
		{
			if (this.lastMousePos != Vector2.Zero && cursorPos != Vector2.Zero)
			{
				Vector2 delta = cursorPos - this.lastMousePos;
				if (delta.Length() > 0.1f)
				{
					this.ProcessInputEvent(new CursorMoveEvent(delta));
				}
			}

			if (this.primaryClickListener.Changed)
			{
				this.ProcessInputEvent(new InputActionEvent(this.primaryClickListener));
				this.WindowHostUnderCursor?.TakeForeground();
			}

			if (this.secondaryClickListener.Changed)
				this.ProcessInputEvent(new InputActionEvent(this.secondaryClickListener));

			if (this.tertiaryClickListener.Changed)
				this.ProcessInputEvent(new InputActionEvent(this.tertiaryClickListener));

			if (this.scrollListener.Changed)
			{
				this.ProcessInputEvent(new ScrollEvent(this.scrollListener.Value));
			}
		}

		this.lastMousePos = cursorPos;
	}

	public void CaptureInput(InputElementBase element, bool capture)
	{
		if (capture)
		{
			if (this.capturedInputElement != null)
				throw new Exception($"Attempt to capture input to element: {element} while {this.capturedInputElement} has an existing capture.");

			this.capturedInputElement = element;
		}
		else
		{
			this.capturedInputElement = null;
		}
	}

	private void ProcessInputEvent(InputEvent evt)
	{
		if (this.ElementUnderCursor == null)
			return;

		evt.OriginElement = this.ElementUnderCursor;
		evt.OriginElement.ProcessInput(evt);
	}
}