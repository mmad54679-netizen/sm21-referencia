// namespace: GooglePlayGames.Native.Cwrapper
// kind: class
// source: dump.cs lines 564866-564913

internal static class Achievement // TypeDefIndex: 11302
{
	// Methods

	// RVA: 0x28796F8 Offset: 0x28796F8 VA: 0x28796F8
	internal static extern uint Achievement_TotalSteps(HandleRef self) { }

	// RVA: 0x2879778 Offset: 0x2879778 VA: 0x2879778
	internal static extern UIntPtr Achievement_Description(HandleRef self, [In] [Out] byte[] out_arg, UIntPtr out_size) { }

	// RVA: 0x2879818 Offset: 0x2879818 VA: 0x2879818
	internal static extern void Achievement_Dispose(HandleRef self) { }

	// RVA: 0x2879898 Offset: 0x2879898 VA: 0x2879898
	internal static extern UIntPtr Achievement_UnlockedIconUrl(HandleRef self, [In] [Out] byte[] out_arg, UIntPtr out_size) { }

	// RVA: 0x2879938 Offset: 0x2879938 VA: 0x2879938
	internal static extern ulong Achievement_LastModifiedTime(HandleRef self) { }

	// RVA: 0x28799B8 Offset: 0x28799B8 VA: 0x28799B8
	internal static extern UIntPtr Achievement_RevealedIconUrl(HandleRef self, [In] [Out] byte[] out_arg, UIntPtr out_size) { }

	// RVA: 0x2879A58 Offset: 0x2879A58 VA: 0x2879A58
	internal static extern uint Achievement_CurrentSteps(HandleRef self) { }

	// RVA: 0x2879AD8 Offset: 0x2879AD8 VA: 0x2879AD8
	internal static extern Types.AchievementState Achievement_State(HandleRef self) { }

	// RVA: 0x2879B58 Offset: 0x2879B58 VA: 0x2879B58
	internal static extern bool Achievement_Valid(HandleRef self) { }

	// RVA: 0x2879BE0 Offset: 0x2879BE0 VA: 0x2879BE0
	internal static extern ulong Achievement_LastModified(HandleRef self) { }

	// RVA: 0x2879C60 Offset: 0x2879C60 VA: 0x2879C60
	internal static extern ulong Achievement_XP(HandleRef self) { }

	// RVA: 0x2879CE0 Offset: 0x2879CE0 VA: 0x2879CE0
	internal static extern Types.AchievementType Achievement_Type(HandleRef self) { }

	// RVA: 0x2879D60 Offset: 0x2879D60 VA: 0x2879D60
	internal static extern UIntPtr Achievement_Id(HandleRef self, [In] [Out] byte[] out_arg, UIntPtr out_size) { }

	// RVA: 0x2879E00 Offset: 0x2879E00 VA: 0x2879E00
	internal static extern UIntPtr Achievement_Name(HandleRef self, [In] [Out] byte[] out_arg, UIntPtr out_size) { }
}

// Namespace: GooglePlayGames.Native.Cwrapper
