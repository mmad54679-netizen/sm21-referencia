// namespace: Microsoft.CSharp.RuntimeBinder.Semantics
// kind: class
// source: dump.cs lines 371409-371436

internal class FieldSymbol : VariableSymbol // TypeDefIndex: 6596
{
	// Fields
	public bool isStatic; // 0x40
	public bool isReadOnly; // 0x41
	public bool isEvent; // 0x42
	public bool isAssigned; // 0x43
	public FieldInfo AssociatedFieldInfo; // 0x48

	// Methods

	// RVA: 0x20C1698 Offset: 0x20C1698 VA: 0x20C1698
	public void SetType(CType pType) { }

	// RVA: 0x20C16A0 Offset: 0x20C16A0 VA: 0x20C16A0
	public CType GetType() { }

	// RVA: 0x20C16A8 Offset: 0x20C16A8 VA: 0x20C16A8
	public AggregateSymbol getClass() { }

	// RVA: 0x20C172C Offset: 0x20C172C VA: 0x20C172C
	public EventSymbol getEvent(SymbolLoader symbolLoader) { }

	// RVA: 0x20C17C0 Offset: 0x20C17C0 VA: 0x20C17C0
	public void .ctor() { }
}

// Namespace: Microsoft.CSharp.RuntimeBinder.Semantics
