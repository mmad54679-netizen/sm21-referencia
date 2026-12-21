// namespace: System.Text
// kind: class
// source: dump.cs lines 59226-59259

public sealed class DecoderReplacementFallbackBuffer : DecoderFallbackBuffer // TypeDefIndex: 442
{
	// Fields
	private string strDefault; // 0x20
	private int fallbackCount; // 0x28
	private int fallbackIndex; // 0x2C

	// Properties
	public override int Remaining { get; }

	// Methods

	// RVA: 0x2377E74 Offset: 0x2377E74 VA: 0x2377E74
	public void .ctor(DecoderReplacementFallback fallback) { }

	// RVA: 0x2377F84 Offset: 0x2377F84 VA: 0x2377F84 Slot: 4
	public override bool Fallback(byte[] bytesUnknown, int index) { }

	// RVA: 0x2377FCC Offset: 0x2377FCC VA: 0x2377FCC Slot: 5
	public override char GetNextChar() { }

	// RVA: 0x2378018 Offset: 0x2378018 VA: 0x2378018 Slot: 6
	public override int get_Remaining() { }

	// RVA: 0x2378024 Offset: 0x2378024 VA: 0x2378024 Slot: 7
	public override void Reset() { }

	// RVA: 0x2378034 Offset: 0x2378034 VA: 0x2378034 Slot: 9
	internal override int InternalFallback(byte[] bytes, byte* pBytes) { }
}

// Namespace: System.Text
[ComVisibleAttribute] // RVA: 0xD8E9F4 Offset: 0xD8E9F4 VA: 0xD8E9F4
[Serializable]
