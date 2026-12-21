// namespace: Microsoft.CSharp.RuntimeBinder.Errors
// kind: class
// source: dump.cs lines 375554-375646

internal sealed class UserStringBuilder // TypeDefIndex: 6709
{
	// Fields
	private bool m_buildingInProgress; // 0x10
	private GlobalSymbolContext m_globalSymbols; // 0x18
	private StringBuilder m_strBuilder; // 0x20

	// Methods

	// RVA: 0x1B87220 Offset: 0x1B87220 VA: 0x1B87220
	public void .ctor(GlobalSymbolContext globalSymbols) { }

	// RVA: 0x1B87AB0 Offset: 0x1B87AB0 VA: 0x1B87AB0
	private void BeginString() { }

	// RVA: 0x1B87B18 Offset: 0x1B87B18 VA: 0x1B87B18
	private void EndString(out string s) { }

	// RVA: 0x1B87B5C Offset: 0x1B87B5C VA: 0x1B87B5C
	private void ErrSK(out string psz, SYMKIND sk) { }

	// RVA: 0x1B87BC4 Offset: 0x1B87BC4 VA: 0x1B87BC4
	private void ErrAppendParamList(TypeArray params, bool isVarargs, bool isParamArray) { }

	// RVA: 0x1B87D3C Offset: 0x1B87D3C VA: 0x1B87D3C
	private void ErrAppendString(string str) { }

	// RVA: 0x1B87D60 Offset: 0x1B87D60 VA: 0x1B87D60
	private void ErrAppendChar(char ch) { }

	// RVA: 0x1B87D7C Offset: 0x1B87D7C VA: 0x1B87D7C
	private void ErrAppendPrintf(string format, object[] args) { }

	// RVA: 0x1B87E1C Offset: 0x1B87E1C VA: 0x1B87E1C
	private void ErrAppendName(Name name) { }

	// RVA: 0x1B87ECC Offset: 0x1B87ECC VA: 0x1B87ECC
	private void ErrAppendMethodParentSym(MethodSymbol sym, SubstContext pcxt, out TypeArray substMethTyParams) { }

	// RVA: 0x1B87EE8 Offset: 0x1B87EE8 VA: 0x1B87EE8
	private void ErrAppendParentSym(Symbol sym, SubstContext pctx) { }

	// RVA: 0x1B87F00 Offset: 0x1B87F00 VA: 0x1B87F00
	private void ErrAppendParentCore(Symbol parent, SubstContext pctx) { }

	// RVA: 0x1B88100 Offset: 0x1B88100 VA: 0x1B88100
	private void ErrAppendTypeParameters(TypeArray params, SubstContext pctx, bool forClass) { }

	// RVA: 0x1B88254 Offset: 0x1B88254 VA: 0x1B88254
	private void ErrAppendMethod(MethodSymbol meth, SubstContext pctx, bool fArgs) { }

	// RVA: 0x1B88F64 Offset: 0x1B88F64 VA: 0x1B88F64
	private void ErrAppendIndexer(IndexerSymbol indexer, SubstContext pctx) { }

	// RVA: 0x1B89020 Offset: 0x1B89020 VA: 0x1B89020
	private void ErrAppendProperty(PropertySymbol prop, SubstContext pctx) { }

	// RVA: 0x1B89200 Offset: 0x1B89200 VA: 0x1B89200
	private void ErrAppendEvent(EventSymbol event, SubstContext pctx) { }

	// RVA: 0x1B89204 Offset: 0x1B89204 VA: 0x1B89204
	private void ErrAppendId(MessageID id) { }

	// RVA: 0x1B880F8 Offset: 0x1B880F8 VA: 0x1B880F8
	private void ErrAppendSym(Symbol sym, SubstContext pctx) { }

	// RVA: 0x1B8866C Offset: 0x1B8866C VA: 0x1B8866C
	private void ErrAppendSym(Symbol sym, SubstContext pctx, bool fArgs) { }

	// RVA: 0x1B87D58 Offset: 0x1B87D58 VA: 0x1B87D58
	private void ErrAppendType(CType pType, SubstContext pCtx) { }

	// RVA: 0x1B88A18 Offset: 0x1B88A18 VA: 0x1B88A18
	private void ErrAppendType(CType pType, SubstContext pctx, bool fArgs) { }

	// RVA: 0x1B87860 Offset: 0x1B87860 VA: 0x1B87860
	public bool ErrArgToString(out string psz, ErrArg parg, out bool fUserStrings) { }

	// RVA: 0x1B89338 Offset: 0x1B89338 VA: 0x1B89338
	private NameManager GetNameManager() { }

	// RVA: 0x1B88070 Offset: 0x1B88070 VA: 0x1B88070
	private TypeManager GetTypeManager() { }

	// RVA: 0x1B88054 Offset: 0x1B88054 VA: 0x1B88054
	private BSYMMGR getBSymmgr() { }

	// RVA: 0x1B87B9C Offset: 0x1B87B9C VA: 0x1B87B9C
	private void ErrId(out string s, MessageID id) { }
}

// Namespace: 
[CompilerGeneratedAttribute] // RVA: 0xE11034 Offset: 0xE11034 VA: 0xE11034
