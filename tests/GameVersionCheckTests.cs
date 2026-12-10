using System.Reflection;
using Xunit;

namespace Trainer_v5.Tests
{
	public class GameVersionCheckTests
	{
		[Fact]
		public void TargetMatchesTheVendoredAssemblyConstants()
		{
			Assert.Equal(GameVersionCheck.TargetTypeInt, ConstantOf("Type"));
			Assert.Equal(GameVersionCheck.TargetMajor, ConstantOf("Major"));
			Assert.Equal(GameVersionCheck.TargetMinor, ConstantOf("Minor"));
			Assert.Equal(GameVersionCheck.TargetRevision, ConstantOf("Revision"));
			Assert.Equal(GameVersionCheck.TargetText,
				"Beta " + GameVersionCheck.TargetMajor + "." + GameVersionCheck.TargetMinor + "." + GameVersionCheck.TargetRevision);
		}

		[Fact]
		public void OnlyTheExactTargetMatches()
		{
			const int type = GameVersionCheck.TargetTypeInt;
			const int major = GameVersionCheck.TargetMajor;
			const int minor = GameVersionCheck.TargetMinor;
			const int revision = GameVersionCheck.TargetRevision;

			Assert.True(GameVersionCheck.IsTarget(type, major, minor, revision));
			Assert.False(GameVersionCheck.IsTarget(type, major, minor, revision + 1));
			Assert.False(GameVersionCheck.IsTarget(type, major, minor + 1, revision));
			Assert.False(GameVersionCheck.IsTarget(type, major + 1, minor, revision));
			Assert.False(GameVersionCheck.IsTarget(type + 1, major, minor, revision));
		}

		private static int ConstantOf(string name)
		{
			var field = typeof(Versioning).GetField(name, BindingFlags.Public | BindingFlags.Static);
			return (int)field.GetRawConstantValue();
		}
	}
}
