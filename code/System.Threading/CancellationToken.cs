// namespace: System.Threading
// kind: struct
// source: dump.cs lines 75392-75460

public struct CancellationToken // TypeDefIndex: 770
{
	// Fields
	private CancellationTokenSource m_source; // 0x0
	private static readonly Action<object> s_ActionToActionObjShunt; // 0x0

	// Properties
	public static CancellationToken None { get; }
	public bool IsCancellationRequested { get; }
	public bool CanBeCanceled { get; }

	// Methods

	// RVA: 0x213B208 Offset: 0x213B208 VA: 0x213B208
	public static CancellationToken get_None() { }

	// RVA: 0xF4F328 Offset: 0xF4F328 VA: 0xF4F328
	public bool get_IsCancellationRequested() { }

	// RVA: 0xF4F360 Offset: 0xF4F360 VA: 0xF4F360
	public bool get_CanBeCanceled() { }

	// RVA: 0xF4F398 Offset: 0xF4F398 VA: 0xF4F398
	internal void .ctor(CancellationTokenSource source) { }

	// RVA: 0x213B2D8 Offset: 0x213B2D8 VA: 0x213B2D8
	private static void ActionToActionObjShunt(object obj) { }

	// RVA: 0xF4F3A0 Offset: 0xF4F3A0 VA: 0xF4F3A0
	public CancellationTokenRegistration Register(Action<object> callback, object state) { }

	// RVA: 0xF4F3A8 Offset: 0xF4F3A8 VA: 0xF4F3A8
	internal CancellationTokenRegistration InternalRegisterWithoutEC(Action<object> callback, object state) { }

	// RVA: 0xF4F3B8 Offset: 0xF4F3B8 VA: 0xF4F3B8
	private CancellationTokenRegistration Register(Action<object> callback, object state, bool useSynchronizationContext, bool useExecutionContext) { }

	// RVA: 0xF4F3C8 Offset: 0xF4F3C8 VA: 0xF4F3C8
	public bool Equals(CancellationToken other) { }

	// RVA: 0xF4F3D0 Offset: 0xF4F3D0 VA: 0xF4F3D0 Slot: 0
	public override bool Equals(object other) { }

	// RVA: 0xF4F3D8 Offset: 0xF4F3D8 VA: 0xF4F3D8 Slot: 2
	public override int GetHashCode() { }

	// RVA: 0x213BC20 Offset: 0x213BC20 VA: 0x213BC20
	public static bool op_Equality(CancellationToken left, CancellationToken right) { }

	// RVA: 0x213BC48 Offset: 0x213BC48 VA: 0x213BC48
	public static bool op_Inequality(CancellationToken left, CancellationToken right) { }

	// RVA: 0xF4F3E0 Offset: 0xF4F3E0 VA: 0xF4F3E0
	public void ThrowIfCancellationRequested() { }

	// RVA: 0xF4F3E8 Offset: 0xF4F3E8 VA: 0xF4F3E8
	internal void ThrowIfSourceDisposed() { }

	// RVA: 0xF4F3F0 Offset: 0xF4F3F0 VA: 0xF4F3F0
	private void ThrowOperationCanceledException() { }

	// RVA: 0x213BDB4 Offset: 0x213BDB4 VA: 0x213BDB4
	private static void ThrowObjectDisposedException() { }

	// RVA: 0x213BE38 Offset: 0x213BE38 VA: 0x213BE38
	private static void .cctor() { }
}

// Namespace: System.Threading
