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
using System.Collections.Generic;
using System.Numerics;
using System.Reflection;
using StudioFourteen.Scene;
using StudioFourteen.Services.Markup.Motion;
using StudioFourteen.Services.Tick;

public abstract class AnimatedElementBase : ElementBase
{
	private readonly List<AnimationBase> animations = new();

	public override void Initialize(ElementBase? parent)
	{
		base.Initialize(parent);
		Studio.Tick.Add(Tick.TickChannels.Ui, this.OnUiTick);
	}

	public override void Dispose()
	{
		base.Dispose();
		Studio.Tick.Remove(Tick.TickChannels.Ui, this.OnUiTick);
	}

	public T CreateAnimation<T>(string propertyName)
		where T : AnimationBase, new()
	{
		PropertyInfo? targetProperty = this.GetType().GetProperty(propertyName);
		if (targetProperty == null)
			throw new Exception($"Property: {propertyName} not found on element: {this}");

		return this.CreateAnimation<T>(targetProperty);
	}

	public T CreateAnimation<T>(PropertyInfo property)
		where T : AnimationBase, new()
	{
		T animation = new();
		animation.TargetProperty = property;
		animation.TargetElement = this;
		this.animations.Add(animation);
		return animation;
	}

	protected virtual void Animate()
	{
		float deltaTime = TickService.DeltaTime;
		foreach(AnimationBase animation in this.animations)
		{
			animation.Advance(deltaTime);
		}
	}

	private void OnUiTick()
	{
		if (this.animations.Count > 0)
		{
			this.Animate();
		}
	}
}