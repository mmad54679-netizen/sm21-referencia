// namespace: System.Runtime.InteropServices
// kind: interface
// source: dump.cs lines 97271-97293

public interface ICustomMarshaler // TypeDefIndex: 1388
{
	// Methods

	// RVA: -1 Offset: -1 Slot: 0
	public abstract object MarshalNativeToManaged(IntPtr pNativeData);

	// RVA: -1 Offset: -1 Slot: 1
	public abstract IntPtr MarshalManagedToNative(object ManagedObj);

	// RVA: -1 Offset: -1 Slot: 2
	public abstract void CleanUpNativeData(IntPtr pNativeData);

	// RVA: -1 Offset: -1 Slot: 3
	public abstract void CleanUpManagedData(object ManagedObj);

	// RVA: -1 Offset: -1 Slot: 4
	public abstract int GetNativeDataSize();
}

// Namespace: System.Runtime.InteropServices
[ComVisibleAttribute] // RVA: 0xD92EA4 Offset: 0xD92EA4 VA: 0xD92EA4
[Serializable]
