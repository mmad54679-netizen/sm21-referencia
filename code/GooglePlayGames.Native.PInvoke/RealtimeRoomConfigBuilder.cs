// namespace: GooglePlayGames.Native.PInvoke
// kind: class
// source: dump.cs lines 564182-564217

internal class RealtimeRoomConfigBuilder : BaseReferenceHolder // TypeDefIndex: 11281
{
	// Methods

	// RVA: 0x1CDEA3C Offset: 0x1CDEA3C VA: 0x1CDEA3C
	internal void .ctor(IntPtr selfPointer) { }

	// RVA: 0x1CDEAB4 Offset: 0x1CDEAB4 VA: 0x1CDEAB4
	internal RealtimeRoomConfigBuilder PopulateFromUIResponse(PlayerSelectUIResponse response) { }

	// RVA: 0x1CDEB18 Offset: 0x1CDEB18 VA: 0x1CDEB18
	internal RealtimeRoomConfigBuilder SetVariant(uint variantValue) { }

	// RVA: 0x1CDEB54 Offset: 0x1CDEB54 VA: 0x1CDEB54
	internal RealtimeRoomConfigBuilder AddInvitedPlayer(string playerId) { }

	// RVA: 0x1CDEB8C Offset: 0x1CDEB8C VA: 0x1CDEB8C
	internal RealtimeRoomConfigBuilder SetExclusiveBitMask(ulong bitmask) { }

	// RVA: 0x1CDEBC4 Offset: 0x1CDEBC4 VA: 0x1CDEBC4
	internal RealtimeRoomConfigBuilder SetMinimumAutomatchingPlayers(uint minimum) { }

	// RVA: 0x1CDEBFC Offset: 0x1CDEBFC VA: 0x1CDEBFC
	internal RealtimeRoomConfigBuilder SetMaximumAutomatchingPlayers(uint maximum) { }

	// RVA: 0x1CDEC34 Offset: 0x1CDEC34 VA: 0x1CDEC34
	internal RealtimeRoomConfig Build() { }

	// RVA: 0x1CDECB0 Offset: 0x1CDECB0 VA: 0x1CDECB0 Slot: 5
	protected override void CallDispose(HandleRef selfPointer) { }

	// RVA: 0x1CDECC0 Offset: 0x1CDECC0 VA: 0x1CDECC0
	internal static RealtimeRoomConfigBuilder Create() { }
}

// Namespace: GooglePlayGames.Native.PInvoke
