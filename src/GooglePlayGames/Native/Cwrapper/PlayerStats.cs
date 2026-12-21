using System.Runtime.InteropServices;

namespace GooglePlayGames.Native.Cwrapper;

internal static class PlayerStats
{
	[PreserveSig]
	internal static extern bool PlayerStats_Valid(HandleRef self);

	[PreserveSig]
	internal static extern void PlayerStats_Dispose(HandleRef self);

	[PreserveSig]
	internal static extern bool PlayerStats_HasAverageSessionLength(HandleRef self);

	[PreserveSig]
	internal static extern float PlayerStats_AverageSessionLength(HandleRef self);

	[PreserveSig]
	internal static extern bool PlayerStats_HasChurnProbability(HandleRef self);

	[PreserveSig]
	internal static extern float PlayerStats_ChurnProbability(HandleRef self);

	[PreserveSig]
	internal static extern bool PlayerStats_HasDaysSinceLastPlayed(HandleRef self);

	[PreserveSig]
	internal static extern int PlayerStats_DaysSinceLastPlayed(HandleRef self);

	[PreserveSig]
	internal static extern bool PlayerStats_HasNumberOfPurchases(HandleRef self);

	[PreserveSig]
	internal static extern int PlayerStats_NumberOfPurchases(HandleRef self);

	[PreserveSig]
	internal static extern bool PlayerStats_HasNumberOfSessions(HandleRef self);

	[PreserveSig]
	internal static extern int PlayerStats_NumberOfSessions(HandleRef self);

	[PreserveSig]
	internal static extern bool PlayerStats_HasSessionPercentile(HandleRef self);

	[PreserveSig]
	internal static extern float PlayerStats_SessionPercentile(HandleRef self);

	[PreserveSig]
	internal static extern bool PlayerStats_HasSpendPercentile(HandleRef self);

	[PreserveSig]
	internal static extern float PlayerStats_SpendPercentile(HandleRef self);
}
