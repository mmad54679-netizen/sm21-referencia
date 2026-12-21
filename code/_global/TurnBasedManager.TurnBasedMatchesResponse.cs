// namespace: (global)
// kind: class
// source: dump.cs lines 564598-564655

internal class TurnBasedManager.TurnBasedMatchesResponse : BaseReferenceHolder // TypeDefIndex: 11294
{
	// Methods

	// RVA: 0x1CE2910 Offset: 0x1CE2910 VA: 0x1CE2910
	internal void .ctor(IntPtr selfPointer) { }

	// RVA: 0x1CE2988 Offset: 0x1CE2988 VA: 0x1CE2988 Slot: 5
	protected override void CallDispose(HandleRef selfPointer) { }

	// RVA: 0x1CE29A4 Offset: 0x1CE29A4 VA: 0x1CE29A4
	internal CommonErrorStatus.MultiplayerStatus Status() { }

	// RVA: 0x1CE29C0 Offset: 0x1CE29C0 VA: 0x1CE29C0
	internal IEnumerable<MultiplayerInvitation> Invitations() { }

	// RVA: 0x1CE2A8C Offset: 0x1CE2A8C VA: 0x1CE2A8C
	internal int InvitationCount() { }

	// RVA: 0x1CE2AC4 Offset: 0x1CE2AC4 VA: 0x1CE2AC4
	internal IEnumerable<NativeTurnBasedMatch> MyTurnMatches() { }

	// RVA: 0x1CE2B90 Offset: 0x1CE2B90 VA: 0x1CE2B90
	internal int MyTurnMatchesCount() { }

	// RVA: 0x1CE2BC8 Offset: 0x1CE2BC8 VA: 0x1CE2BC8
	internal IEnumerable<NativeTurnBasedMatch> TheirTurnMatches() { }

	// RVA: 0x1CE2C94 Offset: 0x1CE2C94 VA: 0x1CE2C94
	internal int TheirTurnMatchesCount() { }

	// RVA: 0x1CE2CCC Offset: 0x1CE2CCC VA: 0x1CE2CCC
	internal IEnumerable<NativeTurnBasedMatch> CompletedMatches() { }

	// RVA: 0x1CE2D98 Offset: 0x1CE2D98 VA: 0x1CE2D98
	internal int CompletedMatchesCount() { }

	// RVA: 0x1CE2DD0 Offset: 0x1CE2DD0 VA: 0x1CE2DD0
	internal static TurnBasedManager.TurnBasedMatchesResponse FromPointer(IntPtr pointer) { }

	[CompilerGeneratedAttribute] // RVA: 0xE69E08 Offset: 0xE69E08 VA: 0xE69E08
	// RVA: 0x1CE2E64 Offset: 0x1CE2E64 VA: 0x1CE2E64
	private MultiplayerInvitation <Invitations>b__3_0(UIntPtr index) { }

	[CompilerGeneratedAttribute] // RVA: 0xE69E18 Offset: 0xE69E18 VA: 0xE69E18
	// RVA: 0x1CE2EF4 Offset: 0x1CE2EF4 VA: 0x1CE2EF4
	private NativeTurnBasedMatch <MyTurnMatches>b__5_0(UIntPtr index) { }

	[CompilerGeneratedAttribute] // RVA: 0xE69E28 Offset: 0xE69E28 VA: 0xE69E28
	// RVA: 0x1CE2F84 Offset: 0x1CE2F84 VA: 0x1CE2F84
	private NativeTurnBasedMatch <TheirTurnMatches>b__7_0(UIntPtr index) { }

	[CompilerGeneratedAttribute] // RVA: 0xE69E38 Offset: 0xE69E38 VA: 0xE69E38
	// RVA: 0x1CE3014 Offset: 0x1CE3014 VA: 0x1CE3014
	private NativeTurnBasedMatch <CompletedMatches>b__9_0(UIntPtr index) { }
}

// Namespace: GooglePlayGames.Native.PInvoke
