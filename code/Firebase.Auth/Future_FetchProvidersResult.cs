// namespace: Firebase.Auth
// kind: class
// source: dump.cs lines 363793-363843

internal class Future_FetchProvidersResult : FutureBase // TypeDefIndex: 6378
{
	// Fields
	private HandleRef swigCPtr; // 0x28
	private static Dictionary<int, Future_FetchProvidersResult.Action> Callbacks; // 0x0
	private static int CallbackIndex; // 0x8
	private static object CallbackLock; // 0x10
	private IntPtr callbackData; // 0x38
	private Future_FetchProvidersResult.SWIG_CompletionDelegate SWIG_CompletionCB; // 0x40

	// Methods

	// RVA: 0x2558094 Offset: 0x2558094 VA: 0x2558094
	internal void .ctor(IntPtr cPtr, bool cMemoryOwn) { }

	// RVA: 0x255C03C Offset: 0x255C03C VA: 0x255C03C Slot: 1
	protected override void Finalize() { }

	// RVA: 0x255C0AC Offset: 0x255C0AC VA: 0x255C0AC Slot: 5
	public override void Dispose() { }

	// RVA: 0x255814C Offset: 0x255814C VA: 0x255814C
	public static Task<FetchProvidersResult> GetTask(Future_FetchProvidersResult fu) { }

	// RVA: 0x255C490 Offset: 0x255C490 VA: 0x255C490
	private void ThrowIfDisposed() { }

	// RVA: 0x255C28C Offset: 0x255C28C VA: 0x255C28C
	public void SetOnCompletionCallback(Future_FetchProvidersResult.Action userCompletionCallback) { }

	// RVA: 0x255C240 Offset: 0x255C240 VA: 0x255C240
	private void SetCompletionData(IntPtr data) { }

	[MonoPInvokeCallbackAttribute] // RVA: 0xE0E590 Offset: 0xE0E590 VA: 0xE0E590
	// RVA: 0x255BEB0 Offset: 0x255BEB0 VA: 0x255BEB0
	private static void SWIG_CompletionDispatcher(int key) { }

	// RVA: 0x255C530 Offset: 0x255C530 VA: 0x255C530
	internal IntPtr SWIG_OnCompletion(Future_FetchProvidersResult.SWIG_CompletionDelegate cs_callback, int cs_key) { }

	// RVA: 0x255C5E4 Offset: 0x255C5E4 VA: 0x255C5E4
	public void SWIG_FreeCompletionData(IntPtr data) { }

	// RVA: 0x255C894 Offset: 0x255C894 VA: 0x255C894
	public FetchProvidersResult GetResult() { }

	// RVA: 0x255C954 Offset: 0x255C954 VA: 0x255C954
	private static void .cctor() { }
}

// Namespace: 
