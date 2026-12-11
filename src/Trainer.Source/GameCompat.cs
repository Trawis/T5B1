using System.Collections.Generic;

namespace Trainer_v5
{
	// Game API members that differ between Beta 1 and Beta 2, selected by the SWINC* symbols the game's mod compiler defines.
	internal static class GameCompat
	{
		public static Dictionary<string, float> LeadSpecializations(Employee employee)
		{
#if SWINCBETA2
			return employee.LeadSpecialization;
#else
			return employee.LeadSpecializationFix;
#endif
		}
	}
}
