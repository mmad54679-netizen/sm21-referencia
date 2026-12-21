// namespace: UnityEngine
// kind: class
// source: dump.cs lines 272724-272750

public abstract class CustomYieldInstruction : IEnumerator // TypeDefIndex: 3982
{
	// Properties
	public abstract bool keepWaiting { get; }
	public object Current { get; }

	// Methods

	// RVA: -1 Offset: -1 Slot: 7
	public abstract bool get_keepWaiting();

	// RVA: 0x230FC94 Offset: 0x230FC94 VA: 0x230FC94 Slot: 5
	public object get_Current() { }

	// RVA: 0x230FC9C Offset: 0x230FC9C VA: 0x230FC9C Slot: 4
	public bool MoveNext() { }

	// RVA: 0x230FCA8 Offset: 0x230FCA8 VA: 0x230FCA8 Slot: 6
	public void Reset() { }

	// RVA: 0x230FCAC Offset: 0x230FCAC VA: 0x230FCAC
	protected void .ctor() { }
}

// Namespace: UnityEngine
[AttributeUsageAttribute] // RVA: 0xDAF62C Offset: 0xDAF62C VA: 0xDAF62C
[UsedByNativeCodeAttribute] // RVA: 0xDAF62C Offset: 0xDAF62C VA: 0xDAF62C
