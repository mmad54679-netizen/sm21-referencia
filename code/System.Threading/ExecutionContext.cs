// namespace: System.Threading
// kind: class
// source: dump.cs lines 76374-76515

public sealed class ExecutionContext : IDisposable, ISerializable // TypeDefIndex: 798
{
	// Fields
	private SynchronizationContext _syncContext; // 0x10
	private SynchronizationContext _syncContextNoFlow; // 0x18
	private LogicalCallContext _logicalCallContext; // 0x20
	private IllogicalCallContext _illogicalCallContext; // 0x28
	private ExecutionContext.Flags _flags; // 0x30
	private Dictionary<IAsyncLocal, object> _localValues; // 0x38
	private List<IAsyncLocal> _localChangeNotifications; // 0x40
	private static readonly ExecutionContext s_dummyDefaultEC; // 0x0

	// Properties
	internal bool isNewCapture { get; set; }
	internal bool isFlowSuppressed { get; set; }
	internal static ExecutionContext PreAllocatedDefault { get; }
	internal bool IsPreAllocatedDefault { get; }
	internal LogicalCallContext LogicalCallContext { get; set; }
	internal IllogicalCallContext IllogicalCallContext { get; set; }
	internal SynchronizationContext SynchronizationContext { get; set; }
	internal SynchronizationContext SynchronizationContextNoFlow { get; set; }

	// Methods

	// RVA: 0x213DE0C Offset: 0x213DE0C VA: 0x213DE0C
	internal bool get_isNewCapture() { }

	// RVA: 0x213DE20 Offset: 0x213DE20 VA: 0x213DE20
	internal void set_isNewCapture(bool value) { }

	// RVA: 0x213DE3C Offset: 0x213DE3C VA: 0x213DE3C
	internal bool get_isFlowSuppressed() { }

	// RVA: 0x213DE48 Offset: 0x213DE48 VA: 0x213DE48
	internal void set_isFlowSuppressed(bool value) { }

	// RVA: 0x213DE64 Offset: 0x213DE64 VA: 0x213DE64
	internal static ExecutionContext get_PreAllocatedDefault() { }

	// RVA: 0x213DECC Offset: 0x213DECC VA: 0x213DECC
	internal bool get_IsPreAllocatedDefault() { }

	[ReliabilityContractAttribute] // RVA: 0xD99FC4 Offset: 0xD99FC4 VA: 0xD99FC4
	// RVA: 0x213DED8 Offset: 0x213DED8 VA: 0x213DED8
	internal void .ctor() { }

	[ReliabilityContractAttribute] // RVA: 0xD99FDC Offset: 0xD99FDC VA: 0xD99FDC
	// RVA: 0x213DEE0 Offset: 0x213DEE0 VA: 0x213DEE0
	internal void .ctor(bool isPreAllocatedDefault) { }

	// RVA: 0x213DF14 Offset: 0x213DF14 VA: 0x213DF14
	internal static void SetLocalValue(IAsyncLocal local, object newValue, bool needChangeNotifications) { }

	[HandleProcessCorruptedStateExceptionsAttribute] // RVA: 0xD99FF4 Offset: 0xD99FF4 VA: 0xD99FF4
	// RVA: 0x213E138 Offset: 0x213E138 VA: 0x213E138
	internal static void OnAsyncLocalContextChanged(ExecutionContext previous, ExecutionContext current) { }

	// RVA: 0x213E580 Offset: 0x213E580 VA: 0x213E580
	internal LogicalCallContext get_LogicalCallContext() { }

	// RVA: 0x213E5EC Offset: 0x213E5EC VA: 0x213E5EC
	internal void set_LogicalCallContext(LogicalCallContext value) { }

	// RVA: 0x213E5F4 Offset: 0x213E5F4 VA: 0x213E5F4
	internal IllogicalCallContext get_IllogicalCallContext() { }

	// RVA: 0x213E660 Offset: 0x213E660 VA: 0x213E660
	internal void set_IllogicalCallContext(IllogicalCallContext value) { }

	[ReliabilityContractAttribute] // RVA: 0xD9A004 Offset: 0xD9A004 VA: 0xD9A004
	// RVA: 0x213E668 Offset: 0x213E668 VA: 0x213E668
	internal SynchronizationContext get_SynchronizationContext() { }

