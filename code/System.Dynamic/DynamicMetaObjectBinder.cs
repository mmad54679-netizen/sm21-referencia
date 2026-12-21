// namespace: System.Dynamic
// kind: class
// source: dump.cs lines 258095-258131

public abstract class DynamicMetaObjectBinder : CallSiteBinder // TypeDefIndex: 3701
{
	// Properties
	public virtual Type ReturnType { get; }
	internal virtual bool IsStandardBinder { get; }

	// Methods

	// RVA: 0x22B1994 Offset: 0x22B1994 VA: 0x22B1994
	protected void .ctor() { }

	// RVA: 0x22B2564 Offset: 0x22B2564 VA: 0x22B2564 Slot: 6
	public virtual Type get_ReturnType() { }

	// RVA: 0x22B25D4 Offset: 0x22B25D4 VA: 0x22B25D4 Slot: 4
	public sealed override Expression Bind(object[] args, ReadOnlyCollection<ParameterExpression> parameters, LabelTarget returnLabel) { }

	// RVA: 0x22B2CA8 Offset: 0x22B2CA8 VA: 0x22B2CA8
	private static DynamicMetaObject[] CreateArgumentMetaObjects(object[] args, ReadOnlyCollection<ParameterExpression> parameters) { }

	// RVA: -1 Offset: -1 Slot: 7
	public abstract DynamicMetaObject Bind(DynamicMetaObject target, DynamicMetaObject[] args);

	// RVA: 0x22B306C Offset: 0x22B306C VA: 0x22B306C
	public Expression GetUpdateExpression(Type type) { }

	// RVA: 0x22B314C Offset: 0x22B314C VA: 0x22B314C
	public DynamicMetaObject Defer(DynamicMetaObject target, DynamicMetaObject[] args) { }

	// RVA: 0x22B3284 Offset: 0x22B3284 VA: 0x22B3284
	private DynamicMetaObject MakeDeferred(BindingRestrictions rs, DynamicMetaObject[] args) { }

	// RVA: 0x22B39E0 Offset: 0x22B39E0 VA: 0x22B39E0 Slot: 8
	internal virtual bool get_IsStandardBinder() { }
}

// Namespace: System.Dynamic
