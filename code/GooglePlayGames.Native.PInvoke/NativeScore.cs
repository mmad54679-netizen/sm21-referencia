// namespace: GooglePlayGames.Native.PInvoke
// kind: class
// source: dump.cs lines 562835-562871

internal class NativeScore : BaseReferenceHolder // TypeDefIndex: 11242
{
	// Fields
	private const ulong MinusOne = 18446744073709551615;

	// Methods

	// RVA: 0x1DDBF68 Offset: 0x1DDBF68 VA: 0x1DDBF68
	internal void .ctor(IntPtr selfPtr) { }

	// RVA: 0x1DDBFDC Offset: 0x1DDBFDC VA: 0x1DDBFDC Slot: 5
	protected override void CallDispose(HandleRef selfPointer) { }

	// RVA: 0x1DDBFF4 Offset: 0x1DDBFF4 VA: 0x1DDBFF4
	internal ulong GetDate() { }

	// RVA: 0x1DDBFFC Offset: 0x1DDBFFC VA: 0x1DDBFFC
	internal string GetMetadata() { }

	// RVA: 0x1DDC090 Offset: 0x1DDC090 VA: 0x1DDC090
	internal ulong GetRank() { }

	// RVA: 0x1DDC0A8 Offset: 0x1DDC0A8 VA: 0x1DDC0A8
	internal ulong GetValue() { }

	// RVA: 0x1DD7770 Offset: 0x1DD7770 VA: 0x1DD7770
	internal PlayGamesScore AsScore(string leaderboardId, string selfPlayerId) { }

	// RVA: 0x1DDC0C0 Offset: 0x1DDC0C0 VA: 0x1DDC0C0
	internal static NativeScore FromPointer(IntPtr pointer) { }

	[CompilerGeneratedAttribute] // RVA: 0xE63A9C Offset: 0xE63A9C VA: 0xE63A9C
	// RVA: 0x1DDC15C Offset: 0x1DDC15C VA: 0x1DDC15C
	private UIntPtr <GetMetadata>b__4_0(byte[] out_string, UIntPtr out_size) { }
}

// Namespace: GooglePlayGames.Native.PInvoke
