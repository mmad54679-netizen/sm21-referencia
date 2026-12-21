// namespace: (global)
// kind: class
// source: dump.cs lines 369111-369148

internal sealed class ExpressionBinder.GroupToArgsBinderResult // TypeDefIndex: 6537
{
	// Fields
	public MethPropWithInst BestResult; // 0x10
	public MethPropWithInst AmbiguousResult; // 0x18
	private MethPropWithInst InaccessibleResult; // 0x20
	private MethPropWithInst UninferableResult; // 0x28
	private MethPropWithInst InconvertibleResult; // 0x30
	private readonly List<MethPropWithInst> _inconvertibleResults; // 0x38

	// Methods

	// RVA: 0x20BC35C Offset: 0x20BC35C VA: 0x20BC35C
	public MethPropWithInst GetBestResult() { }

	// RVA: 0x20BC364 Offset: 0x20BC364 VA: 0x20BC364
	public MethPropWithInst GetInaccessibleResult() { }

	// RVA: 0x20BC36C Offset: 0x20BC36C VA: 0x20BC36C
	public MethPropWithInst GetUninferableResult() { }

	// RVA: 0x20B826C Offset: 0x20B826C VA: 0x20B826C
	public void .ctor() { }

	// RVA: 0x20BBF7C Offset: 0x20BBF7C VA: 0x20BBF7C
	public void AddInconvertibleResult(MethodSymbol method, AggregateType currentType, TypeArray currentTypeArgs) { }

	// RVA: 0x20BC374 Offset: 0x20BC374 VA: 0x20BC374
	private static int NumberOfErrorTypes(TypeArray pTypeArgs) { }

	// RVA: 0x20BC430 Offset: 0x20BC430 VA: 0x20BC430
	private static bool IsBetterThanCurrent(TypeArray pTypeArgs1, TypeArray pTypeArgs2) { }

	// RVA: 0x20BBC7C Offset: 0x20BBC7C VA: 0x20BBC7C
	public bool IsBetterUninferableResult(TypeArray pTypeArguments) { }
}

// Namespace: 
