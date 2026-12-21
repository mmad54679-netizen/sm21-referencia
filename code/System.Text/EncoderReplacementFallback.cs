// namespace: System.Text
// kind: class
// source: dump.cs lines 59627-59660

public sealed class EncoderReplacementFallback : EncoderFallback // TypeDefIndex: 452
{
	// Fields
	private string strDefault; // 0x18

	// Properties
	public string DefaultString { get; }
	public override int MaxCharCount { get; }

	// Methods

	// RVA: 0x237943C Offset: 0x237943C VA: 0x237943C
	public void .ctor() { }

	// RVA: 0x237A7C0 Offset: 0x237A7C0 VA: 0x237A7C0
	public void .ctor(string replacement) { }

	// RVA: 0x237A99C Offset: 0x237A99C VA: 0x237A99C
	public string get_DefaultString() { }

	// RVA: 0x237A9A4 Offset: 0x237A9A4 VA: 0x237A9A4 Slot: 4
	public override EncoderFallbackBuffer CreateFallbackBuffer() { }

	// RVA: 0x237AA50 Offset: 0x237AA50 VA: 0x237AA50 Slot: 5
	public override int get_MaxCharCount() { }

	// RVA: 0x237AA6C Offset: 0x237AA6C VA: 0x237AA6C Slot: 0
	public override bool Equals(object value) { }

	// RVA: 0x237AB00 Offset: 0x237AB00 VA: 0x237AB00 Slot: 2
	public override int GetHashCode() { }
}

// Namespace: System.Text
