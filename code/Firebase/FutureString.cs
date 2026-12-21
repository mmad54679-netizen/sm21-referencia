// namespace: Firebase
// kind: class
// source: dump.cs lines 339761-339811

internal class FutureString : FutureBase // TypeDefIndex: 5685
{
	// Fields
	private HandleRef swigCPtr; // 0x28
	private static Dictionary<int, FutureString.Action> Callbacks; // 0x0
	private static int CallbackIndex; // 0x8
	private static object CallbackLock; // 0x10
	private IntPtr callbackData; // 0x38
	private FutureString.SWIG_CompletionDelegate SWIG_CompletionCB; // 0x40

	// Methods

	// RVA: 0x28269F8 Offset: 0x28269F8 VA: 0x28269F8
	internal void .ctor(IntPtr cPtr, bool cMemoryOwn) { }

	// RVA: 0x2826AAC Offset: 0x2826AAC VA: 0x2826AAC Slot: 1
	protected override void Finalize() { }

	// RVA: 0x2826B14 Offset: 0x2826B14 VA: 0x2826B14 Slot: 5
	public override void Dispose() { }

	// RVA: 0x2826CD8 Offset: 0x2826CD8 VA: 0x2826CD8
	public static Task<string> GetTask(FutureString fu) { }

	// RVA: 0x2827034 Offset: 0x2827034 VA: 0x2827034
	private void ThrowIfDisposed() { }

	// RVA: 0x2826E30 Offset: 0x2826E30 VA: 0x2826E30
	public void SetOnCompletionCallback(FutureString.Action userCompletionCallback) { }

	// RVA: 0x2826CA4 Offset: 0x2826CA4 VA: 0x2826CA4
	private void SetCompletionData(IntPtr data) { }

	[MonoPInvokeCallbackAttribute] // RVA: 0xDFD214 Offset: 0xDFD214 VA: 0xDFD214
	// RVA: 0x282686C Offset: 0x282686C VA: 0x282686C
	private static void SWIG_CompletionDispatcher(int key) { }

	// RVA: 0x28270D4 Offset: 0x28270D4 VA: 0x28270D4
	internal IntPtr SWIG_OnCompletion(FutureString.SWIG_CompletionDelegate cs_callback, int cs_key) { }

	// RVA: 0x2827180 Offset: 0x2827180 VA: 0x2827180
	public void SWIG_FreeCompletionData(IntPtr data) { }

	// RVA: 0x2827428 Offset: 0x2827428 VA: 0x2827428
	public string GetResult() { }

	// RVA: 0x28274BC Offset: 0x28274BC VA: 0x28274BC
	private static void .cctor() { }
}

// Namespace: 
