// namespace: GooglePlayGames.Native.Cwrapper
// kind: class
// source: dump.cs lines 566786-566827

internal static class RealTimeRoom // TypeDefIndex: 11386
{
	// Methods

	// RVA: 0x288CD28 Offset: 0x288CD28 VA: 0x288CD28
	internal static extern Types.RealTimeRoomStatus RealTimeRoom_Status(HandleRef self) { }

	// RVA: 0x288CDA8 Offset: 0x288CDA8 VA: 0x288CDA8
	internal static extern UIntPtr RealTimeRoom_Description(HandleRef self, [In] [Out] char[] out_arg, UIntPtr out_size) { }

	// RVA: 0x288CEF8 Offset: 0x288CEF8 VA: 0x288CEF8
	internal static extern uint RealTimeRoom_Variant(HandleRef self) { }

	// RVA: 0x288CF78 Offset: 0x288CF78 VA: 0x288CF78
	internal static extern ulong RealTimeRoom_CreationTime(HandleRef self) { }

	// RVA: 0x288CFF8 Offset: 0x288CFF8 VA: 0x288CFF8
	internal static extern UIntPtr RealTimeRoom_Participants_Length(HandleRef self) { }

	// RVA: 0x288D078 Offset: 0x288D078 VA: 0x288D078
	internal static extern IntPtr RealTimeRoom_Participants_GetElement(HandleRef self, UIntPtr index) { }

	// RVA: 0x288D108 Offset: 0x288D108 VA: 0x288D108
	internal static extern bool RealTimeRoom_Valid(HandleRef self) { }

	// RVA: 0x288D190 Offset: 0x288D190 VA: 0x288D190
	internal static extern uint RealTimeRoom_RemainingAutomatchingSlots(HandleRef self) { }

	// RVA: 0x288D210 Offset: 0x288D210 VA: 0x288D210
	internal static extern ulong RealTimeRoom_AutomatchWaitEstimate(HandleRef self) { }

	// RVA: 0x288D290 Offset: 0x288D290 VA: 0x288D290
	internal static extern IntPtr RealTimeRoom_CreatingParticipant(HandleRef self) { }

	// RVA: 0x288D310 Offset: 0x288D310 VA: 0x288D310
	internal static extern UIntPtr RealTimeRoom_Id(HandleRef self, [In] [Out] byte[] out_arg, UIntPtr out_size) { }

	// RVA: 0x288D3B0 Offset: 0x288D3B0 VA: 0x288D3B0
	internal static extern void RealTimeRoom_Dispose(HandleRef self) { }
}

// Namespace: GooglePlayGames.Native.Cwrapper
