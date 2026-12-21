using System;
using System.Runtime.InteropServices;

namespace GooglePlayGames.Native.Cwrapper;

internal static class Player
{
	[PreserveSig]
	internal static extern IntPtr Player_CurrentLevel(HandleRef self);

	[PreserveSig]
	internal static extern UIntPtr Player_Name(HandleRef self, [In][Out] byte[] out_arg, UIntPtr out_size);

	[PreserveSig]
	internal static extern void Player_Dispose(HandleRef self);

	[PreserveSig]
	internal static extern UIntPtr Player_AvatarUrl(HandleRef self, Types.ImageResolution resolution, [In][Out] byte[] out_arg, UIntPtr out_size);

	[PreserveSig]
	internal static extern ulong Player_LastLevelUpTime(HandleRef self);

	[PreserveSig]
	internal static extern UIntPtr Player_Title(HandleRef self, [In][Out] byte[] out_arg, UIntPtr out_size);

	[PreserveSig]
	internal static extern ulong Player_CurrentXP(HandleRef self);

	[PreserveSig]
	internal static extern bool Player_Valid(HandleRef self);

	[PreserveSig]
	internal static extern bool Player_HasLevelInfo(HandleRef self);

	[PreserveSig]
	internal static extern IntPtr Player_NextLevel(HandleRef self);

	[PreserveSig]
	internal static extern UIntPtr Player_Id(HandleRef self, [In][Out] byte[] out_arg, UIntPtr out_size);
}
