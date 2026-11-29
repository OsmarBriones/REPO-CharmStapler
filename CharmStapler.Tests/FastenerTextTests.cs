using CharmStapler.Domain;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace CharmStapler.Tests
{
	[TestClass]
	public class FastenerTextTests
	{
		[TestMethod]
		public void Describe_UsesTheSettingsInForce1()
		{
			Assert.AreEqual(
				"Hits and shoves cannot knock what you hold out of your hands.",
				FastenerText.Describe(true));
		}

		[TestMethod]
		public void Describe_ShowsNothingWhenThePowerIsOff()
		{
			Assert.IsNull(FastenerText.Describe(false));
		}
	}
}
