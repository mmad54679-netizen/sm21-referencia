// namespace: System
// kind: class
// source: dump.cs lines 55491-55523

public abstract class MulticastDelegate : Delegate // TypeDefIndex: 377
{
	// Fields
	private Delegate[] delegates; // 0x68

	// Methods

	// RVA: 0x1FDB1E8 Offset: 0x1FDB1E8 VA: 0x1FDB1E8 Slot: 8
	public override void GetObjectData(SerializationInfo info, StreamingContext context) { }

	// RVA: 0x1FDB1F0 Offset: 0x1FDB1F0 VA: 0x1FDB1F0 Slot: 0
	public sealed override bool Equals(object obj) { }

	// RVA: 0x1FDB368 Offset: 0x1FDB368 VA: 0x1FDB368 Slot: 2
	public sealed override int GetHashCode() { }

	// RVA: 0x1FDB370 Offset: 0x1FDB370 VA: 0x1FDB370 Slot: 7
	protected override MethodInfo GetMethodImpl() { }

	// RVA: 0x1FDB3C4 Offset: 0x1FDB3C4 VA: 0x1FDB3C4 Slot: 9
	public sealed override Delegate[] GetInvocationList() { }

	// RVA: 0x1FDB4B0 Offset: 0x1FDB4B0 VA: 0x1FDB4B0 Slot: 10
	protected sealed override Delegate CombineImpl(Delegate follow) { }

	// RVA: 0x1FDB720 Offset: 0x1FDB720 VA: 0x1FDB720
	private int LastIndexOf(Delegate[] haystack, Delegate[] needle) { }

	// RVA: 0x1FDB860 Offset: 0x1FDB860 VA: 0x1FDB860 Slot: 11
	protected sealed override Delegate RemoveImpl(Delegate value) { }
}

// Namespace: System
