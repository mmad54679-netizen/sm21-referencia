// namespace: UnityEngine.Purchasing
// kind: class
// source: dump.cs lines 352623-352699

public class Product // TypeDefIndex: 6053
{
	// Fields
	[CompilerGeneratedAttribute] // RVA: 0xE047AC Offset: 0xE047AC VA: 0xE047AC
	private ProductDefinition <definition>k__BackingField; // 0x10
	[CompilerGeneratedAttribute] // RVA: 0xE047BC Offset: 0xE047BC VA: 0xE047BC
	private ProductMetadata <metadata>k__BackingField; // 0x18
	[CompilerGeneratedAttribute] // RVA: 0xE047CC Offset: 0xE047CC VA: 0xE047CC
	private bool <availableToPurchase>k__BackingField; // 0x20
	[CompilerGeneratedAttribute] // RVA: 0xE047DC Offset: 0xE047DC VA: 0xE047DC
	private string <transactionID>k__BackingField; // 0x28
	[CompilerGeneratedAttribute] // RVA: 0xE047EC Offset: 0xE047EC VA: 0xE047EC
	private string <receipt>k__BackingField; // 0x30

	// Properties
	public ProductDefinition definition { get; set; }
	public ProductMetadata metadata { get; set; }
	public bool availableToPurchase { get; set; }
	public string transactionID { get; set; }
	public string receipt { get; set; }

	// Methods

	// RVA: 0x2B66258 Offset: 0x2B66258 VA: 0x2B66258
	internal void .ctor(ProductDefinition definition, ProductMetadata metadata, string receipt) { }

	// RVA: 0x2B66298 Offset: 0x2B66298 VA: 0x2B66298
	internal void .ctor(ProductDefinition definition, ProductMetadata metadata) { }

	[CompilerGeneratedAttribute] // RVA: 0xE0494C Offset: 0xE0494C VA: 0xE0494C
	// RVA: 0x2B662D4 Offset: 0x2B662D4 VA: 0x2B662D4
	public ProductDefinition get_definition() { }

	[CompilerGeneratedAttribute] // RVA: 0xE0495C Offset: 0xE0495C VA: 0xE0495C
	// RVA: 0x2B662DC Offset: 0x2B662DC VA: 0x2B662DC
	private void set_definition(ProductDefinition value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE0496C Offset: 0xE0496C VA: 0xE0496C
	// RVA: 0x2B662E4 Offset: 0x2B662E4 VA: 0x2B662E4
	public ProductMetadata get_metadata() { }

	[CompilerGeneratedAttribute] // RVA: 0xE0497C Offset: 0xE0497C VA: 0xE0497C
	// RVA: 0x2B662EC Offset: 0x2B662EC VA: 0x2B662EC
	internal void set_metadata(ProductMetadata value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE0498C Offset: 0xE0498C VA: 0xE0498C
	// RVA: 0x2B662F4 Offset: 0x2B662F4 VA: 0x2B662F4
	public bool get_availableToPurchase() { }

	[CompilerGeneratedAttribute] // RVA: 0xE0499C Offset: 0xE0499C VA: 0xE0499C
	// RVA: 0x2B662FC Offset: 0x2B662FC VA: 0x2B662FC
	internal void set_availableToPurchase(bool value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE049AC Offset: 0xE049AC VA: 0xE049AC
	// RVA: 0x2B66308 Offset: 0x2B66308 VA: 0x2B66308
	public string get_transactionID() { }

	[CompilerGeneratedAttribute] // RVA: 0xE049BC Offset: 0xE049BC VA: 0xE049BC
	// RVA: 0x2B66310 Offset: 0x2B66310 VA: 0x2B66310
	internal void set_transactionID(string value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE049CC Offset: 0xE049CC VA: 0xE049CC
	// RVA: 0x2B66318 Offset: 0x2B66318 VA: 0x2B66318
	public string get_receipt() { }

	[CompilerGeneratedAttribute] // RVA: 0xE049DC Offset: 0xE049DC VA: 0xE049DC
	// RVA: 0x2B66320 Offset: 0x2B66320 VA: 0x2B66320
	internal void set_receipt(string value) { }

	// RVA: 0x2B66328 Offset: 0x2B66328 VA: 0x2B66328 Slot: 0
	public override bool Equals(object obj) { }

	// RVA: 0x2B663E0 Offset: 0x2B663E0 VA: 0x2B663E0 Slot: 2
	public override int GetHashCode() { }
}

// Namespace: UnityEngine.Purchasing
