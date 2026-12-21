// namespace: GooglePlayGames.Native.PInvoke
// kind: class
// source: dump.cs lines 562872-562902

internal class NativeScoreEntry : BaseReferenceHolder // TypeDefIndex: 11243
{
	// Fields
	private const ulong MinusOne = 18446744073709551615;

	// Methods

	// RVA: 0x1DDC18C Offset: 0x1DDC18C VA: 0x1DDC18C
	internal void .ctor(IntPtr selfPtr) { }

	// RVA: 0x1DDC200 Offset: 0x1DDC200 VA: 0x1DDC200 Slot: 5
	protected override void CallDispose(HandleRef selfPointer) { }

	// RVA: 0x1DDC210 Offset: 0x1DDC210 VA: 0x1DDC210
	internal ulong GetLastModifiedTime() { }

	// RVA: 0x1DDC228 Offset: 0x1DDC228 VA: 0x1DDC228
	internal string GetPlayerId() { }

	// RVA: 0x1DDC2BC Offset: 0x1DDC2BC VA: 0x1DDC2BC
	internal NativeScore GetScore() { }

	// RVA: 0x1DD8058 Offset: 0x1DD8058 VA: 0x1DD8058
	internal PlayGamesScore AsScore(string leaderboardId) { }

	[CompilerGeneratedAttribute] // RVA: 0xE63AAC Offset: 0xE63AAC VA: 0xE63AAC
	// RVA: 0x1DDC334 Offset: 0x1DDC334 VA: 0x1DDC334
	private UIntPtr <GetPlayerId>b__4_0(byte[] out_string, UIntPtr out_size) { }
}

// Namespace: GooglePlayGames.Native.PInvoke
