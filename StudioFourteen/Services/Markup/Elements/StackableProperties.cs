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
using System.Reflection;
using CommunityToolkit.Mvvm.ComponentModel;
using StudioFourteen;

public class StackableProperties : ObservableObject
{
	private readonly Dictionary<string, PropertyStack> propertyStacks = new();

	public void PushProperty(object owner, string property, string value, bool defaultsOnly)
	{
		PropertyInfo? propertyInfo = this.GetType().GetProperty(property);
		if (propertyInfo == null)
			throw new Exception($"Unable to locate property: {property}");

		this.PushProperty(owner, propertyInfo, value, defaultsOnly);
	}

	public void PushProperty(object owner, PropertyInfo property, string value, bool defaultsOnly)
	{
		if (!this.propertyStacks.ContainsKey(property.Name))
		{
			PropertyStack stack = new();
			stack.DefaultValue = property.GetValue(this);
			this.propertyStacks.Add(property.Name, stack);
		}
		else if (defaultsOnly)
		{
			return;
		}

		object? targetValue = Studio.Markup.Parse(value, property.PropertyType);
		this.propertyStacks[property.Name].Push(owner, targetValue);
		property.SetValue(this, targetValue);
	}

	public void PopProperty(object owner, string property)
	{
		PropertyInfo? propertyInfo = this.GetType().GetProperty(property);
		if (propertyInfo == null)
			throw new Exception($"Unable to locate property: {property}");

		if (!this.propertyStacks.ContainsKey(property))
			return;

		this.propertyStacks[property].Pop(owner);
		propertyInfo.SetValue(this, this.propertyStacks[property].CurrentValue);
	}

	protected void ApplyPropertyStacks()
	{
		foreach((string name, PropertyStack stack) in this.propertyStacks)
		{
			PropertyInfo? propertyInfo = this.GetType().GetProperty(name);
			if (propertyInfo == null)
				throw new Exception($"Unable to locate property: {name}");

			propertyInfo.SetValue(this, stack.CurrentValue);
		}
	}

	private struct PropertySetter
	{
		public object? Owner;
		public object? Value;
	}

	private class PropertyStack
	{
		public object? DefaultValue;
		public List<PropertySetter> Setters = new();

		public object? CurrentValue
		{
			get
			{
				if (this.Setters.Count <= 0)
					return this.DefaultValue;

				return this.Setters[this.Setters.Count - 1].Value;
			}
		}

		public void Push(object owner, object? value)
		{
			PropertySetter setter = default;
			setter.Owner = owner;
			setter.Value = value;
			this.Setters.Add(setter);
		}

		public void Pop(object owner)
		{
			for(int i = this.Setters.Count - 1; i >= 0; i--)
			{
				if (this.Setters[i].Owner == owner)
				{
					this.Setters.RemoveAt(i);
					return;
				}
			}
		}
	}
}