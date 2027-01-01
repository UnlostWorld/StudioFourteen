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

namespace StudioFourteen.Services.Markup.ValueConverters;

using System;

public abstract class ValueConverter
{
	public abstract bool CanConvert(Type fromType, Type toType);
	public abstract object? Convert(object? value, Type targetType);
}

public abstract class ValueConverterBase<TFrom, TTo> : ValueConverter
{
	public sealed override bool CanConvert(Type fromType, Type toType)
	{
		Studio.Log.Information($"Can convert? {fromType} {toType}");
		return (fromType == typeof(TFrom) && toType == typeof(TTo))
			|| (fromType == typeof(TTo) && toType == typeof(TFrom));
	}

	public sealed override object? Convert(object? value, Type targetType)
	{
		if (targetType == typeof(TTo))
		{
			TFrom? from = (TFrom?)value;
			return this.Convert(from);
		}
		else if (targetType == typeof(TFrom))
		{
			TTo? from = (TTo?)value;
			return this.Convert(from);
		}

		return null;
	}

	protected abstract TTo? Convert(TFrom? from);
	protected abstract TFrom? Convert(TTo? from);
}