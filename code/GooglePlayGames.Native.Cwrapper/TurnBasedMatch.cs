// namespace: GooglePlayGames.Native.Cwrapper
// kind: class
// source: dump.cs lines 567419-567496

internal static class TurnBasedMatch // TypeDefIndex: 11413
{
	// Methods

	// RVA: 0x22078C8 Offset: 0x22078C8 VA: 0x22078C8
	internal static extern uint TurnBasedMatch_AutomatchingSlotsAvailable(HandleRef self) { }

	// RVA: 0x2207948 Offset: 0x2207948 VA: 0x2207948
	internal static extern ulong TurnBasedMatch_CreationTime(HandleRef self) { }

	// RVA: 0x22079C8 Offset: 0x22079C8 VA: 0x22079C8
	internal static extern UIntPtr TurnBasedMatch_Participants_Length(HandleRef self) { }

	// RVA: 0x2207A48 Offset: 0x2207A48 VA: 0x2207A48
	internal static extern IntPtr TurnBasedMatch_Participants_GetElement(HandleRef self, UIntPtr index) { }

	// RVA: 0x2207AD8 Offset: 0x2207AD8 VA: 0x2207AD8
	internal static extern uint TurnBasedMatch_Version(HandleRef self) { }

	// RVA: 0x2207B58 Offset: 0x2207B58 VA: 0x2207B58
	internal static extern IntPtr TurnBasedMatch_ParticipantResults(HandleRef self) { }

	// RVA: 0x2207BD8 Offset: 0x2207BD8 VA: 0x2207BD8
	internal static extern Types.MatchStatus TurnBasedMatch_Status(HandleRef self) { }

	// RVA: 0x2207C58 Offset: 0x2207C58 VA: 0x2207C58
	internal static extern UIntPtr TurnBasedMatch_Description(HandleRef self, [In] [Out] byte[] out_arg, UIntPtr out_size) { }

	// RVA: 0x2207CF8 Offset: 0x2207CF8 VA: 0x2207CF8
	internal static extern IntPtr TurnBasedMatch_PendingParticipant(HandleRef self) { }

	// RVA: 0x2207D78 Offset: 0x2207D78 VA: 0x2207D78
	internal static extern uint TurnBasedMatch_Variant(HandleRef self) { }

	// RVA: 0x2207DF8 Offset: 0x2207DF8 VA: 0x2207DF8
	internal static extern bool TurnBasedMatch_HasPreviousMatchData(HandleRef self) { }

	// RVA: 0x2207E80 Offset: 0x2207E80 VA: 0x2207E80
	internal static extern UIntPtr TurnBasedMatch_Data(HandleRef self, [In] [Out] byte[] out_arg, UIntPtr out_size) { }

	// RVA: 0x2207F20 Offset: 0x2207F20 VA: 0x2207F20
	internal static extern IntPtr TurnBasedMatch_LastUpdatingParticipant(HandleRef self) { }

	// RVA: 0x2207FA0 Offset: 0x2207FA0 VA: 0x2207FA0
	internal static extern bool TurnBasedMatch_HasData(HandleRef self) { }

	// RVA: 0x2208028 Offset: 0x2208028 VA: 0x2208028
	internal static extern IntPtr TurnBasedMatch_SuggestedNextParticipant(HandleRef self) { }

	// RVA: 0x22080A8 Offset: 0x22080A8 VA: 0x22080A8
	internal static extern UIntPtr TurnBasedMatch_PreviousMatchData(HandleRef self, [In] [Out] byte[] out_arg, UIntPtr out_size) { }

	// RVA: 0x2208148 Offset: 0x2208148 VA: 0x2208148
	internal static extern ulong TurnBasedMatch_LastUpdateTime(HandleRef self) { }

	// RVA: 0x22081C8 Offset: 0x22081C8 VA: 0x22081C8
	internal static extern UIntPtr TurnBasedMatch_RematchId(HandleRef self, [In] [Out] byte[] out_arg, UIntPtr out_size) { }

	// RVA: 0x2208264 Offset: 0x2208264 VA: 0x2208264
	internal static extern uint TurnBasedMatch_Number(HandleRef self) { }

	// RVA: 0x22082E4 Offset: 0x22082E4 VA: 0x22082E4
	internal static extern bool TurnBasedMatch_HasRematchId(HandleRef self) { }

	// RVA: 0x220836C Offset: 0x220836C VA: 0x220836C
	internal static extern bool TurnBasedMatch_Valid(HandleRef self) { }

	// RVA: 0x22083F4 Offset: 0x22083F4 VA: 0x22083F4
	internal static extern IntPtr TurnBasedMatch_CreatingParticipant(HandleRef self) { }

	// RVA: 0x2208474 Offset: 0x2208474 VA: 0x2208474
	internal static extern UIntPtr TurnBasedMatch_Id(HandleRef self, [In] [Out] byte[] out_arg, UIntPtr out_size) { }

	// RVA: 0x2208514 Offset: 0x2208514 VA: 0x2208514
	internal static extern void TurnBasedMatch_Dispose(HandleRef self) { }
}

// Namespace: GooglePlayGames.Native.Cwrapper
