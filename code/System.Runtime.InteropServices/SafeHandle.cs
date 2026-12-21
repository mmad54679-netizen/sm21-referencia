// namespace: System.Runtime.InteropServices
// kind: class
// source: dump.cs lines 97309-97388

public abstract class SafeHandle : CriticalFinalizerObject, IDisposable // TypeDefIndex: 1390
{
	// Fields
	protected IntPtr handle; // 0x10
	private int _state; // 0x18
	private bool _ownsHandle; // 0x1C
	private bool _fullyInitialized; // 0x1D
	private const int RefCount_Mask = 2147483644;
	private const int RefCount_One = 4;

	// Properties
	public bool IsClosed { get; }
	public abstract bool IsInvalid { get; }

	// Methods

	[ReliabilityContractAttribute] // RVA: 0xD9ABF0 Offset: 0xD9ABF0 VA: 0xD9ABF0
	// RVA: 0x19F5F34 Offset: 0x19F5F34 VA: 0x19F5F34
	protected void .ctor(IntPtr invalidHandleValue, bool ownsHandle) { }

	// RVA: 0x19F5FDC Offset: 0x19F5FDC VA: 0x19F5FDC Slot: 1
	protected override void Finalize() { }

	[ReliabilityContractAttribute] // RVA: 0xD9AC08 Offset: 0xD9AC08 VA: 0xD9AC08
	// RVA: 0x19F6050 Offset: 0x19F6050 VA: 0x19F6050
	protected void SetHandle(IntPtr handle) { }

	[ReliabilityContractAttribute] // RVA: 0xD9AC20 Offset: 0xD9AC20 VA: 0xD9AC20
	// RVA: 0x19F6058 Offset: 0x19F6058 VA: 0x19F6058
	public IntPtr DangerousGetHandle() { }

	[ReliabilityContractAttribute] // RVA: 0xD9AC38 Offset: 0xD9AC38 VA: 0xD9AC38
	// RVA: 0x19F6060 Offset: 0x19F6060 VA: 0x19F6060
	public bool get_IsClosed() { }

	[ReliabilityContractAttribute] // RVA: 0xD9AC50 Offset: 0xD9AC50 VA: 0xD9AC50
	// RVA: -1 Offset: -1 Slot: 5
	public abstract bool get_IsInvalid();

	[ReliabilityContractAttribute] // RVA: 0xD9AC68 Offset: 0xD9AC68 VA: 0xD9AC68
	// RVA: 0x19F606C Offset: 0x19F606C VA: 0x19F606C
	public void Close() { }

	[ReliabilityContractAttribute] // RVA: 0xD9AC80 Offset: 0xD9AC80 VA: 0xD9AC80
	// RVA: 0x19F607C Offset: 0x19F607C VA: 0x19F607C Slot: 4
	public void Dispose() { }

	[ReliabilityContractAttribute] // RVA: 0xD9AC98 Offset: 0xD9AC98 VA: 0xD9AC98
	// RVA: 0x19F608C Offset: 0x19F608C VA: 0x19F608C Slot: 6
	protected virtual void Dispose(bool disposing) { }

	[ReliabilityContractAttribute] // RVA: 0xD9ACB0 Offset: 0xD9ACB0 VA: 0xD9ACB0
	// RVA: -1 Offset: -1 Slot: 7
	protected abstract bool ReleaseHandle();

	[ReliabilityContractAttribute] // RVA: 0xD9ACC8 Offset: 0xD9ACC8 VA: 0xD9ACC8
	// RVA: 0x19F6168 Offset: 0x19F6168 VA: 0x19F6168
	public void SetHandleAsInvalid() { }

	[ReliabilityContractAttribute] // RVA: 0xD9ACE0 Offset: 0xD9ACE0 VA: 0xD9ACE0
	// RVA: 0x19F5DC8 Offset: 0x19F5DC8 VA: 0x19F5DC8
	public void DangerousAddRef(ref bool success) { }

	[ReliabilityContractAttribute] // RVA: 0xD9ACF8 Offset: 0xD9ACF8 VA: 0xD9ACF8
	// RVA: 0x19F5F2C Offset: 0x19F5F2C VA: 0x19F5F2C
	public void DangerousRelease() { }

	// RVA: 0x19F60A8 Offset: 0x19F60A8 VA: 0x19F60A8
	private void InternalDispose() { }

	// RVA: 0x19F6154 Offset: 0x19F6154 VA: 0x19F6154
	private void InternalFinalize() { }

	// RVA: 0x19F61FC Offset: 0x19F61FC VA: 0x19F61FC
	private void DangerousReleaseInternal(bool dispose) { }
}

// Namespace: System.Runtime.InteropServices
[MonoTODOAttribute] // RVA: 0xD92EB8 Offset: 0xD92EB8 VA: 0xD92EB8
[ComVisibleAttribute] // RVA: 0xD92EB8 Offset: 0xD92EB8 VA: 0xD92EB8
