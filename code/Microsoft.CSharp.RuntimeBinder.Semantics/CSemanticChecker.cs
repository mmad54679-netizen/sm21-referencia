// namespace: Microsoft.CSharp.RuntimeBinder.Semantics
// kind: class
// source: dump.cs lines 371083-371146

internal sealed class CSemanticChecker // TypeDefIndex: 6590
{
	// Fields
	[CompilerGeneratedAttribute] // RVA: 0xE111F4 Offset: 0xE111F4 VA: 0xE111F4
	private readonly SymbolLoader <SymbolLoader>k__BackingField; // 0x10

	// Properties
	public SymbolLoader SymbolLoader { get; }
	public ErrorHandling ErrorContext { get; }

	// Methods

	// RVA: 0x1B95F9C Offset: 0x1B95F9C VA: 0x1B95F9C
	public void CheckForStaticClass(Symbol symCtx, CType CType, ErrorCode err) { }

	// RVA: 0x1B961B4 Offset: 0x1B961B4 VA: 0x1B961B4
	public ACCESSERROR CheckAccess2(Symbol symCheck, AggregateType atsCheck, Symbol symWhere, CType typeThru) { }

	// RVA: 0x1B964C8 Offset: 0x1B964C8 VA: 0x1B964C8
	public bool CheckTypeAccess(CType type, Symbol symWhere) { }

	// RVA: 0x1B96034 Offset: 0x1B96034 VA: 0x1B96034
	public RuntimeBinderException ReportStaticClassError(Symbol symCtx, CType CType, ErrorCode err) { }

	[CompilerGeneratedAttribute] // RVA: 0xE11B38 Offset: 0xE11B38 VA: 0xE11B38
	// RVA: 0x1B96610 Offset: 0x1B96610 VA: 0x1B96610
	public SymbolLoader get_SymbolLoader() { }

	// RVA: 0x1B90B64 Offset: 0x1B90B64 VA: 0x1B90B64
	public ErrorHandling get_ErrorContext() { }

	// RVA: 0x1B8CE8C Offset: 0x1B8CE8C VA: 0x1B8CE8C
	public NameManager GetNameManager() { }

	// RVA: 0x1B8CEA8 Offset: 0x1B8CEA8 VA: 0x1B8CEA8
	public TypeManager GetTypeManager() { }

	// RVA: 0x1B8CE70 Offset: 0x1B8CE70 VA: 0x1B8CE70
	public BSYMMGR getBSymmgr() { }

	// RVA: 0x1B8D5A4 Offset: 0x1B8D5A4 VA: 0x1B8D5A4
	public SymFactory GetGlobalSymbolFactory() { }

	// RVA: 0x1B8CEC4 Offset: 0x1B8CEC4 VA: 0x1B8CEC4
	public PredefinedTypes getPredefTypes() { }

	// RVA: 0x1B96280 Offset: 0x1B96280 VA: 0x1B96280
	private ACCESSERROR CheckAccessCore(Symbol symCheck, AggregateType atsCheck, Symbol symWhere, CType typeThru) { }

	// RVA: 0x1B95AA0 Offset: 0x1B95AA0 VA: 0x1B95AA0
	public static bool CheckBogus(Symbol sym) { }

	// RVA: 0x1B96618 Offset: 0x1B96618 VA: 0x1B96618
	public RuntimeBinderException ReportAccessError(SymWithType swtBad, Symbol symWhere, CType typeQual) { }

	// RVA: 0x1B95A84 Offset: 0x1B95A84 VA: 0x1B95A84
	public bool CheckAccess(Symbol symCheck, AggregateType atsCheck, Symbol symWhere, CType typeThru) { }

	// RVA: 0x1B8CE08 Offset: 0x1B8CE08 VA: 0x1B8CE08
	public void .ctor() { }
}

// Namespace: Microsoft.CSharp.RuntimeBinder.Semantics
[FlagsAttribute] // RVA: 0xE10F4C Offset: 0xE10F4C VA: 0xE10F4C
