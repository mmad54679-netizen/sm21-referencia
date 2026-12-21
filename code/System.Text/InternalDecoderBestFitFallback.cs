// namespace: System.Text
// kind: class
// source: dump.cs lines 58907-58935

internal sealed class InternalDecoderBestFitFallback : DecoderFallback // TypeDefIndex: 433
{
	// Fields
	internal Encoding encoding; // 0x18
	internal char[] arrayBestFit; // 0x20
	internal char cReplacement; // 0x28

	// Properties
	public override int MaxCharCount { get; }

	// Methods

	// RVA: 0x237B0D4 Offset: 0x237B0D4 VA: 0x237B0D4
	internal void .ctor(Encoding encoding) { }

	// RVA: 0x2380DCC Offset: 0x2380DCC VA: 0x2380DCC Slot: 4
	public override DecoderFallbackBuffer CreateFallbackBuffer() { }

	// RVA: 0x2380F20 Offset: 0x2380F20 VA: 0x2380F20 Slot: 5
	public override int get_MaxCharCount() { }

	// RVA: 0x2380F28 Offset: 0x2380F28 VA: 0x2380F28 Slot: 0
	public override bool Equals(object value) { }

	// RVA: 0x2380FE0 Offset: 0x2380FE0 VA: 0x2380FE0 Slot: 2
	public override int GetHashCode() { }
}

// Namespace: System.Text
