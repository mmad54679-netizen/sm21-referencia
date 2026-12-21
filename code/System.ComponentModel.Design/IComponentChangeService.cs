// namespace: System.ComponentModel.Design
// kind: interface
// source: dump.cs lines 216514-216526

public interface IComponentChangeService // TypeDefIndex: 2743
{
	// Methods

	// RVA: -1 Offset: -1 Slot: 0
	public abstract void OnComponentChanged(object component, MemberDescriptor member, object oldValue, object newValue);

	// RVA: -1 Offset: -1 Slot: 1
	public abstract void OnComponentChanging(object component, MemberDescriptor member);
}

// Namespace: System.ComponentModel.Design
[ComVisibleAttribute] // RVA: 0xDA3750 Offset: 0xDA3750 VA: 0xDA3750
