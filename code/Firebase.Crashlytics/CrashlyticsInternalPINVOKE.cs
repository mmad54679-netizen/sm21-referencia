// namespace: Firebase.Crashlytics
// kind: class
// source: dump.cs lines 364395-364449

internal class CrashlyticsInternalPINVOKE // TypeDefIndex: 6401
{
	// Fields
	protected static CrashlyticsInternalPINVOKE.SWIGExceptionHelper swigExceptionHelper; // 0x0
	protected static CrashlyticsInternalPINVOKE.SWIGStringHelper swigStringHelper; // 0x8

	// Methods

	// RVA: 0x2B772F4 Offset: 0x2B772F4 VA: 0x2B772F4
	private static void .cctor() { }

	// RVA: 0x2B77398 Offset: 0x2B77398 VA: 0x2B77398
	public static extern void StackFrames_Add(HandleRef jarg1, HandleRef jarg2) { }

	// RVA: 0x2B77428 Offset: 0x2B77428 VA: 0x2B77428
	public static extern uint StackFrames_size(HandleRef jarg1) { }

	// RVA: 0x2B774A8 Offset: 0x2B774A8 VA: 0x2B774A8
	public static extern IntPtr new_StackFrames__SWIG_0() { }

	// RVA: 0x2B7751C Offset: 0x2B7751C VA: 0x2B7751C
	public static extern IntPtr StackFrames_getitem(HandleRef jarg1, int jarg2) { }

	// RVA: 0x2B775AC Offset: 0x2B775AC VA: 0x2B775AC
	public static extern void delete_StackFrames(HandleRef jarg1) { }

	// RVA: 0x2B7762C Offset: 0x2B7762C VA: 0x2B7762C
	public static extern void FirebaseCrashlyticsFrame_library_set(HandleRef jarg1, string jarg2) { }

	// RVA: 0x2B776D0 Offset: 0x2B776D0 VA: 0x2B776D0
	public static extern void FirebaseCrashlyticsFrame_symbol_set(HandleRef jarg1, string jarg2) { }

	// RVA: 0x2B77774 Offset: 0x2B77774 VA: 0x2B77774
	public static extern void FirebaseCrashlyticsFrame_fileName_set(HandleRef jarg1, string jarg2) { }

	// RVA: 0x2B77818 Offset: 0x2B77818 VA: 0x2B77818
	public static extern void FirebaseCrashlyticsFrame_lineNumber_set(HandleRef jarg1, string jarg2) { }

	// RVA: 0x2B778BC Offset: 0x2B778BC VA: 0x2B778BC
	public static extern IntPtr new_FirebaseCrashlyticsFrame() { }

	// RVA: 0x2B77930 Offset: 0x2B77930 VA: 0x2B77930
	public static extern void delete_FirebaseCrashlyticsFrame(HandleRef jarg1) { }

	// RVA: 0x2B779B0 Offset: 0x2B779B0 VA: 0x2B779B0
	public static extern IntPtr FirebaseCrashlyticsInternal_GetInstance__SWIG_0(HandleRef jarg1, out int jarg2) { }

	// RVA: 0x2B77A40 Offset: 0x2B77A40 VA: 0x2B77A40
	public static extern void FirebaseCrashlyticsInternal_SetUserId(HandleRef jarg1, string jarg2) { }

	// RVA: 0x2B77AE4 Offset: 0x2B77AE4 VA: 0x2B77AE4
	public static extern void FirebaseCrashlyticsInternal_LogException(HandleRef jarg1, string jarg2, string jarg3, HandleRef jarg4) { }
}

// Namespace: 
