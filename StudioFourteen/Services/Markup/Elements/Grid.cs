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
using CommunityToolkit.Mvvm.ComponentModel;

public partial class Grid : UiElement
{
	[ObservableProperty] public partial int Rows { get; set; } = 1;
	[ObservableProperty] public partial int Columns { get; set; } = 1;

	public override void Layout(Vector2 position, Vector2 maxSize)
	{
		base.Layout(position, maxSize);

		Vector2 childPosition = this.LayoutPosition;
		Vector2 childMaxSize = new (this.LayoutSize.X / this.Columns, this.LayoutSize.Y / this.Rows);

		int column = 0;
		int row = 0;
		float height = 0;
		float rowHeight = 0;
		foreach(ElementBase element in this.Children)
		{
			if (element is UiElement uiElement)
			{
				childPosition.X = this.layoutPosition.X + (childMaxSize.X * column);
				childPosition.Y = this.layoutPosition.Y + (childMaxSize.Y * row);

				uiElement.Layout(childPosition, childMaxSize);
				rowHeight = MathF.Max(rowHeight, uiElement.LayoutSize.Y);

				column++;
				if (column > this.Columns)
				{
					column = 0;
					height += rowHeight;
					rowHeight = 0;
					row++;
				}
			}
		}

		if (column == this.Columns)
			height += rowHeight;

		this.layoutSize.Y = height;
	}

	public override void Draw(DrawContext context)
	{
		base.Draw(context);

		foreach(ElementBase element in this.Children)
		{
			if (element is UiElement uiElement)
			{
				uiElement.Draw(context);
			}
		}
	}
}