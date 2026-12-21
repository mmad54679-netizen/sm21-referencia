// namespace: System.Xml
// kind: class
// source: dump.cs lines 177312-177346

internal class CharEntityEncoderFallback : EncoderFallback // TypeDefIndex: 1806
{
	// Fields
	private CharEntityEncoderFallbackBuffer fallbackBuffer; // 0x18
	private int[] textContentMarks; // 0x20
	private int endMarkPos; // 0x28
	private int curMarkPos; // 0x2C
	private int startOffset; // 0x30

	// Properties
	public override int MaxCharCount { get; }
	internal int StartOffset { set; }

	// Methods

	// RVA: 0x1EF6B38 Offset: 0x1EF6B38 VA: 0x1EF6B38
	internal void .ctor() { }

	// RVA: 0x1EF6B40 Offset: 0x1EF6B40 VA: 0x1EF6B40 Slot: 4
	public override EncoderFallbackBuffer CreateFallbackBuffer() { }

	// RVA: 0x1EF6C28 Offset: 0x1EF6C28 VA: 0x1EF6C28 Slot: 5
	public override int get_MaxCharCount() { }

	// RVA: 0x1EF6C30 Offset: 0x1EF6C30 VA: 0x1EF6C30
	internal void set_StartOffset(int value) { }

	// RVA: 0x1EF6C38 Offset: 0x1EF6C38 VA: 0x1EF6C38
	internal void Reset(int[] textContentMarks, int endMarkPos) { }

	// RVA: 0x1EF6C44 Offset: 0x1EF6C44 VA: 0x1EF6C44
	internal bool CanReplaceAt(int index) { }
}

// Namespace: System.Xml
