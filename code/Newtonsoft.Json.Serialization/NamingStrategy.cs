// namespace: Newtonsoft.Json.Serialization
// kind: class
// source: dump.cs lines 384863-384918

public abstract class NamingStrategy // TypeDefIndex: 6922
{
	// Fields
	[CompilerGeneratedAttribute] // RVA: 0xE18BCC Offset: 0xE18BCC VA: 0xE18BCC
	private bool <ProcessDictionaryKeys>k__BackingField; // 0x10
	[CompilerGeneratedAttribute] // RVA: 0xE18BDC Offset: 0xE18BDC VA: 0xE18BDC
	private bool <ProcessExtensionDataNames>k__BackingField; // 0x11
	[CompilerGeneratedAttribute] // RVA: 0xE18BEC Offset: 0xE18BEC VA: 0xE18BEC
	private bool <OverrideSpecifiedNames>k__BackingField; // 0x12

	// Properties
	public bool ProcessDictionaryKeys { get; }
	public bool ProcessExtensionDataNames { get; }
	public bool OverrideSpecifiedNames { get; }

	// Methods

	[CompilerGeneratedAttribute] // RVA: 0xE1C2C8 Offset: 0xE1C2C8 VA: 0xE1C2C8
	// RVA: 0x20062A8 Offset: 0x20062A8 VA: 0x20062A8
	public bool get_ProcessDictionaryKeys() { }

	[CompilerGeneratedAttribute] // RVA: 0xE1C2D8 Offset: 0xE1C2D8 VA: 0xE1C2D8
	// RVA: 0x20062B0 Offset: 0x20062B0 VA: 0x20062B0
	public bool get_ProcessExtensionDataNames() { }

	[CompilerGeneratedAttribute] // RVA: 0xE1C2E8 Offset: 0xE1C2E8 VA: 0xE1C2E8
	// RVA: 0x20062B8 Offset: 0x20062B8 VA: 0x20062B8
	public bool get_OverrideSpecifiedNames() { }

	// RVA: 0x20062C0 Offset: 0x20062C0 VA: 0x20062C0 Slot: 4
	public virtual string GetPropertyName(string name, bool hasSpecifiedName) { }

	// RVA: 0x20062E0 Offset: 0x20062E0 VA: 0x20062E0 Slot: 5
	public virtual string GetExtensionDataName(string name) { }

	// RVA: 0x20062FC Offset: 0x20062FC VA: 0x20062FC Slot: 6
	public virtual string GetDictionaryKey(string key) { }

	// RVA: -1 Offset: -1 Slot: 7
	protected abstract string ResolvePropertyName(string name);

	// RVA: 0x2006318 Offset: 0x2006318 VA: 0x2006318 Slot: 2
	public override int GetHashCode() { }

	// RVA: 0x20063C8 Offset: 0x20063C8 VA: 0x20063C8 Slot: 0
	public override bool Equals(object obj) { }

	[NullableContextAttribute] // RVA: 0xE1C2F8 Offset: 0xE1C2F8 VA: 0xE1C2F8
	// RVA: 0x2006458 Offset: 0x2006458 VA: 0x2006458
	protected bool Equals(NamingStrategy other) { }

	// RVA: 0x2006564 Offset: 0x2006564 VA: 0x2006564
	protected void .ctor() { }
}

// Namespace: Newtonsoft.Json.Serialization
