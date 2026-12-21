// namespace: UnityEngine.Purchasing.Extension
// kind: class
// source: dump.cs lines 353456-353519

public class ProductDescription // TypeDefIndex: 6081
{
	// Fields
	[CompilerGeneratedAttribute] // RVA: 0xE048CC Offset: 0xE048CC VA: 0xE048CC
	private string <storeSpecificId>k__BackingField; // 0x10
	public ProductType type; // 0x18
	[CompilerGeneratedAttribute] // RVA: 0xE048DC Offset: 0xE048DC VA: 0xE048DC
	private ProductMetadata <metadata>k__BackingField; // 0x20
	[CompilerGeneratedAttribute] // RVA: 0xE048EC Offset: 0xE048EC VA: 0xE048EC
	private string <receipt>k__BackingField; // 0x28
	[CompilerGeneratedAttribute] // RVA: 0xE048FC Offset: 0xE048FC VA: 0xE048FC
	private string <transactionId>k__BackingField; // 0x30

	// Properties
	public string storeSpecificId { get; set; }
	public ProductMetadata metadata { get; set; }
	public string receipt { get; set; }
	public string transactionId { get; set; }

	// Methods

	// RVA: 0x2B65E04 Offset: 0x2B65E04 VA: 0x2B65E04
	public void .ctor(string id, ProductMetadata metadata, string receipt, string transactionId) { }

	// RVA: 0x2B65E54 Offset: 0x2B65E54 VA: 0x2B65E54
	public void .ctor(string id, ProductMetadata metadata, string receipt, string transactionId, ProductType type) { }

	// RVA: 0x2B65EAC Offset: 0x2B65EAC VA: 0x2B65EAC
	public void .ctor(string id, ProductMetadata metadata) { }

	[CompilerGeneratedAttribute] // RVA: 0xE04B8C Offset: 0xE04B8C VA: 0xE04B8C
	// RVA: 0x2B65EEC Offset: 0x2B65EEC VA: 0x2B65EEC
	public string get_storeSpecificId() { }

	[CompilerGeneratedAttribute] // RVA: 0xE04B9C Offset: 0xE04B9C VA: 0xE04B9C
	// RVA: 0x2B65EF4 Offset: 0x2B65EF4 VA: 0x2B65EF4
	private void set_storeSpecificId(string value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE04BAC Offset: 0xE04BAC VA: 0xE04BAC
	// RVA: 0x2B65EFC Offset: 0x2B65EFC VA: 0x2B65EFC
	public ProductMetadata get_metadata() { }

	[CompilerGeneratedAttribute] // RVA: 0xE04BBC Offset: 0xE04BBC VA: 0xE04BBC
	// RVA: 0x2B65F04 Offset: 0x2B65F04 VA: 0x2B65F04
	private void set_metadata(ProductMetadata value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE04BCC Offset: 0xE04BCC VA: 0xE04BCC
	// RVA: 0x2B65F0C Offset: 0x2B65F0C VA: 0x2B65F0C
	public string get_receipt() { }

	[CompilerGeneratedAttribute] // RVA: 0xE04BDC Offset: 0xE04BDC VA: 0xE04BDC
	// RVA: 0x2B65F14 Offset: 0x2B65F14 VA: 0x2B65F14
	private void set_receipt(string value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE04BEC Offset: 0xE04BEC VA: 0xE04BEC
	// RVA: 0x2B65F1C Offset: 0x2B65F1C VA: 0x2B65F1C
	public string get_transactionId() { }

	[CompilerGeneratedAttribute] // RVA: 0xE04BFC Offset: 0xE04BFC VA: 0xE04BFC
	// RVA: 0x2B65F24 Offset: 0x2B65F24 VA: 0x2B65F24
	public void set_transactionId(string value) { }
}

// Namespace: UnityEngine.Purchasing.Extension
