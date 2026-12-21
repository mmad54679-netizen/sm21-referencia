// namespace: Microsoft.CSharp.RuntimeBinder.Semantics
// kind: class
// source: dump.cs lines 369276-369346

internal sealed class BindingContext // TypeDefIndex: 6542
{
	// Fields
	[CompilerGeneratedAttribute] // RVA: 0xE11154 Offset: 0xE11154 VA: 0xE11154
	private readonly SymbolLoader <SymbolLoader>k__BackingField; // 0x10
	[CompilerGeneratedAttribute] // RVA: 0xE11164 Offset: 0xE11164 VA: 0xE11164
	private AggregateDeclaration <ContextForMemberLookup>k__BackingField; // 0x18
	[CompilerGeneratedAttribute] // RVA: 0xE11174 Offset: 0xE11174 VA: 0xE11174
	private readonly CSemanticChecker <SemanticChecker>k__BackingField; // 0x20
	[CompilerGeneratedAttribute] // RVA: 0xE11184 Offset: 0xE11184 VA: 0xE11184
	private readonly ExprFactory <ExprFactory>k__BackingField; // 0x28
	[CompilerGeneratedAttribute] // RVA: 0xE11194 Offset: 0xE11194 VA: 0xE11194
	private bool <CheckedNormal>k__BackingField; // 0x30
	[CompilerGeneratedAttribute] // RVA: 0xE111A4 Offset: 0xE111A4 VA: 0xE111A4
	private bool <CheckedConstant>k__BackingField; // 0x31

	// Properties
	public SymbolLoader SymbolLoader { get; }
	public AggregateDeclaration ContextForMemberLookup { get; set; }
	public CSemanticChecker SemanticChecker { get; }
	public ExprFactory ExprFactory { get; }
	public bool CheckedNormal { get; set; }
	public bool CheckedConstant { get; set; }

	// Methods

	// RVA: 0x1B8CEE0 Offset: 0x1B8CEE0 VA: 0x1B8CEE0
	public void .ctor(CSemanticChecker semanticChecker, ExprFactory exprFactory) { }

	// RVA: 0x1B94B3C Offset: 0x1B94B3C VA: 0x1B94B3C
	public void .ctor(BindingContext parent) { }

	[CompilerGeneratedAttribute] // RVA: 0xE118C4 Offset: 0xE118C4 VA: 0xE118C4
	// RVA: 0x1B94BA0 Offset: 0x1B94BA0 VA: 0x1B94BA0
	public SymbolLoader get_SymbolLoader() { }

	[CompilerGeneratedAttribute] // RVA: 0xE118D4 Offset: 0xE118D4 VA: 0xE118D4
	// RVA: 0x1B94BA8 Offset: 0x1B94BA8 VA: 0x1B94BA8
	public AggregateDeclaration get_ContextForMemberLookup() { }

	[CompilerGeneratedAttribute] // RVA: 0xE118E4 Offset: 0xE118E4 VA: 0xE118E4
	// RVA: 0x1B94BB0 Offset: 0x1B94BB0 VA: 0x1B94BB0
	public void set_ContextForMemberLookup(AggregateDeclaration value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE118F4 Offset: 0xE118F4 VA: 0xE118F4
	// RVA: 0x1B94BB8 Offset: 0x1B94BB8 VA: 0x1B94BB8
	public CSemanticChecker get_SemanticChecker() { }

	[CompilerGeneratedAttribute] // RVA: 0xE11904 Offset: 0xE11904 VA: 0xE11904
	// RVA: 0x1B94BC0 Offset: 0x1B94BC0 VA: 0x1B94BC0
	public ExprFactory get_ExprFactory() { }

	[CompilerGeneratedAttribute] // RVA: 0xE11914 Offset: 0xE11914 VA: 0xE11914
	// RVA: 0x1B94BC8 Offset: 0x1B94BC8 VA: 0x1B94BC8
	public bool get_CheckedNormal() { }

	[CompilerGeneratedAttribute] // RVA: 0xE11924 Offset: 0xE11924 VA: 0xE11924
	// RVA: 0x1B94BD0 Offset: 0x1B94BD0 VA: 0x1B94BD0
	public void set_CheckedNormal(bool value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE11934 Offset: 0xE11934 VA: 0xE11934
	// RVA: 0x1B94BDC Offset: 0x1B94BDC VA: 0x1B94BDC
	public bool get_CheckedConstant() { }

	[CompilerGeneratedAttribute] // RVA: 0xE11944 Offset: 0xE11944 VA: 0xE11944
	// RVA: 0x1B94BE4 Offset: 0x1B94BE4 VA: 0x1B94BE4
	public void set_CheckedConstant(bool value) { }
}

// Namespace: Microsoft.CSharp.RuntimeBinder.Semantics
[FlagsAttribute] // RVA: 0xE10E9C Offset: 0xE10E9C VA: 0xE10E9C
