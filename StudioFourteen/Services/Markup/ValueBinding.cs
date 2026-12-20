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
using System.ComponentModel;
using System.Reflection;

public class ValueBinding : IDisposable
{
	private readonly string propertyName;
	private readonly ElementBase ownerElement;
	private readonly PropertyInfo targetProperty;
	private object? originObject;
	private PropertyInfo? originProperty;

	public ValueBinding(Type type, string name, PropertyInfo targetProperty, ElementBase element)
	{
		this.propertyName = name;
		this.ownerElement = element;
		this.targetProperty = targetProperty;
	}

	public void Attach()
	{
		if (this.FindOriginProperty(this.ownerElement, this.propertyName, out this.originObject, out this.originProperty) == false)
			throw new Exception($"Unable to locate binding property: {this.propertyName}");

		if (this.originObject is INotifyPropertyChanged notifyObject)
			notifyObject.PropertyChanged += this.OnPropertyChanged;

		this.UpdateValue();
	}

	public void Dispose()
	{
		if (this.originObject is INotifyPropertyChanged notifyObject)
			notifyObject.PropertyChanged -= this.OnPropertyChanged;
	}

	private bool FindOriginProperty(
		ElementBase element,
		string name,
		out object? obj,
		out PropertyInfo? property)
	{
		obj = element;

		if (element.DataContext != null)
			obj = element.DataContext;

		property = obj.GetType().GetProperty(name);

		if (property != null && property != this.targetProperty)
			return true;

		if (element.Parent != null)
		{
			this.FindOriginProperty(element.Parent, name, out obj, out property);
			if (property != null)
				return true;
		}

		return false;
	}

	private void OnPropertyChanged(object? sender, PropertyChangedEventArgs e)
	{
		if (e.PropertyName != this.propertyName)
			return;

		if (sender != this.originObject)
			return;

		this.UpdateValue();
	}

	private void UpdateValue()
	{
		object? value = this.originProperty?.GetValue(this.originObject);
		this.targetProperty.SetValue(this.ownerElement, value);
	}
}