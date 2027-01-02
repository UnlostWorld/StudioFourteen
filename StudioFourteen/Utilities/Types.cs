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

namespace StudioFourteen.Utilities;

using System;
using System.Collections.Generic;

public static class Types
{
	public static List<Type> GetAllTypes<T>()
	{
		List<Type> results = new();
		Type[] allTypes = typeof(Types).Assembly.GetTypes();
		foreach(Type type in allTypes)
		{
			if (type.IsAbstract)
				continue;

			if (type.IsAssignableTo(typeof(T)))
			{
				results.Add(type);
			}
		}

		return results;
	}

	public static List<T> CreateInstancesOfAllTypes<T>()
		where T : class
	{
		List<T> results = new();
		List<Type> allTypes = Types.GetAllTypes<T>();
		foreach(Type type in allTypes)
		{
			T? instance = Activator.CreateInstance(type) as T;
			if (instance == null)
				throw new Exception($"Unable to create instance of type: {type} as {typeof(T)}");

			results.Add(instance);
		}

		return results;
	}
}