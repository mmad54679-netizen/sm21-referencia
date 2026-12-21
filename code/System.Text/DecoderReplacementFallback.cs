// namespace: System.Text
// kind: class
// source: dump.cs lines 59192-59225

public sealed class DecoderReplacementFallback : DecoderFallback // TypeDefIndex: 441
{
	// Fields
	private string strDefault; // 0x18

	// Properties
	public string DefaultString { get; }
	public override int MaxCharCount { get; }

	// Methods

	// RVA: 0x2376628 Offset: 0x2376628 VA: 0x2376628
	public void .ctor() { }

	// RVA: 0x2377C30 Offset: 0x2377C30 VA: 0x2377C30
	public void .ctor(string replacement) { }

	// RVA: 0x2377E0C Offset: 0x2377E0C VA: 0x2377E0C
	public string get_DefaultString() { }

	// RVA: 0x2377E14 Offset: 0x2377E14 VA: 0x2377E14 Slot: 4
	public override DecoderFallbackBuffer CreateFallbackBuffer() { }

	// RVA: 0x2377EB4 Offset: 0x2377EB4 VA: 0x2377EB4 Slot: 5
	public override int get_MaxCharCount() { }

	// RVA: 0x2377ED0 Offset: 0x2377ED0 VA: 0x2377ED0 Slot: 0
	public override bool Equals(object value) { }

	// RVA: 0x2377F64 Offset: 0x2377F64 VA: 0x2377F64 Slot: 2
	public override int GetHashCode() { }
}

// Namespace: System.Text
