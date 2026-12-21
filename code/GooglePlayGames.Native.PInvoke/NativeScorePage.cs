// namespace: GooglePlayGames.Native.PInvoke
// kind: class
// source: dump.cs lines 562903-562961

internal class NativeScorePage : BaseReferenceHolder // TypeDefIndex: 11244
{
	// Methods

	// RVA: 0x1DDC364 Offset: 0x1DDC364 VA: 0x1DDC364
	internal void .ctor(IntPtr selfPtr) { }

	// RVA: 0x1DDC3D8 Offset: 0x1DDC3D8 VA: 0x1DDC3D8 Slot: 5
	protected override void CallDispose(HandleRef selfPointer) { }

	// RVA: 0x1DDC3E8 Offset: 0x1DDC3E8 VA: 0x1DDC3E8
	internal Types.LeaderboardCollection GetCollection() { }

	// RVA: 0x1DDC400 Offset: 0x1DDC400 VA: 0x1DDC400
	private UIntPtr Length() { }

	// RVA: 0x1DDC418 Offset: 0x1DDC418 VA: 0x1DDC418
	private NativeScoreEntry GetElement(UIntPtr index) { }

	// RVA: 0x1DD7F90 Offset: 0x1DD7F90 VA: 0x1DD7F90
	public IEnumerator<NativeScoreEntry> GetEnumerator() { }

	// RVA: 0x1DD7E70 Offset: 0x1DD7E70 VA: 0x1DD7E70
	internal bool HasNextScorePage() { }

	// RVA: 0x1DD7F00 Offset: 0x1DD7F00 VA: 0x1DD7F00
	internal bool HasPrevScorePage() { }

	// RVA: 0x1DD7E88 Offset: 0x1DD7E88 VA: 0x1DD7E88
	internal NativeScorePageToken GetNextScorePageToken() { }

	// RVA: 0x1DD7F18 Offset: 0x1DD7F18 VA: 0x1DD7F18
	internal NativeScorePageToken GetPreviousScorePageToken() { }

	// RVA: 0x1DD7E58 Offset: 0x1DD7E58 VA: 0x1DD7E58
	internal bool Valid() { }

	// RVA: 0x1DDC508 Offset: 0x1DDC508 VA: 0x1DDC508
	internal Types.LeaderboardTimeSpan GetTimeSpan() { }

	// RVA: 0x1DDC520 Offset: 0x1DDC520 VA: 0x1DDC520
	internal Types.LeaderboardStart GetStart() { }

	// RVA: 0x1DDC538 Offset: 0x1DDC538 VA: 0x1DDC538
	internal string GetLeaderboardId() { }

	// RVA: 0x1DD4BD8 Offset: 0x1DD4BD8 VA: 0x1DD4BD8
	internal static NativeScorePage FromPointer(IntPtr pointer) { }

	[CompilerGeneratedAttribute] // RVA: 0xE63ABC Offset: 0xE63ABC VA: 0xE63ABC
	// RVA: 0x1DDC5CC Offset: 0x1DDC5CC VA: 0x1DDC5CC
	private NativeScoreEntry <GetEnumerator>b__5_0(UIntPtr index) { }

	[CompilerGeneratedAttribute] // RVA: 0xE63ACC Offset: 0xE63ACC VA: 0xE63ACC
	// RVA: 0x1DDC5D0 Offset: 0x1DDC5D0 VA: 0x1DDC5D0
	private UIntPtr <GetLeaderboardId>b__13_0(byte[] out_string, UIntPtr out_size) { }
}

// Namespace: GooglePlayGames.Native.PInvoke
