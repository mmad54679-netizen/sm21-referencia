// namespace: Newtonsoft.Json.Utilities
// kind: class
// source: dump.cs lines 380846-380918

internal class LateBoundReflectionDelegateFactory : ReflectionDelegateFactory // TypeDefIndex: 6835
{
	// Fields
	private static readonly LateBoundReflectionDelegateFactory _instance; // 0x0

	// Properties
	internal static ReflectionDelegateFactory Instance { get; }

	// Methods

	// RVA: 0x20188C4 Offset: 0x20188C4 VA: 0x20188C4
	internal static ReflectionDelegateFactory get_Instance() { }

	// RVA: 0x201892C Offset: 0x201892C VA: 0x201892C Slot: 5
	public override ObjectConstructor<object> CreateParameterizedConstructor(MethodBase method) { }

	// RVA: -1 Offset: -1 Slot: 4
	public override MethodCall<T, object> CreateMethodCall<T>(MethodBase method) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x253643C Offset: 0x253643C VA: 0x253643C
	|-LateBoundReflectionDelegateFactory.CreateMethodCall<object>
	*/

	// RVA: -1 Offset: -1 Slot: 6
	public override Func<T> CreateDefaultConstructor<T>(Type type) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x1C94A3C Offset: 0x1C94A3C VA: 0x1C94A3C
	|-LateBoundReflectionDelegateFactory.CreateDefaultConstructor<object>
	*/

	// RVA: -1 Offset: -1 Slot: 7
	public override Func<T, object> CreateGet<T>(PropertyInfo propertyInfo) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x1C94C88 Offset: 0x1C94C88 VA: 0x1C94C88
	|-LateBoundReflectionDelegateFactory.CreateGet<object>
	*/

	// RVA: -1 Offset: -1 Slot: 8
	public override Func<T, object> CreateGet<T>(FieldInfo fieldInfo) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x1C94BA4 Offset: 0x1C94BA4 VA: 0x1C94BA4
	|-LateBoundReflectionDelegateFactory.CreateGet<object>
	*/

	// RVA: -1 Offset: -1 Slot: 9
	public override Action<T, object> CreateSet<T>(FieldInfo fieldInfo) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x2544490 Offset: 0x2544490 VA: 0x2544490
	|-LateBoundReflectionDelegateFactory.CreateSet<object>
	*/

	// RVA: -1 Offset: -1 Slot: 10
	public override Action<T, object> CreateSet<T>(PropertyInfo propertyInfo) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x2544574 Offset: 0x2544574 VA: 0x2544574
	|-LateBoundReflectionDelegateFactory.CreateSet<object>
	*/

	// RVA: 0x2018A50 Offset: 0x2018A50 VA: 0x2018A50
	public void .ctor() { }

	// RVA: 0x2018A60 Offset: 0x2018A60 VA: 0x2018A60
	private static void .cctor() { }
}

// Namespace: 
[CompilerGeneratedAttribute] // RVA: 0xE139D0 Offset: 0xE139D0 VA: 0xE139D0
