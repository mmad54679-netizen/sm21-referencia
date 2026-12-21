// namespace: System.Dynamic
// kind: class
// source: dump.cs lines 258006-258094

public class DynamicMetaObject // TypeDefIndex: 3700
{
	// Fields
	public static readonly DynamicMetaObject[] EmptyMetaObjects; // 0x0
	[CompilerGeneratedAttribute] // RVA: 0xDA6BBC Offset: 0xDA6BBC VA: 0xDA6BBC
	private readonly Expression <Expression>k__BackingField; // 0x10
	[CompilerGeneratedAttribute] // RVA: 0xDA6BCC Offset: 0xDA6BCC VA: 0xDA6BCC
	private readonly BindingRestrictions <Restrictions>k__BackingField; // 0x18
	[CompilerGeneratedAttribute] // RVA: 0xDA6BDC Offset: 0xDA6BDC VA: 0xDA6BDC
	private readonly object <Value>k__BackingField; // 0x20
	[CompilerGeneratedAttribute] // RVA: 0xDA6BEC Offset: 0xDA6BEC VA: 0xDA6BEC
	private readonly bool <HasValue>k__BackingField; // 0x28

	// Properties
	public Expression Expression { get; }
	public BindingRestrictions Restrictions { get; }
	public object Value { get; }
	public bool HasValue { get; }
	public Type RuntimeType { get; }
	public Type LimitType { get; }

	// Methods

	// RVA: 0x22B1AD0 Offset: 0x22B1AD0 VA: 0x22B1AD0
	public void .ctor(Expression expression, BindingRestrictions restrictions) { }

	// RVA: 0x22B1B58 Offset: 0x22B1B58 VA: 0x22B1B58
	public void .ctor(Expression expression, BindingRestrictions restrictions, object value) { }

	[CompilerGeneratedAttribute] // RVA: 0xDA9DA0 Offset: 0xDA9DA0 VA: 0xDA9DA0
	// RVA: 0x22B1B88 Offset: 0x22B1B88 VA: 0x22B1B88
	public Expression get_Expression() { }

	[CompilerGeneratedAttribute] // RVA: 0xDA9DB0 Offset: 0xDA9DB0 VA: 0xDA9DB0
	// RVA: 0x22B1B90 Offset: 0x22B1B90 VA: 0x22B1B90
	public BindingRestrictions get_Restrictions() { }

	[CompilerGeneratedAttribute] // RVA: 0xDA9DC0 Offset: 0xDA9DC0 VA: 0xDA9DC0
	// RVA: 0x22B1B98 Offset: 0x22B1B98 VA: 0x22B1B98
	public object get_Value() { }

	[CompilerGeneratedAttribute] // RVA: 0xDA9DD0 Offset: 0xDA9DD0 VA: 0xDA9DD0
	// RVA: 0x22B1BA0 Offset: 0x22B1BA0 VA: 0x22B1BA0
	public bool get_HasValue() { }

	// RVA: 0x22B1BA8 Offset: 0x22B1BA8 VA: 0x22B1BA8
	public Type get_RuntimeType() { }

	// RVA: 0x22B055C Offset: 0x22B055C VA: 0x22B055C
	public Type get_LimitType() { }

	// RVA: 0x22B1C18 Offset: 0x22B1C18 VA: 0x22B1C18 Slot: 4
	public virtual DynamicMetaObject BindConvert(ConvertBinder binder) { }

	// RVA: 0x22B1C94 Offset: 0x22B1C94 VA: 0x22B1C94 Slot: 5
	public virtual DynamicMetaObject BindGetMember(GetMemberBinder binder) { }

	// RVA: 0x22B1D20 Offset: 0x22B1D20 VA: 0x22B1D20 Slot: 6
	public virtual DynamicMetaObject BindSetMember(SetMemberBinder binder, DynamicMetaObject value) { }

	// RVA: 0x22B1DB4 Offset: 0x22B1DB4 VA: 0x22B1DB4 Slot: 7
	public virtual DynamicMetaObject BindGetIndex(GetIndexBinder binder, DynamicMetaObject[] indexes) { }

	// RVA: 0x22B1E48 Offset: 0x22B1E48 VA: 0x22B1E48 Slot: 8
	public virtual DynamicMetaObject BindSetIndex(SetIndexBinder binder, DynamicMetaObject[] indexes, DynamicMetaObject value) { }

	// RVA: 0x22B1EEC Offset: 0x22B1EEC VA: 0x22B1EEC Slot: 9
	public virtual DynamicMetaObject BindInvokeMember(InvokeMemberBinder binder, DynamicMetaObject[] args) { }

	// RVA: 0x22B1F80 Offset: 0x22B1F80 VA: 0x22B1F80 Slot: 10
	public virtual DynamicMetaObject BindInvoke(InvokeBinder binder, DynamicMetaObject[] args) { }

	// RVA: 0x22B2014 Offset: 0x22B2014 VA: 0x22B2014 Slot: 11
	public virtual DynamicMetaObject BindUnaryOperation(UnaryOperationBinder binder) { }

	// RVA: 0x22B20A0 Offset: 0x22B20A0 VA: 0x22B20A0 Slot: 12
	public virtual IEnumerable<string> GetDynamicMemberNames() { }

	// RVA: 0x22B2168 Offset: 0x22B2168 VA: 0x22B2168
	internal static Expression[] GetExpressions(DynamicMetaObject[] objects) { }

	// RVA: 0x22B2284 Offset: 0x22B2284 VA: 0x22B2284
	public static DynamicMetaObject Create(object value, Expression expression) { }

	// RVA: 0x22B2488 Offset: 0x22B2488 VA: 0x22B2488
	private static void .cctor() { }
}

// Namespace: System.Dynamic
