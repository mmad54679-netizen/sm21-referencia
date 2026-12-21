// namespace: System.Buffers
// kind: class
// source: dump.cs lines 333459-333482

internal sealed class ArrayPoolEventSource : EventSource // TypeDefIndex: 5519
{
	// Fields
	internal static readonly ArrayPoolEventSource Log; // 0x0

	// Methods

	// RVA: 0x2BC3D2C Offset: 0x2BC3D2C VA: 0x2BC3D2C
	internal void BufferRented(int bufferId, int bufferSize, int poolId, int bucketId) { }

	// RVA: 0x2BC3D98 Offset: 0x2BC3D98 VA: 0x2BC3D98
	internal void BufferAllocated(int bufferId, int bufferSize, int poolId, int bucketId, ArrayPoolEventSource.BufferAllocatedReason reason) { }

	// RVA: 0x2BC3E04 Offset: 0x2BC3E04 VA: 0x2BC3E04
	internal void BufferReturned(int bufferId, int bufferSize, int poolId) { }

	// RVA: 0x2BC3E70 Offset: 0x2BC3E70 VA: 0x2BC3E70
	public void .ctor() { }

	// RVA: 0x2BC3ED8 Offset: 0x2BC3ED8 VA: 0x2BC3ED8
	private static void .cctor() { }
}

// Namespace: 
