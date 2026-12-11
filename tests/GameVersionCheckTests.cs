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
			Assert.Equal(GameVersionCheck.TargetText, "Beta " + GameVersionCheck.TargetMajor + "." + GameVersionCheck.TargetMinor);
		}

		[Fact]
		public void OnlyTheTargetMajorAndMinorMatch()
		{
			const int type = GameVersionCheck.TargetTypeInt;
			const int major = GameVersionCheck.TargetMajor;
			const int minor = GameVersionCheck.TargetMinor;

			Assert.True(GameVersionCheck.IsTarget(type, major, minor));
			Assert.False(GameVersionCheck.IsTarget(type, major, minor + 1));
			Assert.False(GameVersionCheck.IsTarget(type, major + 1, minor));
			Assert.False(GameVersionCheck.IsTarget(type + 1, major, minor));
		}

		private static int ConstantOf(string name)
		{
			var field = typeof(Versioning).GetField(name, BindingFlags.Public | BindingFlags.Static);
			return (int)field.GetRawConstantValue();
		}
	}
}
