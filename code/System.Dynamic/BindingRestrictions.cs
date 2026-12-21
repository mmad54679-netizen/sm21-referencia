// namespace: System.Dynamic
// kind: class
// source: dump.cs lines 257775-257813

public abstract class BindingRestrictions // TypeDefIndex: 3690
{
	// Fields
	public static readonly BindingRestrictions Empty; // 0x0

	// Methods

	// RVA: 0x22B00FC Offset: 0x22B00FC VA: 0x22B00FC
	private void .ctor() { }

	// RVA: -1 Offset: -1 Slot: 4
	internal abstract Expression GetExpression();

	// RVA: 0x22B0104 Offset: 0x22B0104 VA: 0x22B0104
	public BindingRestrictions Merge(BindingRestrictions restrictions) { }

	// RVA: 0x22B02F4 Offset: 0x22B02F4 VA: 0x22B02F4
	public static BindingRestrictions GetTypeRestriction(Expression expression, Type type) { }

	// RVA: 0x22B040C Offset: 0x22B040C VA: 0x22B040C
	internal static BindingRestrictions GetTypeRestriction(DynamicMetaObject obj) { }

	// RVA: 0x22B04D8 Offset: 0x22B04D8 VA: 0x22B04D8
	public static BindingRestrictions GetInstanceRestriction(Expression expression, object instance) { }

	// RVA: 0x22B0620 Offset: 0x22B0620 VA: 0x22B0620
	public static BindingRestrictions GetExpressionRestriction(Expression expression) { }

	// RVA: 0x22B07F4 Offset: 0x22B07F4 VA: 0x22B07F4
	public static BindingRestrictions Combine(IList<DynamicMetaObject> contributingObjects) { }

	// RVA: 0x22B0A9C Offset: 0x22B0A9C VA: 0x22B0A9C
	public Expression ToExpression() { }

	// RVA: 0x22B0AA8 Offset: 0x22B0AA8 VA: 0x22B0AA8
	private static void .cctor() { }
}

// Namespace: 
