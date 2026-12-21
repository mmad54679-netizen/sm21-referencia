// namespace: System.IO.Compression
// kind: class
// source: dump.cs lines 306441-306495

internal sealed class DeflateInput // TypeDefIndex: 4936
{
	// Fields
	[CompilerGeneratedAttribute] // RVA: 0xDF3594 Offset: 0xDF3594 VA: 0xDF3594
	private byte[] <Buffer>k__BackingField; // 0x10
	[CompilerGeneratedAttribute] // RVA: 0xDF35A4 Offset: 0xDF35A4 VA: 0xDF35A4
	private int <Count>k__BackingField; // 0x18
	[CompilerGeneratedAttribute] // RVA: 0xDF35B4 Offset: 0xDF35B4 VA: 0xDF35B4
	private int <StartIndex>k__BackingField; // 0x1C

	// Properties
	internal byte[] Buffer { get; set; }
	internal int Count { get; set; }
	internal int StartIndex { get; set; }

	// Methods

	[CompilerGeneratedAttribute] // RVA: 0xDF3624 Offset: 0xDF3624 VA: 0xDF3624
	// RVA: 0x26BF860 Offset: 0x26BF860 VA: 0x26BF860
	internal byte[] get_Buffer() { }

	[CompilerGeneratedAttribute] // RVA: 0xDF3634 Offset: 0xDF3634 VA: 0xDF3634
	// RVA: 0x26BF868 Offset: 0x26BF868 VA: 0x26BF868
	internal void set_Buffer(byte[] value) { }

	[CompilerGeneratedAttribute] // RVA: 0xDF3644 Offset: 0xDF3644 VA: 0xDF3644
	// RVA: 0x26BF870 Offset: 0x26BF870 VA: 0x26BF870
	internal int get_Count() { }

	[CompilerGeneratedAttribute] // RVA: 0xDF3654 Offset: 0xDF3654 VA: 0xDF3654
	// RVA: 0x26BF878 Offset: 0x26BF878 VA: 0x26BF878
	internal void set_Count(int value) { }

	[CompilerGeneratedAttribute] // RVA: 0xDF3664 Offset: 0xDF3664 VA: 0xDF3664
	// RVA: 0x26BF880 Offset: 0x26BF880 VA: 0x26BF880
	internal int get_StartIndex() { }

	[CompilerGeneratedAttribute] // RVA: 0xDF3674 Offset: 0xDF3674 VA: 0xDF3674
	// RVA: 0x26BF888 Offset: 0x26BF888 VA: 0x26BF888
	internal void set_StartIndex(int value) { }

	// RVA: 0x26BF29C Offset: 0x26BF29C VA: 0x26BF29C
	internal void ConsumeBytes(int n) { }

	// RVA: 0x26BF890 Offset: 0x26BF890 VA: 0x26BF890
	internal DeflateInput.InputState DumpState() { }

	// RVA: 0x26BF8A0 Offset: 0x26BF8A0 VA: 0x26BF8A0
	internal void RestoreState(DeflateInput.InputState state) { }

	// RVA: 0x26BF8AC Offset: 0x26BF8AC VA: 0x26BF8AC
	public void .ctor() { }
}

// Namespace: 
