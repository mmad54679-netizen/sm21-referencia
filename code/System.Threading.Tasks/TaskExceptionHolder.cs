// namespace: System.Threading.Tasks
// kind: class
// source: dump.cs lines 81079-81141

internal class TaskExceptionHolder // TypeDefIndex: 896
{
	// Fields
	private static readonly bool s_failFastOnUnobservedException; // 0x0
	private static bool s_domainUnloadStarted; // 0x1
	private static EventHandler s_adUnloadEventHandler; // 0x8
	private readonly Task m_task; // 0x10
	private List<ExceptionDispatchInfo> m_faultExceptions; // 0x18
	private ExceptionDispatchInfo m_cancellationException; // 0x20
	private bool m_isHandled; // 0x28

	// Properties
	internal bool ContainsFaultList { get; }

	// Methods

	// RVA: 0x19B0238 Offset: 0x19B0238 VA: 0x19B0238
	internal void .ctor(Task task) { }

	// RVA: 0x19B4D9C Offset: 0x19B4D9C VA: 0x19B4D9C
	private static bool ShouldFailFastOnUnobservedException() { }

	// RVA: 0x19B4C78 Offset: 0x19B4C78 VA: 0x19B4C78
	private static void EnsureADUnloadCallbackRegistered() { }

	// RVA: 0x19B4DA4 Offset: 0x19B4DA4 VA: 0x19B4DA4
	private static void AppDomainUnloadCallback(object sender, EventArgs e) { }

	// RVA: 0x19B4E14 Offset: 0x19B4E14 VA: 0x19B4E14 Slot: 1
	protected override void Finalize() { }

	// RVA: 0x19AFA20 Offset: 0x19AFA20 VA: 0x19AFA20
	internal bool get_ContainsFaultList() { }

	// RVA: 0x19B02B4 Offset: 0x19B02B4 VA: 0x19B02B4
	internal void Add(object exceptionObject, bool representsCancellation) { }

	// RVA: 0x19B55C0 Offset: 0x19B55C0 VA: 0x19B55C0
	private void SetCancellationException(object exceptionObject) { }

	// RVA: 0x19B567C Offset: 0x19B567C VA: 0x19B567C
	private void AddFaultException(object exceptionObject) { }

	// RVA: 0x19B5BA8 Offset: 0x19B5BA8 VA: 0x19B5BA8
	private void MarkAsUnhandled() { }

	// RVA: 0x19B0038 Offset: 0x19B0038 VA: 0x19B0038
	internal void MarkAsHandled(bool calledFromFinalizer) { }

	// RVA: 0x19B0360 Offset: 0x19B0360 VA: 0x19B0360
	internal AggregateException CreateExceptionObject(bool calledFromFinalizer, Exception includeThisException) { }

	// RVA: 0x19B05CC Offset: 0x19B05CC VA: 0x19B05CC
	internal ReadOnlyCollection<ExceptionDispatchInfo> GetExceptionDispatchInfos() { }

	// RVA: 0x19B5C28 Offset: 0x19B5C28 VA: 0x19B5C28
	internal ExceptionDispatchInfo GetCancellationExceptionDispatchInfo() { }

	// RVA: 0x19B5C30 Offset: 0x19B5C30 VA: 0x19B5C30
	private static void .cctor() { }
}

// Namespace: System.Threading.Tasks
