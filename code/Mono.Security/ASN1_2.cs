// namespace: Mono.Security
// kind: class
// source: dump.cs lines 170404-170472

public class ASN1 // TypeDefIndex: 1619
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

	// RVA: 0x25693A4 Offset: 0x25693A4 VA: 0x25693A4
	public void .ctor(byte tag) { }

	// RVA: 0x25693D4 Offset: 0x25693D4 VA: 0x25693D4
	public void .ctor(byte tag, byte[] data) { }

	// RVA: 0x2569410 Offset: 0x2569410 VA: 0x2569410
	public void .ctor(byte[] data) { }

	// RVA: 0x25696BC Offset: 0x25696BC VA: 0x25696BC
	public int get_Count() { }

	// RVA: 0x25696D8 Offset: 0x25696D8 VA: 0x25696D8
	public byte get_Tag() { }

	// RVA: 0x25696E0 Offset: 0x25696E0 VA: 0x25696E0
	public int get_Length() { }

	// RVA: 0x25696F8 Offset: 0x25696F8 VA: 0x25696F8
	public byte[] get_Value() { }

	// RVA: 0x2569790 Offset: 0x2569790 VA: 0x2569790
	public void set_Value(byte[] value) { }

	// RVA: 0x256981C Offset: 0x256981C VA: 0x256981C
	private bool CompareArray(byte[] array1, byte[] array2) { }

	// RVA: 0x2569898 Offset: 0x2569898 VA: 0x2569898
	public bool CompareValue(byte[] value) { }

	// RVA: 0x25698A8 Offset: 0x25698A8 VA: 0x25698A8
	public ASN1 Add(ASN1 asn1) { }

	// RVA: 0x2569944 Offset: 0x2569944 VA: 0x2569944 Slot: 4
	public virtual byte[] GetBytes() { }

	// RVA: 0x2569590 Offset: 0x2569590 VA: 0x2569590
	protected void Decode(byte[] asn1, ref int anPos, int anLength) { }

	// RVA: 0x2569F50 Offset: 0x2569F50 VA: 0x2569F50
	protected void DecodeTLV(byte[] asn1, ref int pos, out byte tag, out int length, out byte[] content) { }

	// RVA: 0x256A090 Offset: 0x256A090 VA: 0x256A090
	public ASN1 get_Item(int index) { }

	// RVA: 0x256A1D0 Offset: 0x256A1D0 VA: 0x256A1D0
	public ASN1 Element(int index, byte anTag) { }

	// RVA: 0x256A32C Offset: 0x256A32C VA: 0x256A32C Slot: 3
	public override string ToString() { }
}

// Namespace: Mono.Security
