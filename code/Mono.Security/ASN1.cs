// namespace: Mono.Security
// kind: class
// source: dump.cs lines 1268-1336

internal class ASN1 // TypeDefIndex: 44
{
	// Fields
	private byte m_nTag; // 0x10
	private byte[] m_aValue; // 0x18
	private ArrayList elist; // 0x20

	// Properties
	public int Count { get; }
	public byte Tag { get; }
	public int Length { get; }
	public byte[] Value { get; set; }
	public ASN1 Item { get; }

	// Methods

	// RVA: 0x20FC824 Offset: 0x20FC824 VA: 0x20FC824
	public void .ctor(byte tag) { }

	// RVA: 0x20FC854 Offset: 0x20FC854 VA: 0x20FC854
	public void .ctor(byte tag, byte[] data) { }

	// RVA: 0x20FC890 Offset: 0x20FC890 VA: 0x20FC890
	public void .ctor(byte[] data) { }

	// RVA: 0x20FCB3C Offset: 0x20FCB3C VA: 0x20FCB3C
	public int get_Count() { }

	// RVA: 0x20FCB58 Offset: 0x20FCB58 VA: 0x20FCB58
	public byte get_Tag() { }

	// RVA: 0x20FCB60 Offset: 0x20FCB60 VA: 0x20FCB60
	public int get_Length() { }

	// RVA: 0x20FCB78 Offset: 0x20FCB78 VA: 0x20FCB78
	public byte[] get_Value() { }

	// RVA: 0x20FCC10 Offset: 0x20FCC10 VA: 0x20FCC10
	public void set_Value(byte[] value) { }

	// RVA: 0x20FCC9C Offset: 0x20FCC9C VA: 0x20FCC9C
	private bool CompareArray(byte[] array1, byte[] array2) { }

	// RVA: 0x20FCD18 Offset: 0x20FCD18 VA: 0x20FCD18
	public bool CompareValue(byte[] value) { }

	// RVA: 0x20FCD28 Offset: 0x20FCD28 VA: 0x20FCD28
	public ASN1 Add(ASN1 asn1) { }

	// RVA: 0x20FCDC4 Offset: 0x20FCDC4 VA: 0x20FCDC4 Slot: 4
	public virtual byte[] GetBytes() { }

	// RVA: 0x20FCA10 Offset: 0x20FCA10 VA: 0x20FCA10
	protected void Decode(byte[] asn1, ref int anPos, int anLength) { }

	// RVA: 0x20FD3D0 Offset: 0x20FD3D0 VA: 0x20FD3D0
	protected void DecodeTLV(byte[] asn1, ref int pos, out byte tag, out int length, out byte[] content) { }

	// RVA: 0x20FD510 Offset: 0x20FD510 VA: 0x20FD510
	public ASN1 get_Item(int index) { }

	// RVA: 0x20FD650 Offset: 0x20FD650 VA: 0x20FD650
	public ASN1 Element(int index, byte anTag) { }

	// RVA: 0x20FD7AC Offset: 0x20FD7AC VA: 0x20FD7AC Slot: 3
	public override string ToString() { }
}

// Namespace: Mono.Security
