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
	private readonly string modelPropertyName;
	private readonly ElementBase view;
	private readonly PropertyInfo viewProperty;
	private object? model;
	private PropertyInfo? modelProperty;

	public ValueBinding(Type type, string name, PropertyInfo targetProperty, ElementBase element)
	{
		this.modelPropertyName = name;
		this.view = element;
		this.viewProperty = targetProperty;

		this.view.PropertyChanged += this.OnViewPropertyChanged;
	}

	public void Attach()
	{
		if (this.FindModelProperty(this.view, this.modelPropertyName, out this.model, out this.modelProperty) == false)
			throw new Exception($"Unable to locate model property: {this.modelPropertyName}");

		if (this.model is INotifyPropertyChanged notifyObject)
			notifyObject.PropertyChanged += this.OnModelPropertyChanged;

		this.PushModelToView();
	}

	public void Dispose()
	{
		if (this.model is INotifyPropertyChanged notifyObject)
			notifyObject.PropertyChanged -= this.OnModelPropertyChanged;

		this.view.PropertyChanged -= this.OnViewPropertyChanged;
	}

	private bool FindModelProperty(
		ElementBase element,
		string name,
		out object? obj,
		out PropertyInfo? property)
	{
		obj = element;

		if (element.DataContext != null)
			obj = element.DataContext;

		property = obj.GetType().GetProperty(name);

		if (property != null && property != this.viewProperty)
			return true;

		if (element.Parent != null)
		{
			this.FindModelProperty(element.Parent, name, out obj, out property);
			if (property != null)
				return true;
		}

		return false;
	}

	private void OnViewPropertyChanged(object? sender, PropertyChangedEventArgs e)
	{
		if (e.PropertyName != this.viewProperty.Name)
			return;

		this.PushViewToModel();
	}

	private void OnModelPropertyChanged(object? sender, PropertyChangedEventArgs e)
	{
		if (e.PropertyName != this.modelPropertyName)
			return;

		if (sender != this.model)
			return;

		this.PushModelToView();
	}

	private void PushModelToView()
	{
		if(this.modelProperty == null || this.viewProperty == null)
			return;

		try
		{
			object? value = this.modelProperty.GetValue(this.model);
			this.viewProperty.SetValue(this.view, value);
		}
		catch(Exception ex)
		{
			Studio.Log.Error(ex, $"Error pushing model value to view for binding: ${this.modelPropertyName} on object: {this.view}");
		}
	}

	private void PushViewToModel()
	{
		if(this.modelProperty == null || this.viewProperty == null)
			return;

		try
		{
			object? newValue = this.viewProperty.GetValue(this.view);
			object? oldValue = this.modelProperty.GetValue(this.model);

			if (oldValue == newValue)
				return;

			this.modelProperty.SetValue(this.model, newValue);
		}
		catch(Exception ex)
		{
			Studio.Log.Error(ex, $"Error pushing view value to model for binding: ${this.modelPropertyName} on object: {this.view}");
		}
	}
}