// namespace: System.Threading
// kind: class
// source: dump.cs lines 76936-77165

public sealed class Thread : CriticalFinalizerObject, _Thread // TypeDefIndex: 817
{
	// Fields
	private static LocalDataStoreMgr s_LocalDataStoreMgr; // 0x0
	[ThreadStaticAttribute] // RVA: 0xD96C94 Offset: 0xD96C94 VA: 0xD96C94
	private static LocalDataStoreHolder s_LocalDataStore; // 0x80000000
	[ThreadStaticAttribute] // RVA: 0xD96CA4 Offset: 0xD96CA4 VA: 0xD96CA4
	internal static CultureInfo m_CurrentCulture; // 0x80000008
	[ThreadStaticAttribute] // RVA: 0xD96CB4 Offset: 0xD96CB4 VA: 0xD96CB4
	internal static CultureInfo m_CurrentUICulture; // 0x80000010
	private static AsyncLocal<CultureInfo> s_asyncLocalCurrentCulture; // 0x8
	private static AsyncLocal<CultureInfo> s_asyncLocalCurrentUICulture; // 0x10
	private InternalThread internal_thread; // 0x10
	private object m_ThreadStartArg; // 0x18
	private object pending_exception; // 0x20
	private IPrincipal principal; // 0x28
	private int principal_version; // 0x30
	[ThreadStaticAttribute] // RVA: 0xD96CC4 Offset: 0xD96CC4 VA: 0xD96CC4
	private static Thread current_thread; // 0x80000018
	private MulticastDelegate m_Delegate; // 0x38
	private ExecutionContext m_ExecutionContext; // 0x40
	private bool m_ExecutionContextBelongsToOuterScope; // 0x48

	// Properties
	internal bool ExecutionContextBelongsToCurrentScope { get; set; }
	public CultureInfo CurrentUICulture { get; set; }
	public CultureInfo CurrentCulture { get; set; }
	private InternalThread Internal { get; }
	public static Context CurrentContext { get; }
	public static Thread CurrentThread { get; }
	internal static int CurrentThreadId { get; }
	public bool IsThreadPoolThread { get; }
	internal bool IsThreadPoolThreadInternal { get; }
	public bool IsBackground { set; }
	public string Name { set; }
	public ThreadState ThreadState { get; }
	public int ManagedThreadId { get; }

	// Methods

	// RVA: 0x19B7624 Offset: 0x19B7624 VA: 0x19B7624
	private static void AsyncLocalSetCurrentCulture(AsyncLocalValueChangedArgs<CultureInfo> args) { }

	// RVA: 0x19B767C Offset: 0x19B767C VA: 0x19B767C
	private static void AsyncLocalSetCurrentUICulture(AsyncLocalValueChangedArgs<CultureInfo> args) { }

	// RVA: 0x19B76D4 Offset: 0x19B76D4 VA: 0x19B76D4
	public void .ctor(ThreadStart start) { }

	// RVA: 0x19B71C8 Offset: 0x19B71C8 VA: 0x19B71C8
	public void .ctor(ParameterizedThreadStart start) { }

	// RVA: 0x19B7874 Offset: 0x19B7874 VA: 0x19B7874
	public void Start() { }

	// RVA: 0x19B72B8 Offset: 0x19B72B8 VA: 0x19B72B8
	public void Start(object parameter) { }

	// RVA: 0x19B789C Offset: 0x19B789C VA: 0x19B789C
	private void Start(ref StackCrawlMark stackMark) { }

	[ReliabilityContractAttribute] // RVA: 0xD9A130 Offset: 0xD9A130 VA: 0xD9A130
	// RVA: 0x19ABC24 Offset: 0x19ABC24 VA: 0x19ABC24
	internal ExecutionContext.Reader GetExecutionContextReader() { }

	// RVA: 0x19B7A0C Offset: 0x19B7A0C VA: 0x19B7A0C
	internal bool get_ExecutionContextBelongsToCurrentScope() { }

	// RVA: 0x19B7A1C Offset: 0x19B7A1C VA: 0x19B7A1C
	internal void set_ExecutionContextBelongsToCurrentScope(bool value) { }

	[ReliabilityContractAttribute] // RVA: 0xD9A148 Offset: 0xD9A148 VA: 0xD9A148
	// RVA: 0x19ABB40 Offset: 0x19ABB40 VA: 0x19ABB40
	internal ExecutionContext GetMutableExecutionContext() { }

