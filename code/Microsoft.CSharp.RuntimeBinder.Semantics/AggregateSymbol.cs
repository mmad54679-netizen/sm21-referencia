// namespace: Microsoft.CSharp.RuntimeBinder.Semantics
// kind: class
// source: dump.cs lines 371199-371369

internal class AggregateSymbol : NamespaceOrAggregateSymbol // TypeDefIndex: 6593
{
	// Fields
	public Type AssociatedSystemType; // 0x58
	public Assembly AssociatedAssembly; // 0x60
	private AggregateType _atsInst; // 0x68
	private AggregateType _pBaseClass; // 0x70
	private AggregateType _pUnderlyingType; // 0x78
	private TypeArray _ifaces; // 0x80
	private TypeArray _ifacesAll; // 0x88
	private TypeArray _typeVarsThis; // 0x90
	private TypeArray _typeVarsAll; // 0x98
	private TypeManager _pTypeManager; // 0xA0
	private MethodSymbol _pConvFirst; // 0xA8
	private AggKindEnum _aggKind; // 0xB0
	private bool _isPredefined; // 0xB4
	private PredefinedType _iPredef; // 0xB8
	private bool _isAbstract; // 0xBC
	private bool _isSealed; // 0xBD
	private bool _hasPubNoArgCtor; // 0xBE
	private bool _isSkipUDOps; // 0xBF
	private Nullable<bool> _hasConversion; // 0xC0

	// Properties
	public NamespaceOrAggregateSymbol Parent { get; }

	// Methods

	// RVA: 0x1B931D8 Offset: 0x1B931D8 VA: 0x1B931D8
	public AggregateSymbol GetBaseAgg() { }

	// RVA: 0x1B8808C Offset: 0x1B8808C VA: 0x1B8808C
	public AggregateType getThisType() { }

	// RVA: 0x1B932F4 Offset: 0x1B932F4 VA: 0x1B932F4
	public bool FindBaseAgg(AggregateSymbol agg) { }

	// RVA: 0x1B93338 Offset: 0x1B93338 VA: 0x1B93338
	public NamespaceOrAggregateSymbol get_Parent() { }

	// RVA: 0x1B931EC Offset: 0x1B931EC VA: 0x1B931EC
	public bool isNested() { }

	// RVA: 0x1B93270 Offset: 0x1B93270 VA: 0x1B93270
	public AggregateSymbol GetOuterAgg() { }

	// RVA: 0x1B933BC Offset: 0x1B933BC VA: 0x1B933BC
	public bool isPredefAgg(PredefinedType pt) { }

	// RVA: 0x1B933DC Offset: 0x1B933DC VA: 0x1B933DC
	public AggKindEnum AggKind() { }

	// RVA: 0x1B933E4 Offset: 0x1B933E4 VA: 0x1B933E4
	public void SetAggKind(AggKindEnum aggKind) { }

	// RVA: 0x1B933FC Offset: 0x1B933FC VA: 0x1B933FC
	public bool IsClass() { }

	// RVA: 0x1B9340C Offset: 0x1B9340C VA: 0x1B9340C
	public bool IsDelegate() { }

	// RVA: 0x1B9341C Offset: 0x1B9341C VA: 0x1B9341C
	public bool IsInterface() { }

	// RVA: 0x1B9342C Offset: 0x1B9342C VA: 0x1B9342C
	public bool IsStruct() { }

	// RVA: 0x1B9343C Offset: 0x1B9343C VA: 0x1B9343C
	public bool IsEnum() { }

	// RVA: 0x1B9344C Offset: 0x1B9344C VA: 0x1B9344C
	public bool IsValueType() { }

	// RVA: 0x1B93460 Offset: 0x1B93460 VA: 0x1B93460
	public bool IsRefType() { }

	// RVA: 0x1B93484 Offset: 0x1B93484 VA: 0x1B93484
	public bool IsStatic() { }

	// RVA: 0x1B934A4 Offset: 0x1B934A4 VA: 0x1B934A4
	public bool IsAbstract() { }

	// RVA: 0x1B934AC Offset: 0x1B934AC VA: 0x1B934AC
	public void SetAbstract(bool abstract) { }

