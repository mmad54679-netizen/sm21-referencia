// namespace: System.Reflection
// kind: class
// source: dump.cs lines 62629-62773

public abstract class MethodBase : MemberInfo, _MethodBase // TypeDefIndex: 536
{
	// Properties
	public abstract RuntimeMethodHandle MethodHandle { get; }
	public abstract MethodAttributes Attributes { get; }
	public virtual CallingConventions CallingConvention { get; }
	public virtual bool IsGenericMethodDefinition { get; }
	public virtual bool ContainsGenericParameters { get; }
	public virtual bool IsGenericMethod { get; }
	public virtual bool IsSecurityCritical { get; }
	public bool IsPublic { get; }
	public bool IsPrivate { get; }
	public bool IsFamily { get; }
	public bool IsFamilyOrAssembly { get; }
	public bool IsStatic { get; }
	public bool IsVirtual { get; }
	public bool IsHideBySig { get; }
	public bool IsAbstract { get; }
	public bool IsSpecialName { get; }
	[ComVisibleAttribute] // RVA: 0xD9C410 Offset: 0xD9C410 VA: 0xD9C410
	public bool IsConstructor { get; }

	// Methods

	// RVA: 0x23DCF28 Offset: 0x23DCF28 VA: 0x23DCF28
	public static MethodBase GetMethodFromHandle(RuntimeMethodHandle handle) { }

	// RVA: 0x23D5184 Offset: 0x23D5184 VA: 0x23D5184
	protected void .ctor() { }

	// RVA: 0x23DBE2C Offset: 0x23DBE2C VA: 0x23DBE2C
	public static bool op_Equality(MethodBase left, MethodBase right) { }

	// RVA: 0x23DBE10 Offset: 0x23DBE10 VA: 0x23DBE10
	public static bool op_Inequality(MethodBase left, MethodBase right) { }

	// RVA: 0x23DD164 Offset: 0x23DD164 VA: 0x23DD164 Slot: 0
	public override bool Equals(object obj) { }

	// RVA: 0x23D5254 Offset: 0x23D5254 VA: 0x23D5254 Slot: 2
	public override int GetHashCode() { }

	// RVA: 0x23DD16C Offset: 0x23DD16C VA: 0x23DD16C Slot: 17
	internal virtual ParameterInfo[] GetParametersNoCopy() { }

	// RVA: -1 Offset: -1 Slot: 18
	public abstract ParameterInfo[] GetParameters();

	// RVA: -1 Offset: -1 Slot: 19
	public abstract MethodImplAttributes GetMethodImplementationFlags();

	// RVA: -1 Offset: -1 Slot: 20
	public abstract RuntimeMethodHandle get_MethodHandle();

	// RVA: -1 Offset: -1 Slot: 21
	public abstract MethodAttributes get_Attributes();

	// RVA: -1 Offset: -1 Slot: 22
	public abstract object Invoke(object obj, BindingFlags invokeAttr, Binder binder, object[] parameters, CultureInfo culture);

	// RVA: 0x23DD17C Offset: 0x23DD17C VA: 0x23DD17C Slot: 23
	public virtual CallingConventions get_CallingConvention() { }

	[ComVisibleAttribute] // RVA: 0xD99380 Offset: 0xD99380 VA: 0xD99380
	// RVA: 0x23DD184 Offset: 0x23DD184 VA: 0x23DD184 Slot: 24
	public virtual Type[] GetGenericArguments() { }

	// RVA: 0x23DD204 Offset: 0x23DD204 VA: 0x23DD204 Slot: 25
	public virtual bool get_IsGenericMethodDefinition() { }

	// RVA: 0x23DD20C Offset: 0x23DD20C VA: 0x23DD20C Slot: 26
	public virtual bool get_ContainsGenericParameters() { }

	// RVA: 0x23DD214 Offset: 0x23DD214 VA: 0x23DD214 Slot: 27
	public virtual bool get_IsGenericMethod() { }

	// RVA: 0x23DD21C Offset: 0x23DD21C VA: 0x23DD21C Slot: 28
	public virtual bool get_IsSecurityCritical() { }

