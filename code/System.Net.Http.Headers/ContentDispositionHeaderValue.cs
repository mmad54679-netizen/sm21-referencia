// namespace: System.Net.Http.Headers
// kind: class
// source: dump.cs lines 334665-334701

public class ContentDispositionHeaderValue : ICloneable // TypeDefIndex: 5551
{
	// Fields
	private string dispositionType; // 0x10
	private List<NameValueHeaderValue> parameters; // 0x18

	// Properties
	public ICollection<NameValueHeaderValue> Parameters { get; }

	// Methods

	// RVA: 0x1C0DF28 Offset: 0x1C0DF28 VA: 0x1C0DF28
	private void .ctor() { }

	// RVA: 0x1C0DF30 Offset: 0x1C0DF30 VA: 0x1C0DF30
	protected void .ctor(ContentDispositionHeaderValue source) { }

	// RVA: 0x1C0E128 Offset: 0x1C0E128 VA: 0x1C0E128
	public ICollection<NameValueHeaderValue> get_Parameters() { }

	// RVA: 0x1C0E1DC Offset: 0x1C0E1DC VA: 0x1C0E1DC Slot: 4
	private object System.ICloneable.Clone() { }

	// RVA: 0x1C0E23C Offset: 0x1C0E23C VA: 0x1C0E23C Slot: 0
	public override bool Equals(object obj) { }

	// RVA: 0x1C0E30C Offset: 0x1C0E30C VA: 0x1C0E30C Slot: 2
	public override int GetHashCode() { }

	// RVA: 0x1C0E390 Offset: 0x1C0E390 VA: 0x1C0E390 Slot: 3
	public override string ToString() { }

	// RVA: 0x1C0E3F0 Offset: 0x1C0E3F0 VA: 0x1C0E3F0
	public static bool TryParse(string input, out ContentDispositionHeaderValue parsedValue) { }
}

// Namespace: System.Net.Http.Headers
