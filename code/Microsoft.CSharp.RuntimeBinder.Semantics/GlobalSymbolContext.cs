// namespace: Microsoft.CSharp.RuntimeBinder.Semantics
// kind: class
// source: dump.cs lines 370287-370331

internal sealed class GlobalSymbolContext // TypeDefIndex: 6571
{
	// Fields
	private readonly PredefinedTypes _predefTypes; // 0x10
	private readonly NameManager _nameManager; // 0x18
	[CompilerGeneratedAttribute] // RVA: 0xE111C4 Offset: 0xE111C4 VA: 0xE111C4
	private readonly TypeManager <TypeManager>k__BackingField; // 0x20
	[CompilerGeneratedAttribute] // RVA: 0xE111D4 Offset: 0xE111D4 VA: 0xE111D4
	private readonly BSYMMGR <GlobalSymbols>k__BackingField; // 0x28

	// Properties
	public TypeManager TypeManager { get; }
	private BSYMMGR GlobalSymbols { get; }

	// Methods

	// RVA: 0x20C17C8 Offset: 0x20C17C8 VA: 0x20C17C8
	public void .ctor(NameManager namemgr) { }

	[CompilerGeneratedAttribute] // RVA: 0xE11B08 Offset: 0xE11B08 VA: 0xE11B08
	// RVA: 0x20C189C Offset: 0x20C189C VA: 0x20C189C
	public TypeManager get_TypeManager() { }

	// RVA: 0x20C18A4 Offset: 0x20C18A4 VA: 0x20C18A4
	public TypeManager GetTypes() { }

	[CompilerGeneratedAttribute] // RVA: 0xE11B18 Offset: 0xE11B18 VA: 0xE11B18
	// RVA: 0x20C18AC Offset: 0x20C18AC VA: 0x20C18AC
	private BSYMMGR get_GlobalSymbols() { }

	// RVA: 0x20C18B4 Offset: 0x20C18B4 VA: 0x20C18B4
	public BSYMMGR GetGlobalSymbols() { }

	// RVA: 0x20C18BC Offset: 0x20C18BC VA: 0x20C18BC
	public NameManager GetNameManager() { }

	// RVA: 0x20C18C4 Offset: 0x20C18C4 VA: 0x20C18C4
	public PredefinedTypes GetPredefTypes() { }

	// RVA: 0x20C18CC Offset: 0x20C18CC VA: 0x20C18CC
	public SymFactory GetGlobalSymbolFactory() { }
}

// Namespace: Microsoft.CSharp.RuntimeBinder.Semantics
[FlagsAttribute] // RVA: 0xE10F2C Offset: 0xE10F2C VA: 0xE10F2C
