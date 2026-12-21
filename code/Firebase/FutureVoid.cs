// namespace: Firebase
// kind: class
// source: dump.cs lines 339660-339707

internal class FutureVoid : FutureBase // TypeDefIndex: 5681
{
	// Fields
	private HandleRef swigCPtr; // 0x28
	private static Dictionary<int, FutureVoid.Action> Callbacks; // 0x0
	private static int CallbackIndex; // 0x8
	private static object CallbackLock; // 0x10
	private IntPtr callbackData; // 0x38
	private FutureVoid.SWIG_CompletionDelegate SWIG_CompletionCB; // 0x40

	// Methods

	// RVA: 0x281C25C Offset: 0x281C25C VA: 0x281C25C
	internal void .ctor(IntPtr cPtr, bool cMemoryOwn) { }

	// RVA: 0x2827C08 Offset: 0x2827C08 VA: 0x2827C08 Slot: 1
	protected override void Finalize() { }

	// RVA: 0x2827C70 Offset: 0x2827C70 VA: 0x2827C70 Slot: 5
	public override void Dispose() { }

	// RVA: 0x281C310 Offset: 0x281C310 VA: 0x281C310
	public static Task GetTask(FutureVoid fu) { }

	// RVA: 0x2828050 Offset: 0x2828050 VA: 0x2828050
	private void ThrowIfDisposed() { }

	// RVA: 0x2827E4C Offset: 0x2827E4C VA: 0x2827E4C
	public void SetOnCompletionCallback(FutureVoid.Action userCompletionCallback) { }

	// RVA: 0x2827E00 Offset: 0x2827E00 VA: 0x2827E00
	private void SetCompletionData(IntPtr data) { }

	[MonoPInvokeCallbackAttribute] // RVA: 0xDFD1B0 Offset: 0xDFD1B0 VA: 0xDFD1B0
	// RVA: 0x2827A7C Offset: 0x2827A7C VA: 0x2827A7C
	private static void SWIG_CompletionDispatcher(int key) { }

	// RVA: 0x28280F0 Offset: 0x28280F0 VA: 0x28280F0
	internal IntPtr SWIG_OnCompletion(FutureVoid.SWIG_CompletionDelegate cs_callback, int cs_key) { }

	// RVA: 0x282819C Offset: 0x282819C VA: 0x282819C
	public void SWIG_FreeCompletionData(IntPtr data) { }

	// RVA: 0x2828444 Offset: 0x2828444 VA: 0x2828444
	private static void .cctor() { }
}

// Namespace: 
