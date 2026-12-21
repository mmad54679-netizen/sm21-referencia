// namespace: GooglePlayGames.Native.Cwrapper
// kind: class
// source: dump.cs lines 565457-565489

internal static class Event // TypeDefIndex: 11332
{
	// Methods

	// RVA: 0x287EA2C Offset: 0x287EA2C VA: 0x287EA2C
	internal static extern ulong Event_Count(HandleRef self) { }

	// RVA: 0x287EAAC Offset: 0x287EAAC VA: 0x287EAAC
	internal static extern UIntPtr Event_Description(HandleRef self, [In] [Out] byte[] out_arg, UIntPtr out_size) { }

	// RVA: 0x287EB4C Offset: 0x287EB4C VA: 0x287EB4C
	internal static extern UIntPtr Event_ImageUrl(HandleRef self, [In] [Out] byte[] out_arg, UIntPtr out_size) { }

	// RVA: 0x287EBEC Offset: 0x287EBEC VA: 0x287EBEC
	internal static extern Types.EventVisibility Event_Visibility(HandleRef self) { }

	// RVA: 0x287EC6C Offset: 0x287EC6C VA: 0x287EC6C
	internal static extern UIntPtr Event_Id(HandleRef self, [In] [Out] byte[] out_arg, UIntPtr out_size) { }

	// RVA: 0x287ED0C Offset: 0x287ED0C VA: 0x287ED0C
	internal static extern bool Event_Valid(HandleRef self) { }

	// RVA: 0x287ED94 Offset: 0x287ED94 VA: 0x287ED94
	internal static extern void Event_Dispose(HandleRef self) { }

	// RVA: 0x287EE14 Offset: 0x287EE14 VA: 0x287EE14
	internal static extern IntPtr Event_Copy(HandleRef self) { }

	// RVA: 0x287EE94 Offset: 0x287EE94 VA: 0x287EE94
	internal static extern UIntPtr Event_Name(HandleRef self, [In] [Out] byte[] out_arg, UIntPtr out_size) { }
}

// Namespace: GooglePlayGames.Native.Cwrapper
