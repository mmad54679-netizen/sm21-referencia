// namespace: System
// kind: class
// source: dump.cs lines 54944-55064

public abstract class Delegate : ICloneable, ISerializable // TypeDefIndex: 356
{
	// Fields
	private IntPtr method_ptr; // 0x10
	private IntPtr invoke_impl; // 0x18
	private object m_target; // 0x20
	private IntPtr method; // 0x28
	private IntPtr delegate_trampoline; // 0x30
	private IntPtr extra_arg; // 0x38
	private IntPtr method_code; // 0x40
	private MethodInfo method_info; // 0x48
	private MethodInfo original_method_info; // 0x50
	private DelegateData data; // 0x58
	private bool method_is_virtual; // 0x60

	// Properties
	public MethodInfo Method { get; }
	public object Target { get; }

	// Methods

	// RVA: 0x211B5DC Offset: 0x211B5DC VA: 0x211B5DC
	public MethodInfo get_Method() { }

	// RVA: 0x211B5E8 Offset: 0x211B5E8 VA: 0x211B5E8
	private MethodInfo GetVirtualMethod_internal() { }

	// RVA: 0x211B5EC Offset: 0x211B5EC VA: 0x211B5EC
	public object get_Target() { }

	// RVA: 0x211B5F4 Offset: 0x211B5F4 VA: 0x211B5F4
	internal static Delegate CreateDelegate_internal(Type type, object target, MethodInfo info, bool throwOnBindFailure) { }

	// RVA: 0x211B5FC Offset: 0x211B5FC VA: 0x211B5FC
	private static bool arg_type_match(Type delArgType, Type argType) { }

	// RVA: 0x211B878 Offset: 0x211B878 VA: 0x211B878
	private static bool arg_type_match_this(Type delArgType, Type argType, bool boxedThis) { }

	// RVA: 0x211B9F4 Offset: 0x211B9F4 VA: 0x211B9F4
	private static bool return_type_match(Type delReturnType, Type returnType) { }

	// RVA: 0x211BABC Offset: 0x211BABC VA: 0x211BABC
	public static Delegate CreateDelegate(Type type, object firstArgument, MethodInfo method, bool throwOnBindFailure) { }

	// RVA: 0x211BAC8 Offset: 0x211BAC8 VA: 0x211BAC8
	private static Delegate CreateDelegate(Type type, object firstArgument, MethodInfo method, bool throwOnBindFailure, bool allowClosed) { }

	// RVA: 0x211C2B4 Offset: 0x211C2B4 VA: 0x211C2B4
	public static Delegate CreateDelegate(Type type, object firstArgument, MethodInfo method) { }

	// RVA: 0x211C2C0 Offset: 0x211C2C0 VA: 0x211C2C0
	public static Delegate CreateDelegate(Type type, MethodInfo method, bool throwOnBindFailure) { }

	// RVA: 0x211C2D8 Offset: 0x211C2D8 VA: 0x211C2D8
	public static Delegate CreateDelegate(Type type, MethodInfo method) { }

	// RVA: 0x211C2EC Offset: 0x211C2EC VA: 0x211C2EC
	public static Delegate CreateDelegate(Type type, object target, string method) { }

	// RVA: 0x211C304 Offset: 0x211C304 VA: 0x211C304
	private static MethodInfo GetCandidateMethod(Type type, Type target, string method, BindingFlags bflags, bool ignoreCase, bool throwOnBindFailure) { }

	// RVA: 0x211C6FC Offset: 0x211C6FC VA: 0x211C6FC
	public static Delegate CreateDelegate(Type type, Type target, string method, bool ignoreCase, bool throwOnBindFailure) { }

	// RVA: 0x211C81C Offset: 0x211C81C VA: 0x211C81C
	public static Delegate CreateDelegate(Type type, Type target, string method) { }

	// RVA: 0x211C828 Offset: 0x211C828 VA: 0x211C828
	public static Delegate CreateDelegate(Type type, object target, string method, bool ignoreCase, bool throwOnBindFailure) { }

	// RVA: 0x211C2F8 Offset: 0x211C2F8 VA: 0x211C2F8
	public static Delegate CreateDelegate(Type type, object target, string method, bool ignoreCase) { }

	// RVA: 0x211C924 Offset: 0x211C924 VA: 0x211C924 Slot: 6
	public virtual object Clone() { }

	// RVA: 0x211C92C Offset: 0x211C92C VA: 0x211C92C Slot: 0
	public override bool Equals(object obj) { }

	// RVA: 0x211CAF4 Offset: 0x211CAF4 VA: 0x211CAF4 Slot: 2
	public override int GetHashCode() { }

	// RVA: 0x211CB74 Offset: 0x211CB74 VA: 0x211CB74 Slot: 7
	protected virtual MethodInfo GetMethodImpl() { }

	// RVA: 0x211CC40 Offset: 0x211CC40 VA: 0x211CC40 Slot: 8
	public virtual void GetObjectData(SerializationInfo info, StreamingContext context) { }

	// RVA: 0x211CE6C Offset: 0x211CE6C VA: 0x211CE6C Slot: 9
	public virtual Delegate[] GetInvocationList() { }

	// RVA: 0x211CF0C Offset: 0x211CF0C VA: 0x211CF0C
	public static Delegate Combine(Delegate a, Delegate b) { }

	[ComVisibleAttribute] // RVA: 0xD9877C Offset: 0xD9877C VA: 0xD9877C
	// RVA: 0x211D100 Offset: 0x211D100 VA: 0x211D100
	public static Delegate Combine(Delegate[] delegates) { }

	// RVA: 0x211D178 Offset: 0x211D178 VA: 0x211D178 Slot: 10
	protected virtual Delegate CombineImpl(Delegate d) { }

	// RVA: 0x211D1F0 Offset: 0x211D1F0 VA: 0x211D1F0
	public static Delegate Remove(Delegate source, Delegate value) { }

	// RVA: 0x211D3DC Offset: 0x211D3DC VA: 0x211D3DC Slot: 11
	protected virtual Delegate RemoveImpl(Delegate d) { }

	// RVA: 0x211D40C Offset: 0x211D40C VA: 0x211D40C
	public static bool op_Equality(Delegate d1, Delegate d2) { }

	// RVA: 0x211D434 Offset: 0x211D434 VA: 0x211D434
	internal static Delegate CreateDelegateNoSecurityCheck(RuntimeType type, object firstArgument, MethodInfo method) { }

	// RVA: 0x211D43C Offset: 0x211D43C VA: 0x211D43C
	internal static MulticastDelegate AllocDelegateLike_internal(Delegate d) { }
}

// Namespace: System
[Serializable]
