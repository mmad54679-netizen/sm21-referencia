// namespace: System.Threading
// kind: struct
// source: dump.cs lines 75461-75490

public struct CancellationTokenRegistration : IEquatable<CancellationTokenRegistration>, IDisposable // TypeDefIndex: 771
{
	// Fields
	private readonly CancellationCallbackInfo m_callbackInfo; // 0x0
	private readonly SparselyPopulatedArrayAddInfo<CancellationCallbackInfo> m_registrationInfo; // 0x8

	// Methods

	// RVA: 0xF4F43C Offset: 0xF4F43C VA: 0xF4F43C
	internal void .ctor(CancellationCallbackInfo callbackInfo, SparselyPopulatedArrayAddInfo<CancellationCallbackInfo> registrationInfo) { }

	[FriendAccessAllowedAttribute] // RVA: 0xD99E60 Offset: 0xD99E60 VA: 0xD99E60
	// RVA: 0xF4F448 Offset: 0xF4F448 VA: 0xF4F448
	internal bool TryDeregister() { }

	// RVA: 0xF4F450 Offset: 0xF4F450 VA: 0xF4F450 Slot: 5
	public void Dispose() { }

	// RVA: 0xF4F458 Offset: 0xF4F458 VA: 0xF4F458 Slot: 0
	public override bool Equals(object obj) { }

	// RVA: 0xF4F460 Offset: 0xF4F460 VA: 0xF4F460 Slot: 4
	public bool Equals(CancellationTokenRegistration other) { }

	// RVA: 0xF4F498 Offset: 0xF4F498 VA: 0xF4F498 Slot: 2
	public override int GetHashCode() { }
}

// Namespace: System.Threading
[ComVisibleAttribute] // RVA: 0xD9044C Offset: 0xD9044C VA: 0xD9044C
