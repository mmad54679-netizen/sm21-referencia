// namespace: GooglePlayGames.Native.Cwrapper
// kind: class
// source: dump.cs lines 566243-566281

internal static class Player // TypeDefIndex: 11365
{
	// Methods

	// RVA: 0x2886D60 Offset: 0x2886D60 VA: 0x2886D60
	internal static extern IntPtr Player_CurrentLevel(HandleRef self) { }

	// RVA: 0x2886DE0 Offset: 0x2886DE0 VA: 0x2886DE0
	internal static extern UIntPtr Player_Name(HandleRef self, [In] [Out] byte[] out_arg, UIntPtr out_size) { }

	// RVA: 0x2886E80 Offset: 0x2886E80 VA: 0x2886E80
	internal static extern void Player_Dispose(HandleRef self) { }

	// RVA: 0x2886F00 Offset: 0x2886F00 VA: 0x2886F00
	internal static extern UIntPtr Player_AvatarUrl(HandleRef self, Types.ImageResolution resolution, [In] [Out] byte[] out_arg, UIntPtr out_size) { }

	// RVA: 0x2886FB0 Offset: 0x2886FB0 VA: 0x2886FB0
	internal static extern ulong Player_LastLevelUpTime(HandleRef self) { }

	// RVA: 0x2887030 Offset: 0x2887030 VA: 0x2887030
	internal static extern UIntPtr Player_Title(HandleRef self, [In] [Out] byte[] out_arg, UIntPtr out_size) { }

	// RVA: 0x28870D0 Offset: 0x28870D0 VA: 0x28870D0
	internal static extern ulong Player_CurrentXP(HandleRef self) { }

	// RVA: 0x2887150 Offset: 0x2887150 VA: 0x2887150
	internal static extern bool Player_Valid(HandleRef self) { }

	// RVA: 0x28871D8 Offset: 0x28871D8 VA: 0x28871D8
	internal static extern bool Player_HasLevelInfo(HandleRef self) { }

	// RVA: 0x2887260 Offset: 0x2887260 VA: 0x2887260
	internal static extern IntPtr Player_NextLevel(HandleRef self) { }

	// RVA: 0x28872E0 Offset: 0x28872E0 VA: 0x28872E0
	internal static extern UIntPtr Player_Id(HandleRef self, [In] [Out] byte[] out_arg, UIntPtr out_size) { }
}

// Namespace: GooglePlayGames.Native.Cwrapper
