using System;
using System.Runtime.InteropServices;

namespace GooglePlayGames.Native.Cwrapper;

internal static class Leaderboard
{
	[PreserveSig]
	internal static extern UIntPtr Leaderboard_Name(HandleRef self, [In][Out] byte[] out_arg, UIntPtr out_size);

	[PreserveSig]
	internal static extern UIntPtr Leaderboard_Id(HandleRef self, [In][Out] byte[] out_arg, UIntPtr out_size);

	[PreserveSig]
	internal static extern UIntPtr Leaderboard_IconUrl(HandleRef self, [In][Out] byte[] out_arg, UIntPtr out_size);

	[PreserveSig]
	internal static extern void Leaderboard_Dispose(HandleRef self);

	[PreserveSig]
	internal static extern bool Leaderboard_Valid(HandleRef self);

	[PreserveSig]
	internal static extern Types.LeaderboardOrder Leaderboard_Order(HandleRef self);
}
