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
using System.Numerics;

public abstract class ElementBase
{
	protected Vector2 layoutPosition = Vector2.Zero;
	protected Vector2 layoutSize = Vector2.Zero;

	public Margin Margin { get; set; }
	public float Width { get; set; } = float.MaxValue;
	public float Height { get; set; } = float.MaxValue;

	public virtual void Parse(XmlElement element)
	{
		foreach(XmlAttribute attribute in element.Attributes)
		{
			PropertyInfo? property = this.GetType().GetProperty(attribute.Name);
			if (property == null)
				throw new Exception($"Invalid attribute: {attribute.Name} on element: {element.Name}");

			string stringValue = attribute.Value;
			Type targetType = property.PropertyType;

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

	public virtual void Layout(Vector2 position, Vector2 maxSize)
	{
		this.layoutPosition = position;
		this.layoutSize = new Vector2(
			MathF.Min(maxSize.X, this.Width),
			MathF.Min(maxSize.Y, this.Height));
	}

	public virtual void Draw(DrawContext context)
	{
	}
}