// namespace: Firebase.Auth
// kind: class
// source: dump.cs lines 363689-363739

internal class Future_Credential : FutureBase // TypeDefIndex: 6374
{
	// Fields
	private HandleRef swigCPtr; // 0x28
	private static Dictionary<int, Future_Credential.Action> Callbacks; // 0x0
	private static int CallbackIndex; // 0x8
	private static object CallbackLock; // 0x10
	private IntPtr callbackData; // 0x38
	private Future_Credential.SWIG_CompletionDelegate SWIG_CompletionCB; // 0x40

	// Methods

	// RVA: 0x255ADC4 Offset: 0x255ADC4 VA: 0x255ADC4
	internal void .ctor(IntPtr cPtr, bool cMemoryOwn) { }

	// RVA: 0x255AE7C Offset: 0x255AE7C VA: 0x255AE7C Slot: 1
	protected override void Finalize() { }

	// RVA: 0x255AEEC Offset: 0x255AEEC VA: 0x255AEEC Slot: 5
	public override void Dispose() { }

	// RVA: 0x255B0B4 Offset: 0x255B0B4 VA: 0x255B0B4
	public static Task<Credential> GetTask(Future_Credential fu) { }

	// RVA: 0x255B418 Offset: 0x255B418 VA: 0x255B418
	private void ThrowIfDisposed() { }

	// RVA: 0x255B214 Offset: 0x255B214 VA: 0x255B214
	public void SetOnCompletionCallback(Future_Credential.Action userCompletionCallback) { }

	// RVA: 0x255B080 Offset: 0x255B080 VA: 0x255B080
	private void SetCompletionData(IntPtr data) { }

	[MonoPInvokeCallbackAttribute] // RVA: 0xE0E52C Offset: 0xE0E52C VA: 0xE0E52C
	// RVA: 0x255AC38 Offset: 0x255AC38 VA: 0x255AC38
	private static void SWIG_CompletionDispatcher(int key) { }

	// RVA: 0x255B4B8 Offset: 0x255B4B8 VA: 0x255B4B8
	internal IntPtr SWIG_OnCompletion(Future_Credential.SWIG_CompletionDelegate cs_callback, int cs_key) { }

	// RVA: 0x255B56C Offset: 0x255B56C VA: 0x255B56C
	public void SWIG_FreeCompletionData(IntPtr data) { }

	// RVA: 0x255B81C Offset: 0x255B81C VA: 0x255B81C
	public Credential GetResult() { }

	// RVA: 0x255B8DC Offset: 0x255B8DC VA: 0x255B8DC
	private static void .cctor() { }
}

// Namespace: 
