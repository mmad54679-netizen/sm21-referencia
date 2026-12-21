// namespace: GooglePlayGames.Native.PInvoke
// kind: class
// source: dump.cs lines 564703-564738

internal class TurnBasedMatchConfigBuilder : BaseReferenceHolder // TypeDefIndex: 11297
{
	// Methods

	// RVA: 0x1CE3384 Offset: 0x1CE3384 VA: 0x1CE3384
	private void .ctor(IntPtr selfPointer) { }

	// RVA: 0x1CE33FC Offset: 0x1CE33FC VA: 0x1CE33FC
	internal TurnBasedMatchConfigBuilder PopulateFromUIResponse(PlayerSelectUIResponse response) { }

	// RVA: 0x1CE3460 Offset: 0x1CE3460 VA: 0x1CE3460
	internal TurnBasedMatchConfigBuilder SetVariant(uint variant) { }

	// RVA: 0x1CE3498 Offset: 0x1CE3498 VA: 0x1CE3498
	internal TurnBasedMatchConfigBuilder AddInvitedPlayer(string playerId) { }

	// RVA: 0x1CE34D0 Offset: 0x1CE34D0 VA: 0x1CE34D0
	internal TurnBasedMatchConfigBuilder SetExclusiveBitMask(ulong bitmask) { }

	// RVA: 0x1CE3508 Offset: 0x1CE3508 VA: 0x1CE3508
	internal TurnBasedMatchConfigBuilder SetMinimumAutomatchingPlayers(uint minimum) { }

	// RVA: 0x1CE3540 Offset: 0x1CE3540 VA: 0x1CE3540
	internal TurnBasedMatchConfigBuilder SetMaximumAutomatchingPlayers(uint maximum) { }

	// RVA: 0x1CE3578 Offset: 0x1CE3578 VA: 0x1CE3578
	internal TurnBasedMatchConfig Build() { }

	// RVA: 0x1CE35F4 Offset: 0x1CE35F4 VA: 0x1CE35F4 Slot: 5
	protected override void CallDispose(HandleRef selfPointer) { }

	// RVA: 0x1CE3604 Offset: 0x1CE3604 VA: 0x1CE3604
	internal static TurnBasedMatchConfigBuilder Create() { }
}

// Namespace: GooglePlayGames.Native.PInvoke
