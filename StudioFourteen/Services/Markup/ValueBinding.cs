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
using StudioFourteen.Services.Markup.ValueConverters;

public class ValueBinding : IDisposable
{
	private readonly ElementBase view;
	private bool blockReentry = false;

	public ValueBinding(Type type, string name, PropertyInfo targetProperty, ElementBase element)
	{
		this.ModelPropertyName = name;
		this.view = element;
		this.ViewProperty = targetProperty;
	}

	public bool IsAttached { get; private set; }

	public PropertyInfo ViewProperty { get; init; }
	public object? Model { get; private set; }
	public string ModelPropertyName { get; init; }
	public PropertyInfo? ModelProperty { get; private set; }
	public ValueConverter? Converter { get; private set; }

	public void Attach()
	{
		if (this.IsAttached)
			return;

		this.view.PropertyChanged += this.OnViewPropertyChanged;

		object? model = null;
		PropertyInfo? property;
		if (!this.FindModelProperty(this.view, this.ModelPropertyName, out model, out property))
		{
			return;
		}

		this.Model = model;
		this.ModelProperty = property;
		this.IsAttached = true;

		if (this.Model is INotifyPropertyChanged notifyObject)
			notifyObject.PropertyChanged += this.OnModelPropertyChanged;

		if (this.ModelProperty == null)
			return;

		Type modelPropertyType = this.ModelProperty.PropertyType;
		Type viewPropertyType = this.ViewProperty.PropertyType;

		if (modelPropertyType != viewPropertyType

			// Early out for object type bindings, which obviously cannot convert both ways.
			&& modelPropertyType != typeof(object))
		{
			if (!modelPropertyType.IsAssignableTo(viewPropertyType)
				|| !viewPropertyType.IsAssignableTo(modelPropertyType))
			{
				this.Converter = Studio.Markup.GetConverter(modelPropertyType, viewPropertyType);
			}
		}

		this.PushModelToView();
	}

	public void Dispose()
	{
		this.IsAttached = false;

		if (this.Model is INotifyPropertyChanged notifyObject)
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

		if (property != null && property != this.ViewProperty)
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
		if (e.PropertyName != this.ViewProperty.Name)
			return;

		if (this.ModelProperty?.CanWrite == true)
		{
			this.PushViewToModel();
		}
	}

	private void OnModelPropertyChanged(object? sender, PropertyChangedEventArgs e)
	{
		if (e.PropertyName != this.ModelPropertyName)
			return;

		if (sender != this.Model)
			return;

		this.PushModelToView();
	}

	private void PushModelToView()
	{
		if(this.ModelProperty == null || this.ViewProperty == null || this.blockReentry)
			return;

		try
		{
			this.blockReentry = true;
			object? value = this.ModelProperty.GetValue(this.Model);

			if (this.Converter != null)
				value = this.Converter.Convert(value, this.ViewProperty.PropertyType);

			this.ViewProperty.SetValue(this.view, value);
			this.blockReentry = false;
		}
		catch(Exception ex)
		{
			Studio.Log.Error(ex, $"Error pushing model value to view for binding: ${this.ModelPropertyName} on object: {this.view}");
		}
	}

	private void PushViewToModel()
	{
		if(this.ModelProperty == null || this.ViewProperty == null || this.blockReentry)
			return;

		try
		{
			object? newValue = this.ViewProperty.GetValue(this.view);
			object? oldValue = this.ModelProperty.GetValue(this.Model);

			if (oldValue == newValue)
				return;

			this.blockReentry = true;

			if (this.Converter != null)
				newValue = this.Converter.Convert(newValue, this.ModelProperty.PropertyType);

			this.ModelProperty.SetValue(this.Model, newValue);
			this.blockReentry = false;
		}
		catch(Exception ex)
		{
			Studio.Log.Error(ex, $"Error pushing view value to model for binding: ${this.ModelPropertyName} on object: {this.view}");
		}
	}
}