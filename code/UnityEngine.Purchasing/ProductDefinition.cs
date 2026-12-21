// namespace: UnityEngine.Purchasing
// kind: class
// source: dump.cs lines 352759-352838

public class ProductDefinition // TypeDefIndex: 6056
{
	// Fields
	[CompilerGeneratedAttribute] // RVA: 0xE047FC Offset: 0xE047FC VA: 0xE047FC
	private string <id>k__BackingField; // 0x10
	[CompilerGeneratedAttribute] // RVA: 0xE0480C Offset: 0xE0480C VA: 0xE0480C
	private string <storeSpecificId>k__BackingField; // 0x18
	[CompilerGeneratedAttribute] // RVA: 0xE0481C Offset: 0xE0481C VA: 0xE0481C
	private ProductType <type>k__BackingField; // 0x20
	[CompilerGeneratedAttribute] // RVA: 0xE0482C Offset: 0xE0482C VA: 0xE0482C
	private bool <enabled>k__BackingField; // 0x24
	private List<PayoutDefinition> m_Payouts; // 0x28

	// Properties
	public string id { get; set; }
	public string storeSpecificId { get; set; }
	public ProductType type { get; set; }
	public bool enabled { get; set; }
	public IEnumerable<PayoutDefinition> payouts { get; }

	// Methods

	// RVA: 0x2B65C7C Offset: 0x2B65C7C VA: 0x2B65C7C
	public void .ctor(string id, string storeSpecificId, ProductType type) { }

	// RVA: 0x2B66824 Offset: 0x2B66824 VA: 0x2B66824
	public void .ctor(string id, string storeSpecificId, ProductType type, bool enabled) { }

	// RVA: 0x2B66830 Offset: 0x2B66830 VA: 0x2B66830
	public void .ctor(string id, string storeSpecificId, ProductType type, bool enabled, IEnumerable<PayoutDefinition> payouts) { }

	// RVA: 0x2B668E8 Offset: 0x2B668E8 VA: 0x2B668E8
	public void .ctor(string id, ProductType type) { }

	[CompilerGeneratedAttribute] // RVA: 0xE049EC Offset: 0xE049EC VA: 0xE049EC
	// RVA: 0x2B668FC Offset: 0x2B668FC VA: 0x2B668FC
	public string get_id() { }

	[CompilerGeneratedAttribute] // RVA: 0xE049FC Offset: 0xE049FC VA: 0xE049FC
	// RVA: 0x2B66904 Offset: 0x2B66904 VA: 0x2B66904
	private void set_id(string value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE04A0C Offset: 0xE04A0C VA: 0xE04A0C
	// RVA: 0x2B6690C Offset: 0x2B6690C VA: 0x2B6690C
	public string get_storeSpecificId() { }

	[CompilerGeneratedAttribute] // RVA: 0xE04A1C Offset: 0xE04A1C VA: 0xE04A1C
	// RVA: 0x2B66914 Offset: 0x2B66914 VA: 0x2B66914
	private void set_storeSpecificId(string value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE04A2C Offset: 0xE04A2C VA: 0xE04A2C
	// RVA: 0x2B6691C Offset: 0x2B6691C VA: 0x2B6691C
	public ProductType get_type() { }

	[CompilerGeneratedAttribute] // RVA: 0xE04A3C Offset: 0xE04A3C VA: 0xE04A3C
	// RVA: 0x2B66924 Offset: 0x2B66924 VA: 0x2B66924
	private void set_type(ProductType value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE04A4C Offset: 0xE04A4C VA: 0xE04A4C
	// RVA: 0x2B6692C Offset: 0x2B6692C VA: 0x2B6692C
	public bool get_enabled() { }

	[CompilerGeneratedAttribute] // RVA: 0xE04A5C Offset: 0xE04A5C VA: 0xE04A5C
	// RVA: 0x2B66934 Offset: 0x2B66934 VA: 0x2B66934
	private void set_enabled(bool value) { }

	// RVA: 0x2B66940 Offset: 0x2B66940 VA: 0x2B66940 Slot: 0
	public override bool Equals(object obj) { }

	// RVA: 0x2B669F0 Offset: 0x2B669F0 VA: 0x2B669F0 Slot: 2
	public override int GetHashCode() { }

	// RVA: 0x2B66A10 Offset: 0x2B66A10 VA: 0x2B66A10
	public IEnumerable<PayoutDefinition> get_payouts() { }

	// RVA: 0x2B65C88 Offset: 0x2B65C88 VA: 0x2B65C88
	internal void SetPayouts(IEnumerable<PayoutDefinition> newPayouts) { }
}

// Namespace: UnityEngine.Purchasing
