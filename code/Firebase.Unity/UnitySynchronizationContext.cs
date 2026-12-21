// namespace: Firebase.Unity
// kind: class
// source: dump.cs lines 318619-318652

internal class UnitySynchronizationContext : SynchronizationContext // TypeDefIndex: 5262
{
	// Fields
	private static UnitySynchronizationContext _instance; // 0x0
	private Queue<Tuple<SendOrPostCallback, object>> queue; // 0x18
	private UnitySynchronizationContext.SynchronizationContextBehavoir behavior; // 0x20
	private int mainThreadId; // 0x28
	private static Dictionary<int, ManualResetEvent> signalDictionary; // 0x8

	// Methods

	// RVA: 0x2B7FDEC Offset: 0x2B7FDEC VA: 0x2B7FDEC
	private void .ctor(GameObject gameObject) { }

	// RVA: 0x2B7E480 Offset: 0x2B7E480 VA: 0x2B7E480
	public static void Create(GameObject gameObject) { }

	// RVA: 0x2B7ED28 Offset: 0x2B7ED28 VA: 0x2B7ED28
	public static void Destroy() { }

	// RVA: 0x2B7FEFC Offset: 0x2B7FEFC VA: 0x2B7FEFC
	private ManualResetEvent GetThreadEvent() { }

	// RVA: 0x2B800D8 Offset: 0x2B800D8 VA: 0x2B800D8 Slot: 5
	public override void Post(SendOrPostCallback d, object state) { }

	// RVA: 0x2B801E0 Offset: 0x2B801E0 VA: 0x2B801E0 Slot: 4
	public override void Send(SendOrPostCallback d, object state) { }

	// RVA: 0x2B8032C Offset: 0x2B8032C VA: 0x2B8032C
	private static void .cctor() { }
}

// Namespace: 
