// namespace: System.Text
// kind: class
// source: dump.cs lines 59322-59349

internal class InternalEncoderBestFitFallback : EncoderFallback // TypeDefIndex: 444
{
	// Fields
	internal Encoding encoding; // 0x18
	internal char[] arrayBestFit; // 0x20

	// Properties
	public override int MaxCharCount { get; }

	// Methods

	// RVA: 0x237B0A0 Offset: 0x237B0A0 VA: 0x237B0A0
	internal void .ctor(Encoding encoding) { }

	// RVA: 0x2381290 Offset: 0x2381290 VA: 0x2381290 Slot: 4
	public override EncoderFallbackBuffer CreateFallbackBuffer() { }

	// RVA: 0x23813E4 Offset: 0x23813E4 VA: 0x23813E4 Slot: 5
	public override int get_MaxCharCount() { }

	// RVA: 0x23813EC Offset: 0x23813EC VA: 0x23813EC Slot: 0
	public override bool Equals(object value) { }

	// RVA: 0x23814C0 Offset: 0x23814C0 VA: 0x23814C0 Slot: 2
	public override int GetHashCode() { }
}

// Namespace: System.Text
