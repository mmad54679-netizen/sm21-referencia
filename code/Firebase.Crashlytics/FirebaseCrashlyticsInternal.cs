// namespace: Firebase.Crashlytics
// kind: class
// source: dump.cs lines 364633-364666

internal class FirebaseCrashlyticsInternal : IDisposable // TypeDefIndex: 6408
{
	// Fields
	private HandleRef swigCPtr; // 0x10
	protected bool swigCMemOwn; // 0x20

	// Properties
	internal bool IsDisposed { get; }

	// Methods

	// RVA: 0x2B79EEC Offset: 0x2B79EEC VA: 0x2B79EEC
	internal void .ctor(IntPtr cPtr, bool cMemoryOwn) { }

	// RVA: 0x2B79F50 Offset: 0x2B79F50 VA: 0x2B79F50 Slot: 1
	protected override void Finalize() { }

	// RVA: 0x2B79FC0 Offset: 0x2B79FC0 VA: 0x2B79FC0 Slot: 5
	public virtual void Dispose() { }

	// RVA: 0x2B7617C Offset: 0x2B7617C VA: 0x2B7617C
	internal bool get_IsDisposed() { }

	// RVA: 0x2B75D28 Offset: 0x2B75D28 VA: 0x2B75D28
	internal static FirebaseCrashlyticsInternal GetInstance(FirebaseApp app, out InitResult init_result_out) { }

	// RVA: 0x2B76BA8 Offset: 0x2B76BA8 VA: 0x2B76BA8
	public void SetUserId(string id) { }

	// RVA: 0x2B76AAC Offset: 0x2B76AAC VA: 0x2B76AAC
	public void LogException(string name, string reason, StackFrames frames) { }
}

// Namespace: Firebase.Crashlytics
