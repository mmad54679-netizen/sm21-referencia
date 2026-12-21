// namespace: System.Reflection
// kind: class
// source: dump.cs lines 63422-63468

public abstract class ConstructorInfo : MethodBase, _ConstructorInfo // TypeDefIndex: 556
{
	// Fields
	[ComVisibleAttribute] // RVA: 0xD960CC Offset: 0xD960CC VA: 0xD960CC
	public static readonly string ConstructorName; // 0x0
	[ComVisibleAttribute] // RVA: 0xD960E0 Offset: 0xD960E0 VA: 0xD960E0
	public static readonly string TypeConstructorName; // 0x8

	// Properties
	[ComVisibleAttribute] // RVA: 0xD9C434 Offset: 0xD9C434 VA: 0xD9C434
	public override MemberTypes MemberType { get; }

	// Methods

	// RVA: 0x23D517C Offset: 0x23D517C VA: 0x23D517C
	protected void .ctor() { }

	// RVA: 0x23D518C Offset: 0x23D518C VA: 0x23D518C Slot: 7
	public override MemberTypes get_MemberType() { }

	[DebuggerStepThroughAttribute] // RVA: 0xD99474 Offset: 0xD99474 VA: 0xD99474
	[DebuggerHiddenAttribute] // RVA: 0xD99474 Offset: 0xD99474 VA: 0xD99474
	// RVA: 0x23D5194 Offset: 0x23D5194 VA: 0x23D5194
	public object Invoke(object[] parameters) { }

	// RVA: -1 Offset: -1 Slot: 44
	public abstract object Invoke(BindingFlags invokeAttr, Binder binder, object[] parameters, CultureInfo culture);

	// RVA: 0x23D5240 Offset: 0x23D5240 VA: 0x23D5240 Slot: 0
	public override bool Equals(object obj) { }

	// RVA: 0x23D524C Offset: 0x23D524C VA: 0x23D524C Slot: 2
	public override int GetHashCode() { }

	// RVA: 0x23D525C Offset: 0x23D525C VA: 0x23D525C
	public static bool op_Equality(ConstructorInfo left, ConstructorInfo right) { }

	// RVA: 0x23D52A8 Offset: 0x23D52A8 VA: 0x23D52A8
	public static bool op_Inequality(ConstructorInfo left, ConstructorInfo right) { }

	// RVA: 0x23D5304 Offset: 0x23D5304 VA: 0x23D5304
	private static void .cctor() { }
}

// Namespace: System.Reflection
[ComVisibleAttribute] // RVA: 0xD8F808 Offset: 0xD8F808 VA: 0xD8F808
[Serializable]
