// namespace: GooglePlayGames.Native.PInvoke
// kind: class
// source: dump.cs lines 562995-563047

internal class NativeSnapshotMetadata : BaseReferenceHolder, ISavedGameMetadata // TypeDefIndex: 11247
{
	// Properties
	public bool IsOpen { get; }
	public string Filename { get; }
	public string Description { get; }
	public string CoverImageURL { get; }
	public TimeSpan TotalTimePlayed { get; }
	public DateTime LastModifiedTimestamp { get; }

	// Methods

	// RVA: 0x1DDC694 Offset: 0x1DDC694 VA: 0x1DDC694
	internal void .ctor(IntPtr selfPointer) { }

	// RVA: 0x1DC8CA0 Offset: 0x1DC8CA0 VA: 0x1DC8CA0 Slot: 6
	public bool get_IsOpen() { }

	// RVA: 0x1DDC708 Offset: 0x1DDC708 VA: 0x1DDC708 Slot: 7
	public string get_Filename() { }

	// RVA: 0x1DDC79C Offset: 0x1DDC79C VA: 0x1DDC79C Slot: 8
	public string get_Description() { }

	// RVA: 0x1DDC830 Offset: 0x1DDC830 VA: 0x1DDC830 Slot: 9
	public string get_CoverImageURL() { }

	// RVA: 0x1DDC8C4 Offset: 0x1DDC8C4 VA: 0x1DDC8C4 Slot: 10
	public TimeSpan get_TotalTimePlayed() { }

	// RVA: 0x1DDC970 Offset: 0x1DDC970 VA: 0x1DDC970 Slot: 11
	public DateTime get_LastModifiedTimestamp() { }

	// RVA: 0x1DDC9F0 Offset: 0x1DDC9F0 VA: 0x1DDC9F0 Slot: 3
	public override string ToString() { }

	// RVA: 0x1DDCC40 Offset: 0x1DDCC40 VA: 0x1DDCC40 Slot: 5
	protected override void CallDispose(HandleRef selfPointer) { }

	[CompilerGeneratedAttribute] // RVA: 0xE63ADC Offset: 0xE63ADC VA: 0xE63ADC
	// RVA: 0x1DDCC58 Offset: 0x1DDCC58 VA: 0x1DDCC58
	private UIntPtr <get_Filename>b__4_0(byte[] out_string, UIntPtr out_size) { }

	[CompilerGeneratedAttribute] // RVA: 0xE63AEC Offset: 0xE63AEC VA: 0xE63AEC
	// RVA: 0x1DDCC88 Offset: 0x1DDCC88 VA: 0x1DDCC88
	private UIntPtr <get_Description>b__6_0(byte[] out_string, UIntPtr out_size) { }

	[CompilerGeneratedAttribute] // RVA: 0xE63AFC Offset: 0xE63AFC VA: 0xE63AFC
	// RVA: 0x1DDCCB8 Offset: 0x1DDCCB8 VA: 0x1DDCCB8
	private UIntPtr <get_CoverImageURL>b__8_0(byte[] out_string, UIntPtr out_size) { }
}

// Namespace: GooglePlayGames.Native.PInvoke
