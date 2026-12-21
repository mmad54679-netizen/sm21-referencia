// namespace: Microsoft.CSharp.RuntimeBinder.Semantics
// kind: class
// source: dump.cs lines 372170-372193

internal sealed class SYMTBL // TypeDefIndex: 6616
{
	// Fields
	private readonly Dictionary<SYMTBL.Key, Symbol> _dictionary; // 0x10

	// Methods

	// RVA: 0x1C66F08 Offset: 0x1C66F08 VA: 0x1C66F08
	public void .ctor() { }

	// RVA: 0x1C66F7C Offset: 0x1C66F7C VA: 0x1C66F7C
	public Symbol LookupSym(Name name, ParentSymbol parent, symbmask_t kindmask) { }

	// RVA: 0x1C670C0 Offset: 0x1C670C0 VA: 0x1C670C0
	public void InsertChild(ParentSymbol parent, Symbol child) { }

	// RVA: 0x1C670DC Offset: 0x1C670DC VA: 0x1C670DC
	private void InsertChildNoGrow(Symbol child) { }

	// RVA: 0x1C6708C Offset: 0x1C6708C VA: 0x1C6708C
	private static Symbol FindCorrectKind(Symbol sym, symbmask_t kindmask) { }
}

// Namespace: 
