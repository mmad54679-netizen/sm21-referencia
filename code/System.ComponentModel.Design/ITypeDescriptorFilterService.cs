// namespace: System.ComponentModel.Design
// kind: interface
// source: dump.cs lines 216567-216582

public interface ITypeDescriptorFilterService // TypeDefIndex: 2749
{
	// Methods

	// RVA: -1 Offset: -1 Slot: 0
	public abstract bool FilterAttributes(IComponent component, IDictionary attributes);

	// RVA: -1 Offset: -1 Slot: 1
	public abstract bool FilterEvents(IComponent component, IDictionary events);

	// RVA: -1 Offset: -1 Slot: 2
	public abstract bool FilterProperties(IComponent component, IDictionary properties);
}

// Namespace: System.ComponentModel.Design.Serialization
[AttributeUsageAttribute] // RVA: 0xDA378C Offset: 0xDA378C VA: 0xDA378C
