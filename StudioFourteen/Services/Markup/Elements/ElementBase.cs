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

public abstract partial class ElementBase : StackableProperties, IDisposable
{
	public static readonly Dictionary<Guid, ElementBase> AllElements = new();

	private readonly List<ValueBinding> bindings = new();
	private readonly List<ElementBase> children = new();
	private Resource? templateResource;
	private XmlElement? xmlElement;

	public ElementBase? Parent { get; private set; }
	public bool IsInitialized { get; private set; } = false;
	public Resources? Resources { get; set; }
	public bool Debug { get; set; } = false;

	public IReadOnlyCollection<ElementBase> Children => this.children.AsReadOnly();
	public Guid Guid { get; init; } = Guid.NewGuid();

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
				this.PushProperty(this, property, stringValue, false);
			}
		}

		if (element.HasChildNodes)
		{
			foreach(object? childNode in element.ChildNodes)
			{
				if (childNode is XmlElement childXmlElement)
				{
					ElementBase childElement = Studio.Markup.Parse(childXmlElement, this);
					this.children.Add(childElement);
				}
			}

			this.Resources = this.GetChild<Resources>();
		}
	}

	public void AddChild(ElementBase element)
	{
		if (element.Parent == this)
		{
			Studio.Log.Warning("Attempt to add child that is already a child of this element");
			return;
		}

		if (element.Parent != null)
		{
			element.Parent.children.Remove(element);
		}

		element.Parent = this;
		this.children.Add(element);

		if (this.IsInitialized)
		{
			element.Initialize(this);
		}
	}

	public void DisposeChild(ElementBase element)
	{
		element.Parent = null;
		this.children.Remove(element);
		element.Dispose();
	}

	public void RemoveAllChildren()
	{
		foreach(ElementBase child in this.children)
		{
			child.Parent = null;
			child.Dispose();
		}

		this.children.Clear();
	}

	public ElementBase? GetChild(int index)
	{
		if (index < 0 || index >= this.children.Count)
			return null;

		return this.children[index];
	}

	public virtual void Initialize(ElementBase? parent)
	{
		if (parent == null && this is not Window)
			throw new Exception("Attempt to initialize a child element without setting a valid parent!");

		if (ElementBase.AllElements.ContainsKey(this.Guid))
		{
			if (ElementBase.AllElements[this.Guid] != this)
			{
				throw new Exception("Guid collision!");
			}
		}
		else
		{
			ElementBase.AllElements.Add(this.Guid, this);
		}

		this.IsInitialized = true;
		this.Parent = parent;

		foreach(ElementBase element in this.children)
		{
			element.Initialize(this);
		}

		this.ApplyTemplate();

		foreach(ValueBinding binding in this.bindings)
		{
			binding.Attach();
		}
	}

	public ElementBase? GetChild(string name)
	{
		foreach(ElementBase element in this.children)
		{
			if (element.Name == name)
			{
				return element;
			}
		}

		return null;
	}

	public T? GetDescendant<T>(string? name = null)
		where T : ElementBase
	{
		foreach(ElementBase childElement in this.children)
		{
			if (name == null || childElement.Name == name)
			{
				if (childElement is T tElement)
				{
					return tElement;
				}
			}

			T? childResult = childElement.GetDescendant<T>(name);
			if (childResult != null)
				return childResult;
		}

		return null;
	}

	public List<T> GetDescendants<T>(string? name = null)
		where T : ElementBase
	{
		List<T> results = new();
		this.GetDescendants<T>(ref results, name);
		return results;
	}

	public void GetDescendants<T>(ref List<T> results, string? name = null)
		where T : ElementBase
	{
		foreach(ElementBase childElement in this.children)
		{
			if (name == null || childElement.Name == name)
			{
				if (childElement is T tElement)
				{
					results.Add(tElement);
				}
			}

			childElement.GetDescendants<T>(ref results, name);
		}
	}

	public T? GetChild<T>()
		where T : ElementBase
	{
		foreach(ElementBase element in this.children)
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
		foreach(ElementBase element in this.children)
		{
			if (element is T tElement)
			{
				results.Add(tElement);
			}
		}

		return results;
	}

	public T? GetAncestor<T>()
		where T : notnull
	{
		if (this is T tParent)
			return tParent;

		if (this.Parent != null)
		{
			return this.Parent.GetAncestor<T>();
		}

		return default;
	}

	public Resource? GetResource(string name)
	{
		if (!this.IsInitialized)
			throw new Exception($"Attempt to get resource from uninitialized element {this}");

		if (this.Resources != null)
		{
			Resource? resource = this.Resources.FindResource(name);
			if (resource != null)
				return resource;
		}

		if (this.Parent != null)
			return this.Parent.GetResource(name);

		if (this is not Window)
			throw new Exception($"Element {this}  missing parent!");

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
		foreach(ElementBase child in this.children)
		{
			child.Dispose();
		}

		this.children.Clear();

		foreach(ValueBinding binding in this.bindings)
		{
			binding.Dispose();
		}

		ElementBase.AllElements.Remove(this.Guid);
		this.IsInitialized = false;
	}

	public void ApplyTemplate()
	{
		string? templateName = this.Template;
		if (string.IsNullOrEmpty(templateName))
			templateName = this.DefaultTemplate;

		if (!string.IsNullOrEmpty(templateName))
		{
			this.templateResource?.Changed -= this.OnTemplateResourceChanged;

			this.templateResource = this.GetResource(templateName);
			Template? template = this.templateResource?.Value as Template;
			if (this.templateResource == null || template == null)
				throw new Exception($"Failed to find template: {templateName}");

			this.templateResource.Changed += this.OnTemplateResourceChanged;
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

	public override string ToString()
	{
		if (this.Name != null)
			return $"{this.Name} [{this.GetType().Name}] ({this.Guid})";

		return $"{this.GetType().Name} ({this.Guid})";
	}

	protected virtual void OnApplyTemplate(Template template)
	{
		List<Setter> setters = template.GetChildren<Setter>();
		foreach(Setter setter in setters)
		{
			if (string.IsNullOrEmpty(setter.Condition))
			{
				setter.Apply(this, true);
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

		foreach(ElementBase child in this.children)
		{
			child.OnDataContextChanged(child.DataContext);
		}
	}

	private void OnTemplateResourceChanged(Resource sender)
	{
		if (sender.Value is Template newTemplate)
		{
			this.OnApplyTemplate(newTemplate);
		}
	}
}