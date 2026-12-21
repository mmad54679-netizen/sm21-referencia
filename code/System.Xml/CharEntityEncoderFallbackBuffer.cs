// namespace: System.Xml
// kind: class
// source: dump.cs lines 177347-177384

internal class CharEntityEncoderFallbackBuffer : EncoderFallbackBuffer // TypeDefIndex: 1807
{
	// Fields
	private CharEntityEncoderFallback parent; // 0x30
	private string charEntity; // 0x38
	private int charEntityIndex; // 0x40

	// Properties
	public override int Remaining { get; }

	// Methods

	// RVA: 0x1EF6BAC Offset: 0x1EF6BAC VA: 0x1EF6BAC
	internal void .ctor(CharEntityEncoderFallback parent) { }

	// RVA: 0x1EF6CB0 Offset: 0x1EF6CB0 VA: 0x1EF6CB0 Slot: 4
	public override bool Fallback(char charUnknown, int index) { }

	// RVA: 0x1EF6E90 Offset: 0x1EF6E90 VA: 0x1EF6E90 Slot: 5
	public override bool Fallback(char charUnknownHigh, char charUnknownLow, int index) { }

	// RVA: 0x1EF7110 Offset: 0x1EF7110 VA: 0x1EF7110 Slot: 6
	public override char GetNextChar() { }

	// RVA: 0x1EF7164 Offset: 0x1EF7164 VA: 0x1EF7164 Slot: 7
	public override bool MovePrevious() { }

	// RVA: 0x1EF7184 Offset: 0x1EF7184 VA: 0x1EF7184 Slot: 8
	public override int get_Remaining() { }

	// RVA: 0x1EF71B8 Offset: 0x1EF71B8 VA: 0x1EF71B8 Slot: 9
	public override void Reset() { }

	// RVA: 0x1EF7100 Offset: 0x1EF7100 VA: 0x1EF7100
	private int SurrogateCharToUtf32(char highSurrogate, char lowSurrogate) { }
}

// Namespace: System.Xml
