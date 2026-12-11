namespace Trainer_v5
{
	// Compares the running game's Versioning.CurrentVersion (a runtime struct, so DLL and Workshop builds read the
	// same value) with the vendored target. Diagnostic only: a mismatch is logged and never blocks anything.
	// Compares type, major and minor, the same detail as the game's SWINC* symbols; a revision is a patch of that target.
	internal static class GameVersionCheck
	{
		public const int TargetTypeInt = 2;
#if SWINCBETA2
		public const int TargetMajor = 2;
		public const int TargetMinor = 0;
		public const string TargetText = "Beta 2.0";
#else
		public const int TargetMajor = 1;
		public const int TargetMinor = 8;
		public const string TargetText = "Beta 1.8";
#endif

		public static bool IsTarget(int typeInt, int major, int minor)
		{
			return typeInt == TargetTypeInt && major == TargetMajor && minor == TargetMinor;
		}

		public static string Describe(string running, bool isTarget)
		{
			if (isTarget)
				return "Game version " + running + " matches the version this trainer was built for.";

			return "Game version " + running + " differs from the version this trainer was built for (" + TargetText
				+ "). The trainer keeps running; some features may misbehave until it is updated.";
		}

		public static string Running()
		{
			return Versioning.CurrentVersion.SimpleVersion();
		}

		public static bool RunningIsTarget()
		{
			Versioning.Version running = Versioning.CurrentVersion;
			return IsTarget(running.TypeInt, running.Major, running.Minor);
		}

		public static void LogRunningVersion()
		{
			Describe(Running(), RunningIsTarget()).Log();
		}
	}
}