	[ReliabilityContractAttribute] // RVA: 0xD9A01C Offset: 0xD9A01C VA: 0xD9A01C
	// RVA: 0x213E670 Offset: 0x213E670 VA: 0x213E670
	internal void set_SynchronizationContext(SynchronizationContext value) { }

	[ReliabilityContractAttribute] // RVA: 0xD9A034 Offset: 0xD9A034 VA: 0xD9A034
	// RVA: 0x213E678 Offset: 0x213E678 VA: 0x213E678
	internal SynchronizationContext get_SynchronizationContextNoFlow() { }

	[ReliabilityContractAttribute] // RVA: 0xD9A04C Offset: 0xD9A04C VA: 0xD9A04C
	// RVA: 0x213E680 Offset: 0x213E680 VA: 0x213E680
	internal void set_SynchronizationContextNoFlow(SynchronizationContext value) { }

	// RVA: 0x213E688 Offset: 0x213E688 VA: 0x213E688 Slot: 4
	public void Dispose() { }

	// RVA: 0x213B084 Offset: 0x213B084 VA: 0x213B084
	public static void Run(ExecutionContext executionContext, ContextCallback callback, object state) { }

	[FriendAccessAllowedAttribute] // RVA: 0xD9A064 Offset: 0xD9A064 VA: 0xD9A064
	// RVA: 0x213E68C Offset: 0x213E68C VA: 0x213E68C
	internal static void Run(ExecutionContext executionContext, ContextCallback callback, object state, bool preserveSyncCtx) { }

	[HandleProcessCorruptedStateExceptionsAttribute] // RVA: 0xD9A074 Offset: 0xD9A074 VA: 0xD9A074
	// RVA: 0x213E718 Offset: 0x213E718 VA: 0x213E718
	internal static void RunInternal(ExecutionContext executionContext, ContextCallback callback, object state, bool preserveSyncCtx) { }

	// RVA: 0x213EC80 Offset: 0x213EC80 VA: 0x213EC80
	internal static void EstablishCopyOnWriteScope(ref ExecutionContextSwitcher ecsw) { }

	// RVA: 0x213E9BC Offset: 0x213E9BC VA: 0x213E9BC
	private static void EstablishCopyOnWriteScope(Thread currentThread, bool knownNullWindowsIdentity, ref ExecutionContextSwitcher ecsw) { }

	[HandleProcessCorruptedStateExceptionsAttribute] // RVA: 0xD9A084 Offset: 0xD9A084 VA: 0xD9A084
	// RVA: 0x213EA18 Offset: 0x213EA18 VA: 0x213EA18
	internal static ExecutionContextSwitcher SetExecutionContext(ExecutionContext executionContext, bool preserveSyncCtx) { }

	// RVA: 0x213EDEC Offset: 0x213EDEC VA: 0x213EDEC
	public ExecutionContext CreateCopy() { }

	// RVA: 0x213EF28 Offset: 0x213EF28 VA: 0x213EF28
	internal ExecutionContext CreateMutableCopy() { }

	// RVA: 0x213F02C Offset: 0x213F02C VA: 0x213F02C
	public static bool IsFlowSuppressed() { }

	// RVA: 0x213F060 Offset: 0x213F060 VA: 0x213F060
	public static ExecutionContext Capture() { }

	[FriendAccessAllowedAttribute] // RVA: 0xD9A094 Offset: 0xD9A094 VA: 0xD9A094
	// RVA: 0x213F0C0 Offset: 0x213F0C0 VA: 0x213F0C0
	internal static ExecutionContext FastCapture() { }

	// RVA: 0x213B570 Offset: 0x213B570 VA: 0x213B570
	internal static ExecutionContext Capture(ref StackCrawlMark stackMark, ExecutionContext.CaptureOptions options) { }

	// RVA: 0x213F13C Offset: 0x213F13C VA: 0x213F13C Slot: 5
	public void GetObjectData(SerializationInfo info, StreamingContext context) { }

	// RVA: 0x213F234 Offset: 0x213F234 VA: 0x213F234
	private void .ctor(SerializationInfo info, StreamingContext context) { }

	// RVA: 0x213E938 Offset: 0x213E938 VA: 0x213E938
	internal bool IsDefaultFTContext(bool ignoreSyncCtx) { }

	// RVA: 0x213F31C Offset: 0x213F31C VA: 0x213F31C
	private static void .cctor() { }
}

// Namespace: 
