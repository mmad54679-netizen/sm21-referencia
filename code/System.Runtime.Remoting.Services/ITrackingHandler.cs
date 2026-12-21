// namespace: System.Runtime.Remoting.Services
// kind: interface
// source: dump.cs lines 91588-91603

public interface ITrackingHandler // TypeDefIndex: 1198
{
	// Methods

	// RVA: -1 Offset: -1 Slot: 0
	public abstract void DisconnectedObject(object obj);

	// RVA: -1 Offset: -1 Slot: 1
	public abstract void MarshaledObject(object obj, ObjRef or);

	// RVA: -1 Offset: -1 Slot: 2
	public abstract void UnmarshaledObject(object obj, ObjRef or);
}

// Namespace: System.Runtime.Remoting.Services
[ComVisibleAttribute] // RVA: 0xD91D30 Offset: 0xD91D30 VA: 0xD91D30
