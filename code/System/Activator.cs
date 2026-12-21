// namespace: System
// kind: class
// source: dump.cs lines 43699-43732

public sealed class Activator // TypeDefIndex: 163
{
	// Methods

	// RVA: 0x1FEE840 Offset: 0x1FEE840 VA: 0x1FEE840
	public static object CreateInstance(Type type, BindingFlags bindingAttr, Binder binder, object[] args, CultureInfo culture) { }

	// RVA: 0x1FEE848 Offset: 0x1FEE848 VA: 0x1FEE848
	public static object CreateInstance(Type type, BindingFlags bindingAttr, Binder binder, object[] args, CultureInfo culture, object[] activationAttributes) { }

	// RVA: 0x1FEEAA0 Offset: 0x1FEEAA0 VA: 0x1FEEAA0
	public static object CreateInstance(Type type, object[] args) { }

	// RVA: 0x1FEEAB8 Offset: 0x1FEEAB8 VA: 0x1FEEAB8
	public static object CreateInstance(Type type) { }

	// RVA: 0x1FEEAC0 Offset: 0x1FEEAC0 VA: 0x1FEEAC0
	public static object CreateInstance(Type type, bool nonPublic) { }

	// RVA: -1 Offset: -1
	public static T CreateInstance<T>() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x175C6B0 Offset: 0x175C6B0 VA: 0x175C6B0
	|-Activator.CreateInstance<object>
	|
	|-RVA: 0x175C818 Offset: 0x175C818 VA: 0x175C818
	|-Activator.CreateInstance<CoreUnsafeUtils.DefaultKeyGetter<Hash128>>
	*/
}

// Namespace: System
[ComVisibleAttribute] // RVA: 0xD8D7B4 Offset: 0xD8D7B4 VA: 0xD8D7B4
[Serializable]
