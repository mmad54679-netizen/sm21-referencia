// namespace: GooglePlayGames.Native.PInvoke
// kind: class
// source: dump.cs lines 562800-562834

internal class NativeRealTimeRoom : BaseReferenceHolder // TypeDefIndex: 11241
{
	// Methods

	// RVA: 0x1DDBBE8 Offset: 0x1DDBBE8 VA: 0x1DDBBE8
	internal void .ctor(IntPtr selfPointer) { }

	// RVA: 0x1DDBC5C Offset: 0x1DDBC5C VA: 0x1DDBC5C
	internal string Id() { }

	// RVA: 0x1DDBCF0 Offset: 0x1DDBCF0 VA: 0x1DDBCF0
	internal IEnumerable<MultiplayerParticipant> Participants() { }

	// RVA: 0x1DDBDB8 Offset: 0x1DDBDB8 VA: 0x1DDBDB8
	internal uint ParticipantCount() { }

	// RVA: 0x1DDBDEC Offset: 0x1DDBDEC VA: 0x1DDBDEC
	internal Types.RealTimeRoomStatus Status() { }

	// RVA: 0x1DDBE04 Offset: 0x1DDBE04 VA: 0x1DDBE04 Slot: 5
	protected override void CallDispose(HandleRef selfPointer) { }

	// RVA: 0x1DDBE14 Offset: 0x1DDBE14 VA: 0x1DDBE14
	internal static NativeRealTimeRoom FromPointer(IntPtr selfPointer) { }

	[CompilerGeneratedAttribute] // RVA: 0xE63A7C Offset: 0xE63A7C VA: 0xE63A7C
	// RVA: 0x1DDBEB0 Offset: 0x1DDBEB0 VA: 0x1DDBEB0
	private UIntPtr <Id>b__1_0(byte[] out_string, UIntPtr size) { }

	[CompilerGeneratedAttribute] // RVA: 0xE63A8C Offset: 0xE63A8C VA: 0xE63A8C
	// RVA: 0x1DDBEE0 Offset: 0x1DDBEE0 VA: 0x1DDBEE0
	private MultiplayerParticipant <Participants>b__2_0(UIntPtr index) { }
}

// Namespace: GooglePlayGames.Native.PInvoke
