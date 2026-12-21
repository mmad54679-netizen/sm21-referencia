// namespace: GooglePlayGames.Native.PInvoke
// kind: class
// source: dump.cs lines 563118-563206

internal class NativeTurnBasedMatch : BaseReferenceHolder // TypeDefIndex: 11251
{
	// Methods

	// RVA: 0x1DDD128 Offset: 0x1DDD128 VA: 0x1DDD128
	internal void .ctor(IntPtr selfPointer) { }

	// RVA: 0x1DDD19C Offset: 0x1DDD19C VA: 0x1DDD19C
	internal uint AvailableAutomatchSlots() { }

	// RVA: 0x1DDD1B4 Offset: 0x1DDD1B4 VA: 0x1DDD1B4
	internal ulong CreationTime() { }

	// RVA: 0x1DDD1CC Offset: 0x1DDD1CC VA: 0x1DDD1CC
	internal ulong LastUpdateTime() { }

	// RVA: 0x1DDD1E4 Offset: 0x1DDD1E4 VA: 0x1DDD1E4
	internal IEnumerable<MultiplayerParticipant> Participants() { }

	// RVA: 0x1DCEB44 Offset: 0x1DCEB44 VA: 0x1DCEB44
	internal uint Version() { }

	// RVA: 0x1DDD2AC Offset: 0x1DDD2AC VA: 0x1DDD2AC
	internal uint Variant() { }

	// RVA: 0x1DCF4FC Offset: 0x1DCF4FC VA: 0x1DCF4FC
	internal ParticipantResults Results() { }

	// RVA: 0x1DCEEC4 Offset: 0x1DCEEC4 VA: 0x1DCEEC4
	internal MultiplayerParticipant ParticipantWithId(string participantId) { }

	// RVA: 0x1DDD2C4 Offset: 0x1DDD2C4 VA: 0x1DDD2C4
	internal MultiplayerParticipant PendingParticipant() { }

	// RVA: 0x1DDD364 Offset: 0x1DDD364 VA: 0x1DDD364
	internal Types.MatchStatus MatchStatus() { }

	// RVA: 0x1DDD37C Offset: 0x1DDD37C VA: 0x1DDD37C
	internal string Description() { }

	// RVA: 0x1DDD410 Offset: 0x1DDD410 VA: 0x1DDD410
	internal bool HasRematchId() { }

	// RVA: 0x1DDD498 Offset: 0x1DDD498 VA: 0x1DDD498
	internal string RematchId() { }

	// RVA: 0x1DDD52C Offset: 0x1DDD52C VA: 0x1DDD52C
	internal byte[] Data() { }

	// RVA: 0x1DDD628 Offset: 0x1DDD628 VA: 0x1DDD628
	internal string Id() { }

	// RVA: 0x1DDD6BC Offset: 0x1DDD6BC VA: 0x1DDD6BC Slot: 5
	protected override void CallDispose(HandleRef selfPointer) { }

	// RVA: 0x1DCD2AC Offset: 0x1DCD2AC VA: 0x1DCD2AC
	internal TurnBasedMatch AsTurnBasedMatch(string selfPlayerId) { }

	// RVA: 0x1DDD6CC Offset: 0x1DDD6CC VA: 0x1DDD6CC
	private static TurnBasedMatch.MatchTurnStatus ToTurnStatus(Types.MatchStatus status) { }

	// RVA: 0x1DDD6F0 Offset: 0x1DDD6F0 VA: 0x1DDD6F0
	private static TurnBasedMatch.MatchStatus ToMatchStatus(string pendingParticipantId, Types.MatchStatus status) { }

	// RVA: 0x1DD606C Offset: 0x1DD606C VA: 0x1DD606C
	internal static NativeTurnBasedMatch FromPointer(IntPtr selfPointer) { }

	[CompilerGeneratedAttribute] // RVA: 0xE63B1C Offset: 0xE63B1C VA: 0xE63B1C
	// RVA: 0x1DDD744 Offset: 0x1DDD744 VA: 0x1DDD744
	private MultiplayerParticipant <Participants>b__4_0(UIntPtr index) { }

	[CompilerGeneratedAttribute] // RVA: 0xE63B2C Offset: 0xE63B2C VA: 0xE63B2C
	// RVA: 0x1DDD7CC Offset: 0x1DDD7CC VA: 0x1DDD7CC
	private UIntPtr <Description>b__11_0(byte[] out_string, UIntPtr size) { }

	[CompilerGeneratedAttribute] // RVA: 0xE63B3C Offset: 0xE63B3C VA: 0xE63B3C
	// RVA: 0x1DDD7FC Offset: 0x1DDD7FC VA: 0x1DDD7FC
	private UIntPtr <RematchId>b__13_0(byte[] out_string, UIntPtr size) { }

	[CompilerGeneratedAttribute] // RVA: 0xE63B4C Offset: 0xE63B4C VA: 0xE63B4C
	// RVA: 0x1DDD82C Offset: 0x1DDD82C VA: 0x1DDD82C
	private UIntPtr <Data>b__14_0(byte[] bytes, UIntPtr size) { }

	[CompilerGeneratedAttribute] // RVA: 0xE63B5C Offset: 0xE63B5C VA: 0xE63B5C
	// RVA: 0x1DDD85C Offset: 0x1DDD85C VA: 0x1DDD85C
	private UIntPtr <Id>b__15_0(byte[] out_string, UIntPtr size) { }
}

// Namespace: GooglePlayGames.Native.PInvoke
