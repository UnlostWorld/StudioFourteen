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
using CommunityToolkit.Mvvm.ComponentModel;

public partial class Grid : UiElement
{
	[ObservableProperty] public partial List<Size> Rows { get; set; } = new();
	[ObservableProperty] public partial List<Size> Columns { get; set; } = new() { Size.Expand, };

	public override Vector2 GetDesiredSize(Vector2 layoutSize)
	{
		float[] columns = GetSizes(this.Columns, this.LayoutSize.X);
		float[] rows = GetSizes(this.Rows, this.LayoutSize.Y);

		Vector2 childMaxSize = this.LayoutSize;

		int column = 0;
		int row = 0;
		float columnX = 0;
		float rowY = 0;
		float rowHeight = 0;
		foreach(ElementBase element in this.Children)
		{
			if (element is UiElement uiElement)
			{
				childMaxSize.X = columns[column];

				// Any unspecified rows are just treated as 'shrink'
				if (row < rows.Length)
				{
					childMaxSize.Y = rows[row];
				}
				else
				{
					childMaxSize.Y = this.layoutSize.Y;
				}

				Vector2 childDesiredSize = uiElement.GetDesiredSize(childMaxSize);

				if (row >= this.Rows.Count || this.Rows[row].IsShrink)
				{
					rowHeight = MathF.Max(rowHeight, childDesiredSize.Y + uiElement.Margin.Vertical);
				}
				else
				{
					rowHeight = rows[row];
				}

				columnX += columns[column];
				column++;
				if (column >= this.Columns.Count)
				{
					column = 0;
					columnX = 0;
					rowY += rowHeight;
					rowHeight = 0;
					row++;
				}
			}
		}

		return new(layoutSize.X, rowY);

		////return base.GetDesiredSize(layoutSize);
	}

	public override void Layout(Vector2 position, Vector2 maxSize)
	{
		base.Layout(position, maxSize);

		if (this.Visibility == Visibilities.Collapsed)
			return;

		float[] columns = GetSizes(this.Columns, this.LayoutSize.X);
		float[] rows = GetSizes(this.Rows, this.LayoutSize.Y);

		Vector2 childPosition = this.LayoutPosition;
		Vector2 childMaxSize = this.LayoutSize;

		int column = 0;
		int row = 0;
		float columnX = 0;
		float rowY = 0;
		float rowHeight = 0;
		foreach(ElementBase element in this.Children)
		{
			if (element is UiElement uiElement)
			{
				childPosition.X = this.layoutPosition.X + columnX;
				childPosition.Y = this.layoutPosition.Y + rowY;

				childMaxSize.X = columns[column];

				// Any unspecified rows are just treated as 'shrink'
				if (row < rows.Length)
				{
					childMaxSize.Y = rows[row];
				}
				else
				{
					childMaxSize.Y = this.layoutSize.Y;
				}

				uiElement.Layout(childPosition, childMaxSize);

				if (row >= this.Rows.Count || this.Rows[row].IsShrink)
				{
					rowHeight = MathF.Max(rowHeight, uiElement.LayoutSize.Y + uiElement.Margin.Vertical);
				}
				else
				{
					rowHeight = rows[row];
				}

				columnX += columns[column];
				column++;
				if (column >= this.Columns.Count)
				{
					column = 0;
					columnX = 0;
					rowY += rowHeight;
					rowHeight = 0;
					row++;
				}
			}
		}
	}

	private static float[] GetSizes(List<Size> sizes, float maxTotal)
	{
		float[] values = new float[sizes.Count];

		// Set the values of fixed width sizes, count the number of expanding sizes
		// and divide the unused remainder amongst them.
		float remainingMax = maxTotal;
		int numberOfExpanding = 0;
		for(int i = 0; i < sizes.Count; i++)
		{
			if (sizes[i].IsValue)
			{
				values[i] = sizes[i].Value;
				remainingMax -= sizes[i].Value;
			}
			else if (sizes[i].IsExpand)
			{
				numberOfExpanding++;
			}
		}

		float expandingValue = remainingMax / numberOfExpanding;
		for(int i = 0; i < sizes.Count; i++)
		{
			if (sizes[i].IsExpand)
			{
				values[i] = expandingValue;
			}
		}

		return values;
	}
}