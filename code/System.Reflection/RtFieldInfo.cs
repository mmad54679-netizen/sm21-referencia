// namespace: System.Reflection
// kind: class
// source: dump.cs lines 64164-64189

internal abstract class RtFieldInfo : RuntimeFieldInfo // TypeDefIndex: 575
{
	// Methods

	// RVA: 0x23E3EC8 Offset: 0x23E3EC8 VA: 0x23E3EC8
	internal object UnsafeGetValue(object obj) { }

	// RVA: 0x23E3ECC Offset: 0x23E3ECC VA: 0x23E3ECC
	internal void CheckConsistency(object target) { }

	[DebuggerHiddenAttribute] // RVA: 0xD9957C Offset: 0xD9957C VA: 0xD9957C
	[DebuggerStepThroughAttribute] // RVA: 0xD9957C Offset: 0xD9957C VA: 0xD9957C
	// RVA: 0x23E4084 Offset: 0x23E4084 VA: 0x23E4084
	internal void UnsafeSetValue(object obj, object value, BindingFlags invokeAttr, Binder binder, CultureInfo culture) { }

	[DebuggerStepThroughAttribute] // RVA: 0xD995B4 Offset: 0xD995B4 VA: 0xD995B4
	[DebuggerHiddenAttribute] // RVA: 0xD995B4 Offset: 0xD995B4 VA: 0xD995B4
	// RVA: 0x23E40EC Offset: 0x23E40EC VA: 0x23E40EC Slot: 33
	public override void SetValueDirect(TypedReference obj, object value) { }

	// RVA: 0x23E0118 Offset: 0x23E0118 VA: 0x23E0118
	protected void .ctor() { }
}

// Namespace: System.Reflection
[Serializable]
