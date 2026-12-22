using System.Collections.Generic;

namespace Trainer_v5.Experimental
{
	internal static class ExperimentalToggles
	{
		public static ToggleKey[] Keys()
		{
			return new ToggleKey[0];
		}

		public static void TurnOffAll(Dictionary<string, bool> settings)
		{
			if (settings == null)
			{
				return;
			}

			foreach (ToggleKey key in Keys())
			{
				settings.Set(key, false);
			}
		}
	}
}
