// namespace: (global)
// kind: class
// source: dump.cs lines 1395-1439

public class PKCS7.ContentInfo // TypeDefIndex: 48
{
	// Fields
	private string contentType; // 0x10
	private ASN1 content; // 0x18

	// Properties
	public ASN1 ASN1 { get; }
	public ASN1 Content { get; set; }
	public string ContentType { get; set; }

	// Methods

	// RVA: 0x21E35D8 Offset: 0x21E35D8 VA: 0x21E35D8
	public void .ctor() { }

	// RVA: 0x21E3648 Offset: 0x21E3648 VA: 0x21E3648
	public void .ctor(string oid) { }

	// RVA: 0x21E3670 Offset: 0x21E3670 VA: 0x21E3670
	public void .ctor(byte[] data) { }

	// RVA: 0x21E36E4 Offset: 0x21E36E4 VA: 0x21E36E4
	public void .ctor(ASN1 asn1) { }

	// RVA: 0x21E386C Offset: 0x21E386C VA: 0x21E386C
	public ASN1 get_ASN1() { }

	// RVA: 0x21E391C Offset: 0x21E391C VA: 0x21E391C
	public ASN1 get_Content() { }

	// RVA: 0x21E3924 Offset: 0x21E3924 VA: 0x21E3924
	public void set_Content(ASN1 value) { }

	// RVA: 0x21E392C Offset: 0x21E392C VA: 0x21E392C
	public string get_ContentType() { }

	// RVA: 0x21E3934 Offset: 0x21E3934 VA: 0x21E3934
	public void set_ContentType(string value) { }

	// RVA: 0x21E3870 Offset: 0x21E3870 VA: 0x21E3870
	internal ASN1 GetASN1() { }
}

// Namespace: 