	[ReliabilityContractAttribute] // RVA: 0xD9A160 Offset: 0xD9A160 VA: 0xD9A160
	// RVA: 0x19B7A2C Offset: 0x19B7A2C VA: 0x19B7A2C
	internal void SetExecutionContext(ExecutionContext value, bool belongsToCurrentScope) { }

	[ReliabilityContractAttribute] // RVA: 0xD9A178 Offset: 0xD9A178 VA: 0xD9A178
	// RVA: 0x19B7A40 Offset: 0x19B7A40 VA: 0x19B7A40
	internal void SetExecutionContext(ExecutionContext.Reader value, bool belongsToCurrentScope) { }

	// RVA: 0x19B7A54 Offset: 0x19B7A54 VA: 0x19B7A54
	private static void SleepInternal(int millisecondsTimeout) { }

	// RVA: 0x19AB53C Offset: 0x19AB53C VA: 0x19AB53C
	public static void Sleep(int millisecondsTimeout) { }

	[ReliabilityContractAttribute] // RVA: 0xD9A190 Offset: 0xD9A190 VA: 0xD9A190
	// RVA: 0x19B7A58 Offset: 0x19B7A58 VA: 0x19B7A58
	private static bool YieldInternal() { }

	[ReliabilityContractAttribute] // RVA: 0xD9A1A8 Offset: 0xD9A1A8 VA: 0xD9A1A8
	// RVA: 0x19AB5E4 Offset: 0x19AB5E4 VA: 0x19AB5E4
	public static bool Yield() { }

	// RVA: 0x19B7778 Offset: 0x19B7778 VA: 0x19B7778
	private void SetStartHelper(Delegate start, int maxStackSize) { }

	// RVA: 0x19B7B94 Offset: 0x19B7B94 VA: 0x19B7B94
	public CultureInfo get_CurrentUICulture() { }

	// RVA: 0x19B7C50 Offset: 0x19B7C50 VA: 0x19B7C50
	public void set_CurrentUICulture(CultureInfo value) { }

	// RVA: 0x19B7B98 Offset: 0x19B7B98 VA: 0x19B7B98
	internal CultureInfo GetCurrentUICultureNoAppX() { }

	// RVA: 0x19B7EA8 Offset: 0x19B7EA8 VA: 0x19B7EA8
	public CultureInfo get_CurrentCulture() { }

	// RVA: 0x19B7F64 Offset: 0x19B7F64 VA: 0x19B7F64
	public void set_CurrentCulture(CultureInfo value) { }

	// RVA: 0x19B7EAC Offset: 0x19B7EAC VA: 0x19B7EAC
	private CultureInfo GetCurrentCultureNoAppX() { }

	// RVA: 0x19B7E0C Offset: 0x19B7E0C VA: 0x19B7E0C
	private static void nativeInitCultureAccessors() { }

	// RVA: 0x19B80F0 Offset: 0x19B80F0 VA: 0x19B80F0
	public static void MemoryBarrier() { }

	// RVA: 0x19B80F4 Offset: 0x19B80F4 VA: 0x19B80F4
	private void ConstructInternalThread() { }

	// RVA: 0x19B80F8 Offset: 0x19B80F8 VA: 0x19B80F8
	private InternalThread get_Internal() { }

	// RVA: 0x19B8128 Offset: 0x19B8128 VA: 0x19B8128
	public static Context get_CurrentContext() { }

	// RVA: 0x19B8130 Offset: 0x19B8130 VA: 0x19B8130
	private static Thread GetCurrentThread() { }

	[ReliabilityContractAttribute] // RVA: 0xD9A1C0 Offset: 0xD9A1C0 VA: 0xD9A1C0
	// RVA: 0x19AB6C4 Offset: 0x19AB6C4 VA: 0x19AB6C4
	public static Thread get_CurrentThread() { }

	// RVA: 0x19B8134 Offset: 0x19B8134 VA: 0x19B8134
	internal static int get_CurrentThreadId() { }

	// RVA: 0x19B815C Offset: 0x19B815C VA: 0x19B815C
	public static int GetDomainID() { }

	// RVA: 0x19B8160 Offset: 0x19B8160 VA: 0x19B8160
	private IntPtr Thread_internal(MulticastDelegate start) { }

