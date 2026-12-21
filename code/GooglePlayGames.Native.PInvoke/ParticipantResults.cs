// namespace: GooglePlayGames.Native.PInvoke
// kind: class
// source: dump.cs lines 563647-563670

internal class ParticipantResults : BaseReferenceHolder // TypeDefIndex: 11261
{
	// Methods

	// RVA: 0x1CDA1F0 Offset: 0x1CDA1F0 VA: 0x1CDA1F0
	internal void .ctor(IntPtr selfPointer) { }

	// RVA: 0x1CDA268 Offset: 0x1CDA268 VA: 0x1CDA268
	internal bool HasResultsForParticipant(string participantId) { }

	// RVA: 0x1CDA294 Offset: 0x1CDA294 VA: 0x1CDA294
	internal uint PlacingForParticipant(string participantId) { }

	// RVA: 0x1CDA2C0 Offset: 0x1CDA2C0 VA: 0x1CDA2C0
	internal Types.MatchResult ResultsForParticipant(string participantId) { }

	// RVA: 0x1CDA2EC Offset: 0x1CDA2EC VA: 0x1CDA2EC
	internal ParticipantResults WithResult(string participantId, uint placing, Types.MatchResult result) { }

	// RVA: 0x1CDA390 Offset: 0x1CDA390 VA: 0x1CDA390 Slot: 5
	protected override void CallDispose(HandleRef selfPointer) { }
}

// Namespace: GooglePlayGames.Native.PInvoke
