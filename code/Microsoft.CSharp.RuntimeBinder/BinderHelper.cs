// namespace: Microsoft.CSharp.RuntimeBinder
// kind: class
// source: dump.cs lines 366654-366728

internal static class BinderHelper // TypeDefIndex: 6483
{
	// Fields
	private static MethodInfo s_DoubleIsNaN; // 0x0
	private static MethodInfo s_SingleIsNaN; // 0x8

	// Methods

	// RVA: 0x1B81DCC Offset: 0x1B81DCC VA: 0x1B81DCC
	internal static DynamicMetaObject Bind(DynamicMetaObjectBinder action, RuntimeBinder binder, DynamicMetaObject[] args, IEnumerable<CSharpArgumentInfo> arginfos, DynamicMetaObject onBindingError) { }

	// RVA: 0x1B831C0 Offset: 0x1B831C0 VA: 0x1B831C0
	public static void ValidateBindArgument(DynamicMetaObject argument, string paramName) { }

	// RVA: 0x1B83310 Offset: 0x1B83310 VA: 0x1B83310
	public static void ValidateBindArgument(DynamicMetaObject[] arguments, string paramName) { }

	// RVA: 0x1B833EC Offset: 0x1B833EC VA: 0x1B833EC
	private static bool IsTypeOfStaticCall(int parameterIndex, ICSharpInvokeOrInvokeMemberBinder callPayload) { }

	// RVA: 0x1B834B8 Offset: 0x1B834B8 VA: 0x1B834B8
	private static bool IsComObject(object obj) { }

	// RVA: 0x1B83534 Offset: 0x1B83534 VA: 0x1B83534
	private static bool IsTransparentProxy(object obj) { }

	// RVA: 0x1B8353C Offset: 0x1B8353C VA: 0x1B8353C
	private static bool IsDynamicallyTypedRuntimeProxy(DynamicMetaObject argument, CSharpArgumentInfo info) { }

	// RVA: 0x1B82AE8 Offset: 0x1B82AE8 VA: 0x1B82AE8
	private static BindingRestrictions DeduceArgumentRestriction(int parameterIndex, ICSharpInvokeOrInvokeMemberBinder callPayload, DynamicMetaObject argument, CSharpArgumentInfo info) { }

	// RVA: 0x1B82E7C Offset: 0x1B82E7C VA: 0x1B82E7C
	private static Expression ConvertResult(Expression binding, DynamicMetaObjectBinder action) { }

	// RVA: 0x1B830D8 Offset: 0x1B830D8 VA: 0x1B830D8
	private static Type GetTypeForErrorMetaObject(DynamicMetaObjectBinder action, DynamicMetaObject[] args) { }

	// RVA: 0x1B82A60 Offset: 0x1B82A60 VA: 0x1B82A60
	private static bool IsIncrementOrDecrementActionOnLocal(DynamicMetaObjectBinder action) { }

	// RVA: -1 Offset: -1
	internal static T[] Cons<T>(T sourceHead, T[] sourceTail) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x1F539D8 Offset: 0x1F539D8 VA: 0x1F539D8
	|-BinderHelper.Cons<DynamicMetaObject>
	|-BinderHelper.Cons<object>
	*/

	// RVA: -1 Offset: -1
	internal static T[] Cons<T>(T sourceHead, T[] sourceMiddle, T sourceLast) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x1F53AA0 Offset: 0x1F53AA0 VA: 0x1F53AA0
	|-BinderHelper.Cons<DynamicMetaObject>
	|-BinderHelper.Cons<object>
	*/

	// RVA: -1 Offset: -1
	internal static T[] ToArray<T>(IEnumerable<T> source) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x1F53B8C Offset: 0x1F53B8C VA: 0x1F53B8C
	|-BinderHelper.ToArray<CSharpArgumentInfo>
	|-BinderHelper.ToArray<object>
	|-BinderHelper.ToArray<Type>
	*/

	// RVA: 0x1B835D8 Offset: 0x1B835D8 VA: 0x1B835D8
	internal static CallInfo CreateCallInfo(IEnumerable<CSharpArgumentInfo> argInfos, int discard) { }
}

// Namespace: Microsoft.CSharp.RuntimeBinder
[EditorBrowsableAttribute] // RVA: 0xE10D20 Offset: 0xE10D20 VA: 0xE10D20
