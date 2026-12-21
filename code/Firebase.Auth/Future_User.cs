// namespace: Firebase.Auth
// kind: class
// source: dump.cs lines 363897-363947

internal class Future_User : FutureBase // TypeDefIndex: 6382
{
	// Fields
	private HandleRef swigCPtr; // 0x28
	private static Dictionary<int, Future_User.Action> Callbacks; // 0x0
	private static int CallbackIndex; // 0x8
	private static object CallbackLock; // 0x10
	private IntPtr callbackData; // 0x38
	private Future_User.SWIG_CompletionDelegate SWIG_CompletionCB; // 0x40

	// Methods

	// RVA: 0x2558294 Offset: 0x2558294 VA: 0x2558294
	internal void .ctor(IntPtr cPtr, bool cMemoryOwn) { }

	// RVA: 0x255E230 Offset: 0x255E230 VA: 0x255E230 Slot: 1
	protected override void Finalize() { }

	// RVA: 0x255E2A0 Offset: 0x255E2A0 VA: 0x255E2A0 Slot: 5
	public override void Dispose() { }

	// RVA: 0x255834C Offset: 0x255834C VA: 0x255834C
	public static Task<FirebaseUser> GetTask(Future_User fu) { }

	// RVA: 0x255E684 Offset: 0x255E684 VA: 0x255E684
	private void ThrowIfDisposed() { }

	// RVA: 0x255E480 Offset: 0x255E480 VA: 0x255E480
	public void SetOnCompletionCallback(Future_User.Action userCompletionCallback) { }

	// RVA: 0x255E434 Offset: 0x255E434 VA: 0x255E434
	private void SetCompletionData(IntPtr data) { }

	[MonoPInvokeCallbackAttribute] // RVA: 0xE0E5F4 Offset: 0xE0E5F4 VA: 0xE0E5F4
	// RVA: 0x255E0A4 Offset: 0x255E0A4 VA: 0x255E0A4
	private static void SWIG_CompletionDispatcher(int key) { }

	// RVA: 0x255E724 Offset: 0x255E724 VA: 0x255E724
	internal IntPtr SWIG_OnCompletion(Future_User.SWIG_CompletionDelegate cs_callback, int cs_key) { }

	// RVA: 0x255E7D8 Offset: 0x255E7D8 VA: 0x255E7D8
	public void SWIG_FreeCompletionData(IntPtr data) { }

	// RVA: 0x255EA88 Offset: 0x255EA88 VA: 0x255EA88
	public FirebaseUser GetResult() { }

	// RVA: 0x255EB7C Offset: 0x255EB7C VA: 0x255EB7C
	private static void .cctor() { }
}

// Namespace: 
