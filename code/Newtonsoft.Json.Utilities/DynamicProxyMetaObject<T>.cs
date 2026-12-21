// namespace: Newtonsoft.Json.Utilities
// kind: class
// source: dump.cs lines 379655-379830

internal sealed class DynamicProxyMetaObject<T> : DynamicMetaObject // TypeDefIndex: 6802
{
	// Fields
	private readonly DynamicProxy<T> _proxy; // 0x0

	// Properties
	private static Expression[] NoArgs { get; }

	// Methods

	// RVA: -1 Offset: -1
	internal void .ctor(Expression expression, T value, DynamicProxy<T> proxy) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x2054B50 Offset: 0x2054B50 VA: 0x2054B50
	|-DynamicProxyMetaObject<JObject>..ctor
	|-DynamicProxyMetaObject<JToken>..ctor
	|-DynamicProxyMetaObject<JValue>..ctor
	|-DynamicProxyMetaObject<object>..ctor
	*/

	// RVA: -1 Offset: -1
	private bool IsOverridden(string method) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x2054C20 Offset: 0x2054C20 VA: 0x2054C20
	|-DynamicProxyMetaObject<object>.IsOverridden
	*/

	// RVA: -1 Offset: -1 Slot: 5
	public override DynamicMetaObject BindGetMember(GetMemberBinder binder) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x2054CFC Offset: 0x2054CFC VA: 0x2054CFC
	|-DynamicProxyMetaObject<object>.BindGetMember
	*/

	// RVA: -1 Offset: -1 Slot: 6
	public override DynamicMetaObject BindSetMember(SetMemberBinder binder, DynamicMetaObject value) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x2054E7C Offset: 0x2054E7C VA: 0x2054E7C
	|-DynamicProxyMetaObject<object>.BindSetMember
	*/

	// RVA: -1 Offset: -1 Slot: 4
	public override DynamicMetaObject BindConvert(ConvertBinder binder) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x2055064 Offset: 0x2055064 VA: 0x2055064
	|-DynamicProxyMetaObject<object>.BindConvert
	*/

	// RVA: -1 Offset: -1 Slot: 9
	public override DynamicMetaObject BindInvokeMember(InvokeMemberBinder binder, DynamicMetaObject[] args) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x20551E4 Offset: 0x20551E4 VA: 0x20551E4
	|-DynamicProxyMetaObject<object>.BindInvokeMember
	*/

	// RVA: -1 Offset: -1 Slot: 10
	public override DynamicMetaObject BindInvoke(InvokeBinder binder, DynamicMetaObject[] args) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x2055478 Offset: 0x2055478 VA: 0x2055478
	|-DynamicProxyMetaObject<object>.BindInvoke
	*/

	// RVA: -1 Offset: -1 Slot: 11
	public override DynamicMetaObject BindUnaryOperation(UnaryOperationBinder binder) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x2055608 Offset: 0x2055608 VA: 0x2055608
	|-DynamicProxyMetaObject<object>.BindUnaryOperation
	*/

	// RVA: -1 Offset: -1 Slot: 7
	public override DynamicMetaObject BindGetIndex(GetIndexBinder binder, DynamicMetaObject[] indexes) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x2055788 Offset: 0x2055788 VA: 0x2055788
	|-DynamicProxyMetaObject<object>.BindGetIndex
	*/

	// RVA: -1 Offset: -1 Slot: 8
	public override DynamicMetaObject BindSetIndex(SetIndexBinder binder, DynamicMetaObject[] indexes, DynamicMetaObject value) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x2055918 Offset: 0x2055918 VA: 0x2055918
	|-DynamicProxyMetaObject<object>.BindSetIndex
	*/

	// RVA: -1 Offset: -1
	private static Expression[] get_NoArgs() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x2055AB0 Offset: 0x2055AB0 VA: 0x2055AB0
	|-DynamicProxyMetaObject<object>.get_NoArgs
	*/

	// RVA: -1 Offset: -1
	private static IEnumerable<Expression> GetArgs(DynamicMetaObject[] args) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x2055B78 Offset: 0x2055B78 VA: 0x2055B78
	|-DynamicProxyMetaObject<object>.GetArgs
	*/

	// RVA: -1 Offset: -1
	private static Expression[] GetArgArray(DynamicMetaObject[] args) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x2055E00 Offset: 0x2055E00 VA: 0x2055E00
	|-DynamicProxyMetaObject<object>.GetArgArray
	*/

	// RVA: -1 Offset: -1
	private static Expression[] GetArgArray(DynamicMetaObject[] args, DynamicMetaObject value) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x2055F78 Offset: 0x2055F78 VA: 0x2055F78
	|-DynamicProxyMetaObject<object>.GetArgArray
	*/

	// RVA: -1 Offset: -1
	private static ConstantExpression Constant(DynamicMetaObjectBinder binder) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x20561B0 Offset: 0x20561B0 VA: 0x20561B0
	|-DynamicProxyMetaObject<object>.Constant
	*/

	// RVA: -1 Offset: -1
	private DynamicMetaObject CallMethodWithResult(string methodName, DynamicMetaObjectBinder binder, IEnumerable<Expression> args, DynamicProxyMetaObject.Fallback<T> fallback, DynamicProxyMetaObject.Fallback<T> fallbackInvoke) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x2056250 Offset: 0x2056250 VA: 0x2056250
	|-DynamicProxyMetaObject<object>.CallMethodWithResult
	*/

	// RVA: -1 Offset: -1
	private DynamicMetaObject BuildCallMethodWithResult(string methodName, DynamicMetaObjectBinder binder, IEnumerable<Expression> args, DynamicMetaObject fallbackResult, DynamicProxyMetaObject.Fallback<T> fallbackInvoke) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x20562E0 Offset: 0x20562E0 VA: 0x20562E0
	|-DynamicProxyMetaObject<object>.BuildCallMethodWithResult
	*/

	// RVA: -1 Offset: -1
	private DynamicMetaObject CallMethodReturnLast(string methodName, DynamicMetaObjectBinder binder, IEnumerable<Expression> args, DynamicProxyMetaObject.Fallback<T> fallback) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x20568CC Offset: 0x20568CC VA: 0x20568CC
	|-DynamicProxyMetaObject<object>.CallMethodReturnLast
	*/

	// RVA: -1 Offset: -1
	private BindingRestrictions GetRestrictions() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x2056E90 Offset: 0x2056E90 VA: 0x2056E90
	|-DynamicProxyMetaObject<object>.GetRestrictions
	*/

	// RVA: -1 Offset: -1 Slot: 12
	public override IEnumerable<string> GetDynamicMemberNames() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x2056F68 Offset: 0x2056F68 VA: 0x2056F68
	|-DynamicProxyMetaObject<object>.GetDynamicMemberNames
	*/
}

// Namespace: 
[NullableContextAttribute] // RVA: 0xE13570 Offset: 0xE13570 VA: 0xE13570
