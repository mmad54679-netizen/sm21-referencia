using System;
using System.Runtime.InteropServices;

namespace GooglePlayGames.Native.Cwrapper;

internal static class Achievement
{
	[PreserveSig]
	internal static extern uint Achievement_TotalSteps(HandleRef self);

	[PreserveSig]
	internal static extern UIntPtr Achievement_Description(HandleRef self, [In][Out] byte[] out_arg, UIntPtr out_size);

	[PreserveSig]
	internal static extern void Achievement_Dispose(HandleRef self);

	[PreserveSig]
	internal static extern UIntPtr Achievement_UnlockedIconUrl(HandleRef self, [In][Out] byte[] out_arg, UIntPtr out_size);

	[PreserveSig]
	internal static extern ulong Achievement_LastModifiedTime(HandleRef self);

	[PreserveSig]
	internal static extern UIntPtr Achievement_RevealedIconUrl(HandleRef self, [In][Out] byte[] out_arg, UIntPtr out_size);

	[PreserveSig]
	internal static extern uint Achievement_CurrentSteps(HandleRef self);

	[PreserveSig]
	internal static extern Types.AchievementState Achievement_State(HandleRef self);

	[PreserveSig]
	internal static extern bool Achievement_Valid(HandleRef self);

	[PreserveSig]
	internal static extern ulong Achievement_LastModified(HandleRef self);

	[PreserveSig]
	internal static extern ulong Achievement_XP(HandleRef self);

	[PreserveSig]
	internal static extern Types.AchievementType Achievement_Type(HandleRef self);

	[PreserveSig]
	internal static extern UIntPtr Achievement_Id(HandleRef self, [In][Out] byte[] out_arg, UIntPtr out_size);

	[PreserveSig]
	internal static extern UIntPtr Achievement_Name(HandleRef self, [In][Out] byte[] out_arg, UIntPtr out_size);
}
