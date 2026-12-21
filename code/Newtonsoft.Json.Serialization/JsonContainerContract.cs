// namespace: Newtonsoft.Json.Serialization
// kind: class
// source: dump.cs lines 382953-383023

public class JsonContainerContract : JsonContract // TypeDefIndex: 6891
{
	// Fields
	private JsonContract _itemContract; // 0x90
	private JsonContract _finalItemContract; // 0x98
	[CompilerGeneratedAttribute] // RVA: 0xE17B30 Offset: 0xE17B30 VA: 0xE17B30
	private JsonConverter <ItemConverter>k__BackingField; // 0xA0
	[CompilerGeneratedAttribute] // RVA: 0xE17B40 Offset: 0xE17B40 VA: 0xE17B40
	private Nullable<bool> <ItemIsReference>k__BackingField; // 0xA8
	[CompilerGeneratedAttribute] // RVA: 0xE17B50 Offset: 0xE17B50 VA: 0xE17B50
	private Nullable<ReferenceLoopHandling> <ItemReferenceLoopHandling>k__BackingField; // 0xAC
	[CompilerGeneratedAttribute] // RVA: 0xE17B60 Offset: 0xE17B60 VA: 0xE17B60
	private Nullable<TypeNameHandling> <ItemTypeNameHandling>k__BackingField; // 0xB4

	// Properties
	internal JsonContract ItemContract { get; set; }
	internal JsonContract FinalItemContract { get; }
	public JsonConverter ItemConverter { get; set; }
	public Nullable<bool> ItemIsReference { get; set; }
	public Nullable<ReferenceLoopHandling> ItemReferenceLoopHandling { get; set; }
	public Nullable<TypeNameHandling> ItemTypeNameHandling { get; set; }

	// Methods

	// RVA: 0x1ADC7E4 Offset: 0x1ADC7E4 VA: 0x1ADC7E4
	internal JsonContract get_ItemContract() { }

	// RVA: 0x1ADC7EC Offset: 0x1ADC7EC VA: 0x1ADC7EC
	internal void set_ItemContract(JsonContract value) { }

	// RVA: 0x1ADC834 Offset: 0x1ADC834 VA: 0x1ADC834
	internal JsonContract get_FinalItemContract() { }

	[CompilerGeneratedAttribute] // RVA: 0xE1B794 Offset: 0xE1B794 VA: 0xE1B794
	// RVA: 0x1ADC83C Offset: 0x1ADC83C VA: 0x1ADC83C
	public JsonConverter get_ItemConverter() { }

	[CompilerGeneratedAttribute] // RVA: 0xE1B7A4 Offset: 0xE1B7A4 VA: 0xE1B7A4
	// RVA: 0x1ADC844 Offset: 0x1ADC844 VA: 0x1ADC844
	public void set_ItemConverter(JsonConverter value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE1B7B4 Offset: 0xE1B7B4 VA: 0xE1B7B4
	// RVA: 0x1ADC84C Offset: 0x1ADC84C VA: 0x1ADC84C
	public Nullable<bool> get_ItemIsReference() { }

	[CompilerGeneratedAttribute] // RVA: 0xE1B7C4 Offset: 0xE1B7C4 VA: 0xE1B7C4
	// RVA: 0x1ADC854 Offset: 0x1ADC854 VA: 0x1ADC854
	public void set_ItemIsReference(Nullable<bool> value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE1B7D4 Offset: 0xE1B7D4 VA: 0xE1B7D4
	// RVA: 0x1ADC85C Offset: 0x1ADC85C VA: 0x1ADC85C
	public Nullable<ReferenceLoopHandling> get_ItemReferenceLoopHandling() { }

	[CompilerGeneratedAttribute] // RVA: 0xE1B7E4 Offset: 0xE1B7E4 VA: 0xE1B7E4
	// RVA: 0x1ADC864 Offset: 0x1ADC864 VA: 0x1ADC864
	public void set_ItemReferenceLoopHandling(Nullable<ReferenceLoopHandling> value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE1B7F4 Offset: 0xE1B7F4 VA: 0xE1B7F4
	// RVA: 0x1ADC86C Offset: 0x1ADC86C VA: 0x1ADC86C
	public Nullable<TypeNameHandling> get_ItemTypeNameHandling() { }

	[CompilerGeneratedAttribute] // RVA: 0xE1B804 Offset: 0xE1B804 VA: 0xE1B804
	// RVA: 0x1ADC874 Offset: 0x1ADC874 VA: 0x1ADC874
	public void set_ItemTypeNameHandling(Nullable<TypeNameHandling> value) { }

	[NullableContextAttribute] // RVA: 0xE1B814 Offset: 0xE1B814 VA: 0xE1B814
	// RVA: 0x1ADBFD0 Offset: 0x1ADBFD0 VA: 0x1ADBFD0
	internal void .ctor(Type underlyingType) { }
}

// Namespace: Newtonsoft.Json.Serialization