	[ReliabilityContractAttribute] // RVA: 0xD9A1D8 Offset: 0xD9A1D8 VA: 0xD9A1D8
	// RVA: 0x19B8164 Offset: 0x19B8164 VA: 0x19B8164 Slot: 1
	protected override void Finalize() { }

	// RVA: 0x19B6A08 Offset: 0x19B6A08 VA: 0x19B6A08
	public bool get_IsThreadPoolThread() { }

	// RVA: 0x19B816C Offset: 0x19B816C VA: 0x19B816C
	internal bool get_IsThreadPoolThreadInternal() { }

	// RVA: 0x19B726C Offset: 0x19B726C VA: 0x19B726C
	public void set_IsBackground(bool value) { }

	// RVA: 0x19B8240 Offset: 0x19B8240 VA: 0x19B8240
	private static void SetName_internal(InternalThread thread, string name) { }

	// RVA: 0x19B8244 Offset: 0x19B8244 VA: 0x19B8244
	public void set_Name(string value) { }

	// RVA: 0x19B2D54 Offset: 0x19B2D54 VA: 0x19B2D54
	public ThreadState get_ThreadState() { }

	// RVA: 0x19B8280 Offset: 0x19B8280 VA: 0x19B8280
	private static void Abort_internal(InternalThread thread, object stateInfo) { }

	// RVA: 0x19B8284 Offset: 0x19B8284 VA: 0x19B8284
	public void Abort() { }

	// RVA: 0x19B82B8 Offset: 0x19B82B8 VA: 0x19B82B8
	private static void SpinWait_nop() { }

	[ReliabilityContractAttribute] // RVA: 0xD9A1F0 Offset: 0xD9A1F0 VA: 0xD9A1F0
	// RVA: 0x19AB508 Offset: 0x19AB508 VA: 0x19AB508
	public static void SpinWait(int iterations) { }

	// RVA: 0x19B7970 Offset: 0x19B7970 VA: 0x19B7970
	private void StartInternal(IPrincipal principal, ref StackCrawlMark stackMark) { }

	// RVA: 0x19B8238 Offset: 0x19B8238 VA: 0x19B8238
	private static void SetState(InternalThread thread, ThreadState set) { }

	// RVA: 0x19B823C Offset: 0x19B823C VA: 0x19B823C
	private static void ClrState(InternalThread thread, ThreadState clr) { }

	// RVA: 0x19B827C Offset: 0x19B827C VA: 0x19B827C
	private static ThreadState GetState(InternalThread thread) { }

	// RVA: 0x19B82BC Offset: 0x19B82BC VA: 0x19B82BC
	public static void VolatileWrite(ref int address, int value) { }

	// RVA: 0x19B82C0 Offset: 0x19B82C0 VA: 0x19B82C0
	private static int SystemMaxStackStize() { }

	// RVA: 0x19B7A5C Offset: 0x19B7A5C VA: 0x19B7A5C
	private static int GetProcessDefaultStackSize(int maxStackSize) { }

	// RVA: 0x19B7B54 Offset: 0x19B7B54 VA: 0x19B7B54
	private void SetStart(MulticastDelegate start, int maxStackSize) { }

	[ReliabilityContractAttribute] // RVA: 0xD9A208 Offset: 0xD9A208 VA: 0xD9A208
	// RVA: 0x19AB71C Offset: 0x19AB71C VA: 0x19AB71C
	public int get_ManagedThreadId() { }

	[ReliabilityContractAttribute] // RVA: 0xD9A220 Offset: 0xD9A220 VA: 0xD9A220
	// RVA: 0x19AAD1C Offset: 0x19AAD1C VA: 0x19AAD1C
	public static void BeginCriticalRegion() { }

	[ReliabilityContractAttribute] // RVA: 0xD9A238 Offset: 0xD9A238 VA: 0xD9A238
	// RVA: 0x19AB280 Offset: 0x19AB280 VA: 0x19AB280
	public static void EndCriticalRegion() { }

	[ComVisibleAttribute] // RVA: 0xD9A250 Offset: 0xD9A250 VA: 0xD9A250
	// RVA: 0x19B82C4 Offset: 0x19B82C4 VA: 0x19B82C4 Slot: 2
	public override int GetHashCode() { }

	// RVA: 0x19B81A4 Offset: 0x19B81A4 VA: 0x19B81A4
	private ThreadState ValidateThreadState() { }
}

// Namespace: System.Threading
[Serializable]
