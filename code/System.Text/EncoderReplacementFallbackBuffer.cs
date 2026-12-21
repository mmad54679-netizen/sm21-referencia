// namespace: System.Text
// kind: class
// source: dump.cs lines 59661-59697

public sealed class EncoderReplacementFallbackBuffer : EncoderFallbackBuffer // TypeDefIndex: 453
{
	// Fields
	private string strDefault; // 0x30
	private int fallbackCount; // 0x38
	private int fallbackIndex; // 0x3C

	// Properties
	public override int Remaining { get; }

	// Methods

	// RVA: 0x237AA04 Offset: 0x237AA04 VA: 0x237AA04
	public void .ctor(EncoderReplacementFallback fallback) { }

	// RVA: 0x237AB20 Offset: 0x237AB20 VA: 0x237AB20 Slot: 4
	public override bool Fallback(char charUnknown, int index) { }

	// RVA: 0x237AC80 Offset: 0x237AC80 VA: 0x237AC80 Slot: 5
	public override bool Fallback(char charUnknownHigh, char charUnknownLow, int index) { }

	// RVA: 0x237AF58 Offset: 0x237AF58 VA: 0x237AF58 Slot: 6
	public override char GetNextChar() { }

	// RVA: 0x237AFA4 Offset: 0x237AFA4 VA: 0x237AFA4 Slot: 7
	public override bool MovePrevious() { }

	// RVA: 0x237AFD4 Offset: 0x237AFD4 VA: 0x237AFD4 Slot: 8
	public override int get_Remaining() { }

	// RVA: 0x237AFE0 Offset: 0x237AFE0 VA: 0x237AFE0 Slot: 9
	public override void Reset() { }
}

// Namespace: System.Text
[ComVisibleAttribute] // RVA: 0xD8EA08 Offset: 0xD8EA08 VA: 0xD8EA08
[Serializable]
