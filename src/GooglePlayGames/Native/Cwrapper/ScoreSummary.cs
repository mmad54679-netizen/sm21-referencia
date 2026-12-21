using System;
using System.Runtime.InteropServices;

namespace GooglePlayGames.Native.Cwrapper;

internal static class ScoreSummary
{
	[PreserveSig]
	internal static extern ulong ScoreSummary_ApproximateNumberOfScores(HandleRef self);

	[PreserveSig]
	internal static extern Types.LeaderboardTimeSpan ScoreSummary_TimeSpan(HandleRef self);

	[PreserveSig]
	internal static extern UIntPtr ScoreSummary_LeaderboardId(HandleRef self, [In][Out] char[] out_arg, UIntPtr out_size);

	[PreserveSig]
	internal static extern Types.LeaderboardCollection ScoreSummary_Collection(HandleRef self);

	[PreserveSig]
	internal static extern bool ScoreSummary_Valid(HandleRef self);

	[PreserveSig]
	internal static extern IntPtr ScoreSummary_CurrentPlayerScore(HandleRef self);

	[PreserveSig]
	internal static extern void ScoreSummary_Dispose(HandleRef self);
}
