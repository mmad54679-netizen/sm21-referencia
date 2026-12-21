// namespace: (global)
// kind: class
// source: dump.cs lines 170531-170575

public class PKCS7.ContentInfo // TypeDefIndex: 1623
{
	// Fields
	private string contentType; // 0x10
	private ASN1 content; // 0x18

	// Properties
	public ASN1 ASN1 { get; }
	public ASN1 Content { get; set; }
	public string ContentType { get; set; }

	// Methods

	// RVA: 0x2570558 Offset: 0x2570558 VA: 0x2570558
	public void .ctor() { }

	// RVA: 0x25705D0 Offset: 0x25705D0 VA: 0x25705D0
	public void .ctor(string oid) { }

	// RVA: 0x25705F8 Offset: 0x25705F8 VA: 0x25705F8
	public void .ctor(byte[] data) { }

	// RVA: 0x2570668 Offset: 0x2570668 VA: 0x2570668
	public void .ctor(ASN1 asn1) { }

	// RVA: 0x2570804 Offset: 0x2570804 VA: 0x2570804
	public ASN1 get_ASN1() { }

	// RVA: 0x25708C4 Offset: 0x25708C4 VA: 0x25708C4
	public ASN1 get_Content() { }

	// RVA: 0x25708CC Offset: 0x25708CC VA: 0x25708CC
	public void set_Content(ASN1 value) { }

	// RVA: 0x25708D4 Offset: 0x25708D4 VA: 0x25708D4
	public string get_ContentType() { }

	// RVA: 0x25708DC Offset: 0x25708DC VA: 0x25708DC
	public void set_ContentType(string value) { }

	// RVA: 0x2570808 Offset: 0x2570808 VA: 0x2570808
	internal ASN1 GetASN1() { }
}

// Namespace: 