	[DebuggerHiddenAttribute] // RVA: 0xD99394 Offset: 0xD99394 VA: 0xD99394
	[DebuggerStepThroughAttribute] // RVA: 0xD99394 Offset: 0xD99394 VA: 0xD99394
	// RVA: 0x23DA430 Offset: 0x23DA430 VA: 0x23DA430 Slot: 29
	public object Invoke(object obj, object[] parameters) { }

	// RVA: 0x23DD27C Offset: 0x23DD27C VA: 0x23DD27C Slot: 30
	public bool get_IsPublic() { }

	// RVA: 0x23DD2A8 Offset: 0x23DD2A8 VA: 0x23DD2A8 Slot: 31
	public bool get_IsPrivate() { }

	// RVA: 0x23DD2D4 Offset: 0x23DD2D4 VA: 0x23DD2D4 Slot: 32
	public bool get_IsFamily() { }

	// RVA: 0x23DD300 Offset: 0x23DD300 VA: 0x23DD300 Slot: 33
	public bool get_IsFamilyOrAssembly() { }

	// RVA: 0x23DA3D8 Offset: 0x23DA3D8 VA: 0x23DA3D8 Slot: 34
	public bool get_IsStatic() { }

	// RVA: 0x23DD32C Offset: 0x23DD32C VA: 0x23DD32C Slot: 35
	public bool get_IsVirtual() { }

	// RVA: 0x23DD350 Offset: 0x23DD350 VA: 0x23DD350 Slot: 36
	public bool get_IsHideBySig() { }

	// RVA: 0x23DD374 Offset: 0x23DD374 VA: 0x23DD374 Slot: 37
	public bool get_IsAbstract() { }

	// RVA: 0x23DD398 Offset: 0x23DD398 VA: 0x23DD398 Slot: 38
	public bool get_IsSpecialName() { }

	// RVA: 0x23DD3BC Offset: 0x23DD3BC VA: 0x23DD3BC Slot: 39
	public bool get_IsConstructor() { }

	// RVA: 0x23DD468 Offset: 0x23DD468 VA: 0x23DD468
	internal static string ConstructParameters(Type[] parameterTypes, CallingConventions callingConvention, bool serialization) { }

	// RVA: 0x23DD64C Offset: 0x23DD64C VA: 0x23DD64C Slot: 40
	internal virtual string FormatNameAndSig(bool serialization) { }

	// RVA: 0x23DD760 Offset: 0x23DD760 VA: 0x23DD760 Slot: 41
	internal virtual Type[] GetParameterTypes() { }

	// RVA: 0x23DD878 Offset: 0x23DD878 VA: 0x23DD878 Slot: 42
	internal virtual ParameterInfo[] GetParametersInternal() { }

	// RVA: 0x23DD888 Offset: 0x23DD888 VA: 0x23DD888 Slot: 43
	internal virtual int GetParametersCount() { }

	// RVA: 0x23DD8B4 Offset: 0x23DD8B4 VA: 0x23DD8B4
	internal static MethodBase GetMethodFromHandleNoGenericCheck(RuntimeMethodHandle handle) { }

	// RVA: 0x23DD908 Offset: 0x23DD908 VA: 0x23DD908
	internal static MethodBase GetMethodFromHandleNoGenericCheck(RuntimeMethodHandle handle, RuntimeTypeHandle reflectedType) { }

	// RVA: 0x23DD140 Offset: 0x23DD140 VA: 0x23DD140
	private static MethodBase GetMethodFromHandleInternalType(IntPtr method_handle, IntPtr type_handle) { }

	// RVA: 0x23DD900 Offset: 0x23DD900 VA: 0x23DD900
	internal static MethodBase GetMethodFromHandleInternalType_native(IntPtr method_handle, IntPtr type_handle, bool genericCheck) { }
}

// Namespace: System.Reflection
[FlagsAttribute] // RVA: 0xD8F3B8 Offset: 0xD8F3B8 VA: 0xD8F3B8
[ComVisibleAttribute] // RVA: 0xD8F3B8 Offset: 0xD8F3B8 VA: 0xD8F3B8
