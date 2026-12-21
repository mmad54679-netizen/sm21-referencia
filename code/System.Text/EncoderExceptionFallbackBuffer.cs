// namespace: System.Text
// kind: class
// source: dump.cs lines 59419-59446

public sealed class EncoderExceptionFallbackBuffer : EncoderFallbackBuffer // TypeDefIndex: 447
{
	// Properties
	public override int Remaining { get; }

	// Methods

	// RVA: 0x2378B74 Offset: 0x2378B74 VA: 0x2378B74
	public void .ctor() { }

	// RVA: 0x2378BF8 Offset: 0x2378BF8 VA: 0x2378BF8 Slot: 4
	public override bool Fallback(char charUnknown, int index) { }

	// RVA: 0x2378D60 Offset: 0x2378D60 VA: 0x2378D60 Slot: 5
	public override bool Fallback(char charUnknownHigh, char charUnknownLow, int index) { }

	// RVA: 0x2379390 Offset: 0x2379390 VA: 0x2379390 Slot: 6
	public override char GetNextChar() { }

	// RVA: 0x2379398 Offset: 0x2379398 VA: 0x2379398 Slot: 7
	public override bool MovePrevious() { }

	// RVA: 0x23793A0 Offset: 0x23793A0 VA: 0x23793A0 Slot: 8
	public override int get_Remaining() { }
}

// Namespace: System.Text
[Serializable]
