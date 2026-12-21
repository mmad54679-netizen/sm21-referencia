using System;
using System.Runtime.InteropServices;

namespace GooglePlayGames.Native.Cwrapper;

internal static class ScorePage
{
	[PreserveSig]
	internal static extern void ScorePage_Dispose(HandleRef self);

	[PreserveSig]
	internal static extern Types.LeaderboardTimeSpan ScorePage_TimeSpan(HandleRef self);

	[PreserveSig]
	internal static extern UIntPtr ScorePage_LeaderboardId(HandleRef self, [In][Out] byte[] out_arg, UIntPtr out_size);

	[PreserveSig]
	internal static extern Types.LeaderboardCollection ScorePage_Collection(HandleRef self);

	[PreserveSig]
	internal static extern Types.LeaderboardStart ScorePage_Start(HandleRef self);

	[PreserveSig]
	internal static extern bool ScorePage_Valid(HandleRef self);

	[PreserveSig]
	internal static extern bool ScorePage_HasPreviousScorePage(HandleRef self);

	[PreserveSig]
	internal static extern bool ScorePage_HasNextScorePage(HandleRef self);

	[PreserveSig]
	internal static extern IntPtr ScorePage_PreviousScorePageToken(HandleRef self);

	[PreserveSig]
	internal static extern IntPtr ScorePage_NextScorePageToken(HandleRef self);

	[PreserveSig]
	internal static extern UIntPtr ScorePage_Entries_Length(HandleRef self);

	[PreserveSig]
	internal static extern IntPtr ScorePage_Entries_GetElement(HandleRef self, UIntPtr index);

	[PreserveSig]
	internal static extern void ScorePage_Entry_Dispose(HandleRef self);

	[PreserveSig]
	internal static extern UIntPtr ScorePage_Entry_PlayerId(HandleRef self, [In][Out] byte[] out_arg, UIntPtr out_size);

	[PreserveSig]
	internal static extern ulong ScorePage_Entry_LastModified(HandleRef self);

	[PreserveSig]
	internal static extern IntPtr ScorePage_Entry_Score(HandleRef self);

	[PreserveSig]
	internal static extern bool ScorePage_Entry_Valid(HandleRef self);

	[PreserveSig]
	internal static extern ulong ScorePage_Entry_LastModifiedTime(HandleRef self);

	[PreserveSig]
	internal static extern bool ScorePage_ScorePageToken_Valid(HandleRef self);

	[PreserveSig]
	internal static extern void ScorePage_ScorePageToken_Dispose(HandleRef self);
}
