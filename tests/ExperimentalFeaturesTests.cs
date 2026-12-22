using Trainer_v5.Experimental;
using Xunit;

namespace Trainer_v5.Tests
{
	[Collection(SettingsCollection.Name)]
	public class ExperimentalFeaturesTests
	{
		private static readonly string[] PromotedToggles = { "NoForgetfulSkillLoss", "AutoInstantPatent", "AutoInstantResearch", "AutoMaxFollowers" };

		[Fact]
		public void PromotedControlsAreRegularRows()
		{
			var toggles = SettingToggleRows.Create().ConvertAll(row => row.Key.Key);

			Assert.All(PromotedToggles, key => Assert.Single(toggles, toggle => toggle == key));
			Assert.Single(SettingActionRows.Create(), row => row.LocKey == "HireEmployees");
		}

		[Fact]
		public void OnlyTheUntestedControlsStayExperimental()
		{
			var experimental = new[] { "AmazingCompatibility", "QuietFire", "SkipOneHour", "SkipOneDay", "SkipToHour" };

			Assert.Empty(SettingToggleRows.CreateExperimental());
			Assert.Equal(experimental, SettingActionRows.CreateExperimental().ConvertAll(row => row.LocKey));
			Assert.All(experimental, key => Assert.DoesNotContain(SettingActionRows.Create(), row => row.LocKey == key));
		}

		[Fact]
		public void TurningExperimentalOffKeepsThePromotedToggles()
		{
			using (new SettingsSnapshot())
			{
				foreach (var key in PromotedToggles)
				{
					Helpers.Settings[key] = true;
				}

				ExperimentalToggles.TurnOffAll(Helpers.Settings);

				Assert.All(PromotedToggles, key => Assert.True(Helpers.Settings[key], key));
			}
		}
	}
}
