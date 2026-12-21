// namespace: System.Reflection
// kind: interface
// source: dump.cs lines 62334-62349

public interface ICustomAttributeProvider // TypeDefIndex: 524
{
	// Methods

	// RVA: -1 Offset: -1 Slot: 0
	public abstract object[] GetCustomAttributes(Type attributeType, bool inherit);

	// RVA: -1 Offset: -1 Slot: 1
	public abstract object[] GetCustomAttributes(bool inherit);

	// RVA: -1 Offset: -1 Slot: 2
	public abstract bool IsDefined(Type attributeType, bool inherit);
}

// Namespace: System.Reflection
[ExtensionAttribute] // RVA: 0xD8F190 Offset: 0xD8F190 VA: 0xD8F190
