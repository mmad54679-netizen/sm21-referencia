// namespace: System.Xml.Schema
// kind: class
// source: dump.cs lines 203645-203708

public abstract class XmlSchemaParticle : XmlSchemaAnnotated // TypeDefIndex: 2361
{
	// Fields
	private Decimal minOccurs; // 0x50
	private Decimal maxOccurs; // 0x60
	private XmlSchemaParticle.Occurs flags; // 0x70
	internal static readonly XmlSchemaParticle Empty; // 0x0

	// Properties
	[XmlAttributeAttribute] // RVA: 0xDA1314 Offset: 0xDA1314 VA: 0xDA1314
	public string MinOccursString { get; set; }
	[XmlAttributeAttribute] // RVA: 0xDA134C Offset: 0xDA134C VA: 0xDA134C
	public string MaxOccursString { get; set; }
	[XmlIgnoreAttribute] // RVA: 0xDA1384 Offset: 0xDA1384 VA: 0xDA1384
	public Decimal MinOccurs { get; set; }
	[XmlIgnoreAttribute] // RVA: 0xDA1394 Offset: 0xDA1394 VA: 0xDA1394
	public Decimal MaxOccurs { get; set; }
	internal virtual bool IsEmpty { get; }
	internal virtual string NameString { get; }

	// Methods

	// RVA: 0x1A86D60 Offset: 0x1A86D60 VA: 0x1A86D60
	public string get_MinOccursString() { }

	// RVA: 0x1A86DE8 Offset: 0x1A86DE8 VA: 0x1A86DE8
	public void set_MinOccursString(string value) { }

	// RVA: 0x1A86F48 Offset: 0x1A86F48 VA: 0x1A86F48
	public string get_MaxOccursString() { }

	// RVA: 0x1A8704C Offset: 0x1A8704C VA: 0x1A8704C
	public void set_MaxOccursString(string value) { }

	// RVA: 0x1A87248 Offset: 0x1A87248 VA: 0x1A87248
	public Decimal get_MinOccurs() { }

	// RVA: 0x1A76584 Offset: 0x1A76584 VA: 0x1A76584
	public void set_MinOccurs(Decimal value) { }

	// RVA: 0x1A87254 Offset: 0x1A87254 VA: 0x1A87254
	public Decimal get_MaxOccurs() { }

	// RVA: 0x1A766B8 Offset: 0x1A766B8 VA: 0x1A766B8
	public void set_MaxOccurs(Decimal value) { }

	// RVA: 0x1A73810 Offset: 0x1A73810 VA: 0x1A73810 Slot: 14
	internal virtual bool get_IsEmpty() { }

	// RVA: 0x1A87260 Offset: 0x1A87260 VA: 0x1A87260 Slot: 15
	internal virtual string get_NameString() { }

	// RVA: 0x1A872B0 Offset: 0x1A872B0 VA: 0x1A872B0
	internal XmlQualifiedName GetQualifiedName() { }

	// RVA: 0x1A740D4 Offset: 0x1A740D4 VA: 0x1A740D4
	protected void .ctor() { }

	// RVA: 0x1A87414 Offset: 0x1A87414 VA: 0x1A87414
	private static void .cctor() { }
}

// Namespace: 
[FlagsAttribute] // RVA: 0xD9E058 Offset: 0xD9E058 VA: 0xD9E058
