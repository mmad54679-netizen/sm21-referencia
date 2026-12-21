// namespace: GooglePlayGames.Native.Cwrapper
// kind: class
// source: dump.cs lines 565898-565933

internal static class MultiplayerInvitation // TypeDefIndex: 11351
{
	// Methods

	// RVA: 0x2883594 Offset: 0x2883594 VA: 0x2883594
	internal static extern uint MultiplayerInvitation_AutomatchingSlotsAvailable(HandleRef self) { }

	// RVA: 0x2883614 Offset: 0x2883614 VA: 0x2883614
	internal static extern IntPtr MultiplayerInvitation_InvitingParticipant(HandleRef self) { }

	// RVA: 0x2883694 Offset: 0x2883694 VA: 0x2883694
	internal static extern uint MultiplayerInvitation_Variant(HandleRef self) { }

	// RVA: 0x2883714 Offset: 0x2883714 VA: 0x2883714
	internal static extern ulong MultiplayerInvitation_CreationTime(HandleRef self) { }

	// RVA: 0x2883794 Offset: 0x2883794 VA: 0x2883794
	internal static extern UIntPtr MultiplayerInvitation_Participants_Length(HandleRef self) { }

	// RVA: 0x2883814 Offset: 0x2883814 VA: 0x2883814
	internal static extern IntPtr MultiplayerInvitation_Participants_GetElement(HandleRef self, UIntPtr index) { }

	// RVA: 0x28838A4 Offset: 0x28838A4 VA: 0x28838A4
	internal static extern bool MultiplayerInvitation_Valid(HandleRef self) { }

	// RVA: 0x288392C Offset: 0x288392C VA: 0x288392C
	internal static extern Types.MultiplayerInvitationType MultiplayerInvitation_Type(HandleRef self) { }

	// RVA: 0x28839AC Offset: 0x28839AC VA: 0x28839AC
	internal static extern UIntPtr MultiplayerInvitation_Id(HandleRef self, [In] [Out] byte[] out_arg, UIntPtr out_size) { }

	// RVA: 0x2883A48 Offset: 0x2883A48 VA: 0x2883A48
	internal static extern void MultiplayerInvitation_Dispose(HandleRef self) { }
}

// Namespace: GooglePlayGames.Native.Cwrapper
