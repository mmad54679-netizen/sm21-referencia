// namespace: GooglePlayGames.Native.Cwrapper
// kind: class
// source: dump.cs lines 566219-566242

internal static class ParticipantResults // TypeDefIndex: 11364
{
	// Methods

	// RVA: 0x288698C Offset: 0x288698C VA: 0x288698C
	internal static extern IntPtr ParticipantResults_WithResult(HandleRef self, string participant_id, uint placing, Types.MatchResult result) { }

	// RVA: 0x2886A50 Offset: 0x2886A50 VA: 0x2886A50
	internal static extern bool ParticipantResults_Valid(HandleRef self) { }

	// RVA: 0x2886AD8 Offset: 0x2886AD8 VA: 0x2886AD8
	internal static extern Types.MatchResult ParticipantResults_MatchResultForParticipant(HandleRef self, string participant_id) { }

	// RVA: 0x2886B84 Offset: 0x2886B84 VA: 0x2886B84
	internal static extern uint ParticipantResults_PlaceForParticipant(HandleRef self, string participant_id) { }

	// RVA: 0x2886C30 Offset: 0x2886C30 VA: 0x2886C30
	internal static extern bool ParticipantResults_HasResultsForParticipant(HandleRef self, string participant_id) { }

	// RVA: 0x2886CE0 Offset: 0x2886CE0 VA: 0x2886CE0
	internal static extern void ParticipantResults_Dispose(HandleRef self) { }
}

// Namespace: GooglePlayGames.Native.Cwrapper
