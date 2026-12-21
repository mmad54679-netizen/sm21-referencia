// namespace: Microsoft.CSharp.RuntimeBinder.Semantics
// kind: class
// source: dump.cs lines 371837-371901

internal abstract class Symbol // TypeDefIndex: 6610
{
	// Fields
	private SYMKIND _kind; // 0x10
	private ACCESS _access; // 0x14
	public Name name; // 0x18
	public ParentSymbol parent; // 0x20
	public Symbol nextChild; // 0x28
	public Symbol nextSameName; // 0x30

	// Properties
	public bool isStatic { get; }

	// Methods

	// RVA: 0x1C68434 Offset: 0x1C68434 VA: 0x1C68434
	public ACCESS GetAccess() { }

	// RVA: 0x1C6843C Offset: 0x1C6843C VA: 0x1C6843C
	public void SetAccess(ACCESS access) { }

	// RVA: 0x1C68444 Offset: 0x1C68444 VA: 0x1C68444
	public SYMKIND getKind() { }

	// RVA: 0x1C6844C Offset: 0x1C6844C VA: 0x1C6844C
	public void setKind(SYMKIND kind) { }

	// RVA: 0x1C671DC Offset: 0x1C671DC VA: 0x1C671DC
	public symbmask_t mask() { }

	// RVA: 0x1C68454 Offset: 0x1C68454 VA: 0x1C68454
	public CType getType() { }

	// RVA: 0x1C68538 Offset: 0x1C68538 VA: 0x1C68538
	public bool get_isStatic() { }

	// RVA: 0x1C6863C Offset: 0x1C6863C VA: 0x1C6863C
	private Assembly GetAssembly() { }

	// RVA: 0x1C68768 Offset: 0x1C68768 VA: 0x1C68768
	private bool InternalsVisibleTo(Assembly assembly) { }

	// RVA: 0x1C688B0 Offset: 0x1C688B0 VA: 0x1C688B0
	public bool SameAssemOrFriend(Symbol sym) { }

	// RVA: 0x1C68910 Offset: 0x1C68910 VA: 0x1C68910
	public bool IsVirtual() { }

	// RVA: 0x1C68A0C Offset: 0x1C68A0C VA: 0x1C68A0C
	public bool IsOverride() { }

	// RVA: 0x1C68AD8 Offset: 0x1C68AD8 VA: 0x1C68AD8
	public bool IsHideByName() { }

	// RVA: 0x1C68BB0 Offset: 0x1C68BB0 VA: 0x1C68BB0
	public Symbol SymBaseVirtual() { }

	// RVA: 0x1C68C40 Offset: 0x1C68C40 VA: 0x1C68C40
	public bool isUserCallable() { }

	// RVA: 0x1C6076C Offset: 0x1C6076C VA: 0x1C6076C
	protected void .ctor() { }
}

// Namespace: Microsoft.CSharp.RuntimeBinder.Semantics
