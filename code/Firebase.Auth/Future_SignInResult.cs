// namespace: Firebase.Auth
// kind: class
// source: dump.cs lines 363585-363635

internal class Future_SignInResult : FutureBase // TypeDefIndex: 6370
{
	// Fields
	private HandleRef swigCPtr; // 0x28
	private static Dictionary<int, Future_SignInResult.Action> Callbacks; // 0x0
	private static int CallbackIndex; // 0x8
	private static object CallbackLock; // 0x10
	private IntPtr callbackData; // 0x38
	private Future_SignInResult.SWIG_CompletionDelegate SWIG_CompletionCB; // 0x40

	// Methods

	// RVA: 0x2558494 Offset: 0x2558494 VA: 0x2558494
	internal void .ctor(IntPtr cPtr, bool cMemoryOwn) { }

	// RVA: 0x255D0B4 Offset: 0x255D0B4 VA: 0x255D0B4 Slot: 1
	protected override void Finalize() { }

	// RVA: 0x255D124 Offset: 0x255D124 VA: 0x255D124 Slot: 5
	public override void Dispose() { }

	// RVA: 0x255854C Offset: 0x255854C VA: 0x255854C
	public static Task<SignInResult> GetTask(Future_SignInResult fu) { }

	// RVA: 0x255D508 Offset: 0x255D508 VA: 0x255D508
	private void ThrowIfDisposed() { }

	// RVA: 0x255D304 Offset: 0x255D304 VA: 0x255D304
	public void SetOnCompletionCallback(Future_SignInResult.Action userCompletionCallback) { }

	// RVA: 0x255D2B8 Offset: 0x255D2B8 VA: 0x255D2B8
	private void SetCompletionData(IntPtr data) { }

	[MonoPInvokeCallbackAttribute] // RVA: 0xE0E4C8 Offset: 0xE0E4C8 VA: 0xE0E4C8
	// RVA: 0x255CF28 Offset: 0x255CF28 VA: 0x255CF28
	private static void SWIG_CompletionDispatcher(int key) { }

	// RVA: 0x255D5A8 Offset: 0x255D5A8 VA: 0x255D5A8
	internal IntPtr SWIG_OnCompletion(Future_SignInResult.SWIG_CompletionDelegate cs_callback, int cs_key) { }

	// RVA: 0x255D65C Offset: 0x255D65C VA: 0x255D65C
	public void SWIG_FreeCompletionData(IntPtr data) { }

	// RVA: 0x255D90C Offset: 0x255D90C VA: 0x255D90C
	public SignInResult GetResult() { }

	// RVA: 0x255DA30 Offset: 0x255DA30 VA: 0x255DA30
	private static void .cctor() { }
}

// Namespace: 
