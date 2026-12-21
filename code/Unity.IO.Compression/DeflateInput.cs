// namespace: Unity.IO.Compression
// kind: class
// source: dump.cs lines 420681-420726

internal class DeflateInput // TypeDefIndex: 7777
{
	// Fields
	private byte[] buffer; // 0x10
	private int count; // 0x18
	private int startIndex; // 0x1C

	// Properties
	internal byte[] Buffer { get; set; }
	internal int Count { get; set; }
	internal int StartIndex { get; set; }

	// Methods

	// RVA: 0x2AEABC8 Offset: 0x2AEABC8 VA: 0x2AEABC8
	internal byte[] get_Buffer() { }

	// RVA: 0x2AEABD0 Offset: 0x2AEABD0 VA: 0x2AEABD0
	internal void set_Buffer(byte[] value) { }

	// RVA: 0x2AEABD8 Offset: 0x2AEABD8 VA: 0x2AEABD8
	internal int get_Count() { }

	// RVA: 0x2AEABE0 Offset: 0x2AEABE0 VA: 0x2AEABE0
	internal void set_Count(int value) { }

	// RVA: 0x2AEABE8 Offset: 0x2AEABE8 VA: 0x2AEABE8
	internal int get_StartIndex() { }

	// RVA: 0x2AEABF0 Offset: 0x2AEABF0 VA: 0x2AEABF0
	internal void set_StartIndex(int value) { }

	// RVA: 0x2AEA9CC Offset: 0x2AEA9CC VA: 0x2AEA9CC
	internal void ConsumeBytes(int n) { }

	// RVA: 0x2AEABF8 Offset: 0x2AEABF8 VA: 0x2AEABF8
	internal DeflateInput.InputState DumpState() { }

	// RVA: 0x2AEAC00 Offset: 0x2AEAC00 VA: 0x2AEAC00
	internal void RestoreState(DeflateInput.InputState state) { }

	// RVA: 0x2AEAC0C Offset: 0x2AEAC0C VA: 0x2AEAC0C
	public void .ctor() { }
}

// Namespace: 