	// RVA: 0x1B934B8 Offset: 0x1B934B8 VA: 0x1B934B8
	public bool IsPredefined() { }

	// RVA: 0x1B934C0 Offset: 0x1B934C0 VA: 0x1B934C0
	public void SetPredefined(bool predefined) { }

	// RVA: 0x1B934CC Offset: 0x1B934CC VA: 0x1B934CC
	public PredefinedType GetPredefType() { }

	// RVA: 0x1B934D4 Offset: 0x1B934D4 VA: 0x1B934D4
	public void SetPredefType(PredefinedType predef) { }

	// RVA: 0x1B934DC Offset: 0x1B934DC VA: 0x1B934DC
	public bool IsSealed() { }

	// RVA: 0x1B934E4 Offset: 0x1B934E4 VA: 0x1B934E4
	public void SetSealed(bool sealed) { }

	// RVA: 0x1B934F0 Offset: 0x1B934F0 VA: 0x1B934F0
	public bool HasConversion(SymbolLoader pLoader) { }

	// RVA: 0x1B935D0 Offset: 0x1B935D0 VA: 0x1B935D0
	public void SetHasConversion() { }

	// RVA: 0x1B9363C Offset: 0x1B9363C VA: 0x1B9363C
	public bool HasPubNoArgCtor() { }

	// RVA: 0x1B93644 Offset: 0x1B93644 VA: 0x1B93644
	public void SetHasPubNoArgCtor(bool hasPubNoArgCtor) { }

	// RVA: 0x1B93650 Offset: 0x1B93650 VA: 0x1B93650
	public void SetSkipUDOps(bool skipUDOps) { }

	// RVA: 0x1B9365C Offset: 0x1B9365C VA: 0x1B9365C
	public TypeArray GetTypeVars() { }

	// RVA: 0x1B93664 Offset: 0x1B93664 VA: 0x1B93664
	public void SetTypeVars(TypeArray typeVars) { }

	// RVA: 0x1B93764 Offset: 0x1B93764 VA: 0x1B93764
	public TypeArray GetTypeVarsAll() { }

	// RVA: 0x1B9376C Offset: 0x1B9376C VA: 0x1B9376C
	public AggregateType GetBaseClass() { }

	// RVA: 0x1B93774 Offset: 0x1B93774 VA: 0x1B93774
	public void SetBaseClass(AggregateType baseClass) { }

	// RVA: 0x1B9377C Offset: 0x1B9377C VA: 0x1B9377C
	public AggregateType GetUnderlyingType() { }

	// RVA: 0x1B93784 Offset: 0x1B93784 VA: 0x1B93784
	public void SetUnderlyingType(AggregateType underlyingType) { }

	// RVA: 0x1B9378C Offset: 0x1B9378C VA: 0x1B9378C
	public TypeArray GetIfaces() { }

	// RVA: 0x1B93794 Offset: 0x1B93794 VA: 0x1B93794
	public void SetIfaces(TypeArray ifaces) { }

	// RVA: 0x1B9379C Offset: 0x1B9379C VA: 0x1B9379C
	public TypeArray GetIfacesAll() { }

	// RVA: 0x1B937A4 Offset: 0x1B937A4 VA: 0x1B937A4
	public void SetIfacesAll(TypeArray ifacesAll) { }

	// RVA: 0x1B937AC Offset: 0x1B937AC VA: 0x1B937AC
	public TypeManager GetTypeManager() { }

	// RVA: 0x1B937B4 Offset: 0x1B937B4 VA: 0x1B937B4
	public void SetTypeManager(TypeManager typeManager) { }

	// RVA: 0x1B937BC Offset: 0x1B937BC VA: 0x1B937BC
	public MethodSymbol GetFirstUDConversion() { }

	// RVA: 0x1B937C4 Offset: 0x1B937C4 VA: 0x1B937C4
	public void SetFirstUDConversion(MethodSymbol conv) { }

	// RVA: 0x1B937CC Offset: 0x1B937CC VA: 0x1B937CC
	public bool InternalsVisibleTo(Assembly assembly) { }

	// RVA: 0x1B937F4 Offset: 0x1B937F4 VA: 0x1B937F4
	public void .ctor() { }
}

// Namespace: Microsoft.CSharp.RuntimeBinder.Semantics
