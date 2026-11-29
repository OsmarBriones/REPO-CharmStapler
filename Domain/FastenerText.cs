namespace CharmStapler.Domain
{
	/// <summary>The sentence the player reads while holding the valuable, built from the settings in force.</summary>
	internal static class FastenerText
	{
		internal static string? Describe(bool blockingEnabled)
		{
			return blockingEnabled ? "Hits and shoves cannot knock what you hold out of your hands." : null;
		}
	}
}
