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
using System.Xml;
using System.Reflection;
using System.Collections.Generic;
using CommunityToolkit.Mvvm.ComponentModel;
using StudioFourteen.Scene;
using StudioFourteen.Services.Markup.Motion;

public abstract partial class ElementBase : StackableProperties, IDisposable
{
	private readonly List<ValueBinding> bindings = new();
	private XmlElement? xmlElement;

	public ElementBase? Parent { get; set; }
	public List<ElementBase> Children { get; init; } = new();
	public bool IsInitialized { get; private set; } = false;
	public Resources? Resources { get; set; }
	public bool Debug { get; set; } = false;

	[ObservableProperty] public partial string? Name { get; set; }
	[ObservableProperty] public partial string? Template { get; set; }
	[ObservableProperty] public partial object? DataContext { get; set; }

	protected virtual string? DefaultTemplate => null;

	public virtual void Parse(XmlElement element)
	{
		this.xmlElement = element;

		foreach(XmlAttribute attribute in element.Attributes)
		{
			PropertyInfo? property = this.GetType().GetProperty(attribute.Name);
			if (property == null)
				throw new Exception($"Invalid attribute: {attribute.Name} on element: {element.Name}");

			string stringValue = attribute.Value;
			Type targetType = property.PropertyType;

			if (stringValue.StartsWith('$'))
			{
				ValueBinding binding = new(targetType, stringValue.TrimStart('$'), property, this);
				this.bindings.Add(binding);
			}
			else
			{
				if (targetType.IsAssignableTo(typeof(string)))
				{
					property.SetValue(this, stringValue);
				}
				else
				{
					object? value = Studio.Markup.Parse(stringValue, targetType);
					property.SetValue(this, value);
				}
			}
		}

		if (element.HasChildNodes)
		{
			foreach(object? childNode in element.ChildNodes)
			{
				if (childNode is XmlElement childXmlElement)
				{
					ElementBase childElement = Studio.Markup.Parse(childXmlElement, this);
					this.Children.Add(childElement);
				}
			}

			this.Resources = this.GetChild<Resources>();
		}
	}

	public void AddChild(ElementBase element)
	{
		if (element.Parent == this)
			return;

		element.Parent = this;
		this.Children.Add(element);

		if (this.IsInitialized)
		{
			element.Initialize();
		}
	}

	public void RemoveChild(ElementBase element)
	{
		element.Parent = null;
		this.Children.Remove(element);
	}

	public virtual void Initialize()
	{
		this.IsInitialized = true;

		foreach(ElementBase element in this.Children)
		{
			element.Initialize();
		}

		this.ApplyTemplate();

		foreach(ValueBinding binding in this.bindings)
		{
			binding.Attach();
		}
	}

	public ElementBase? GetChild(string name)
	{
		foreach(ElementBase element in this.Children)
		{
			if (element.Name == name)
			{
				return element;
			}
		}

		return null;
	}

	public T? GetDescendant<T>()
		where T : ElementBase
	{
		if (this is T tElement)
			return tElement;

		foreach(ElementBase childElement in this.Children)
		{
			T? childResult = childElement.GetDescendant<T>();
			if (childResult != null)
				return childResult;
		}

		return null;
	}

	/// <summary>
	/// Gets the first child of a given type.
	/// </summary>
	/// <typeparam name="T">the type of child to get.</typeparam>
	/// <returns>the child if found, or null.</returns>
	public T? GetChild<T>()
		where T : ElementBase
	{
		foreach(ElementBase element in this.Children)
		{
			if (element is T tElement)
			{
				return tElement;
			}
		}

		return null;
	}

	public List<T> GetChildren<T>()
		where T : ElementBase
	{
		List<T> results = new();
		foreach(ElementBase element in this.Children)
		{
			if (element is T tElement)
			{
				results.Add(tElement);
			}
		}

		return results;
	}

	/// <summary>
	/// Recursively searches the hierarchy for an element of the specified type.
	/// </summary>
	/// <typeparam name="T">the type of child to search for.</typeparam>
	/// <returns>the child, if found, or null.</returns>
	public T? FindChild<T>()
		where T : ElementBase
	{
		if (this is T tSelf)
			return tSelf;

		foreach(ElementBase element in this.Children)
		{
			T? tChild = element.FindChild<T>();
			if (tChild != null)
				return tChild;
		}

		return null;
	}

	public T? GetResource<T>(string name)
		where T : ElementBase
	{
		ElementBase? element = this.GetResource(name);
		if (element is T tElement)
			return tElement;

		return null;
	}

	public ElementBase? GetResource(string name)
	{
		if (this.Resources != null)
		{
			ElementBase? resource = this.Resources.FindResource(name);
			if (resource != null)
				return resource;
		}

		if (this.Parent != null)
			return this.Parent.GetResource(name);

		return null;
	}

	public ElementBase Duplicate()
	{
		if (this.xmlElement == null)
			throw new Exception("Cannot duplicate an element that is not loaded");

		return Studio.Markup.Parse(this.xmlElement);
	}

	public virtual void Dispose()
	{
		foreach(ElementBase child in this.Children)
		{
			child.Dispose();
		}

		this.Children.Clear();
	}

	public void ApplyTemplate()
	{
		string? templateName = this.Template;
		if (string.IsNullOrEmpty(templateName))
			templateName = this.DefaultTemplate;

		if (!string.IsNullOrEmpty(templateName))
		{
			Template? template = this.GetResource<Template>(templateName);
			if (template == null)
				throw new Exception($"Failed to find template: {templateName}");

			this.OnApplyTemplate(template);
		}
	}

	public ValueBinding? GetBinding(PropertyInfo property)
	{
		foreach(ValueBinding binding in this.bindings)
		{
			if (binding.ViewProperty == property)
			{
				return binding;
			}
		}

		return null;
	}

	protected virtual void OnApplyTemplate(Template template)
	{
		List<Setter> setters = template.GetChildren<Setter>();
		foreach(Setter setter in setters)
		{
			if (string.IsNullOrEmpty(setter.Condition))
			{
				setter.Apply(this);
			}
		}
	}

	partial void OnDataContextChanged(object? value)
	{
		foreach(ValueBinding binding in this.bindings)
		{
			binding.Dispose();
			binding.Attach();
		}
	}
}