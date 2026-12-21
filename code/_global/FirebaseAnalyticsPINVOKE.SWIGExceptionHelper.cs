// namespace: (global)
// kind: class
// source: dump.cs lines 361657-361746

protected class FirebaseAnalyticsPINVOKE.SWIGExceptionHelper // TypeDefIndex: 6315
{
	// Fields
	private static FirebaseAnalyticsPINVOKE.SWIGExceptionHelper.ExceptionDelegate applicationDelegate; // 0x0
	private static FirebaseAnalyticsPINVOKE.SWIGExceptionHelper.ExceptionDelegate arithmeticDelegate; // 0x8
	private static FirebaseAnalyticsPINVOKE.SWIGExceptionHelper.ExceptionDelegate divideByZeroDelegate; // 0x10
	private static FirebaseAnalyticsPINVOKE.SWIGExceptionHelper.ExceptionDelegate indexOutOfRangeDelegate; // 0x18
	private static FirebaseAnalyticsPINVOKE.SWIGExceptionHelper.ExceptionDelegate invalidCastDelegate; // 0x20
	private static FirebaseAnalyticsPINVOKE.SWIGExceptionHelper.ExceptionDelegate invalidOperationDelegate; // 0x28
	private static FirebaseAnalyticsPINVOKE.SWIGExceptionHelper.ExceptionDelegate ioDelegate; // 0x30
	private static FirebaseAnalyticsPINVOKE.SWIGExceptionHelper.ExceptionDelegate nullReferenceDelegate; // 0x38
	private static FirebaseAnalyticsPINVOKE.SWIGExceptionHelper.ExceptionDelegate outOfMemoryDelegate; // 0x40
	private static FirebaseAnalyticsPINVOKE.SWIGExceptionHelper.ExceptionDelegate overflowDelegate; // 0x48
	private static FirebaseAnalyticsPINVOKE.SWIGExceptionHelper.ExceptionDelegate systemDelegate; // 0x50
	private static FirebaseAnalyticsPINVOKE.SWIGExceptionHelper.ExceptionArgumentDelegate argumentDelegate; // 0x58
	private static FirebaseAnalyticsPINVOKE.SWIGExceptionHelper.ExceptionArgumentDelegate argumentNullDelegate; // 0x60
	private static FirebaseAnalyticsPINVOKE.SWIGExceptionHelper.ExceptionArgumentDelegate argumentOutOfRangeDelegate; // 0x68

	// Methods

	// RVA: 0x2BB5DA4 Offset: 0x2BB5DA4 VA: 0x2BB5DA4
	private static void .cctor() { }

	// RVA: 0x2BB552C Offset: 0x2BB552C VA: 0x2BB552C
	public void .ctor() { }

	// RVA: 0x2BB60C0 Offset: 0x2BB60C0 VA: 0x2BB60C0
	public static extern void SWIGRegisterExceptionCallbacks_FirebaseAnalytics(FirebaseAnalyticsPINVOKE.SWIGExceptionHelper.ExceptionDelegate applicationDelegate, FirebaseAnalyticsPINVOKE.SWIGExceptionHelper.ExceptionDelegate arithmeticDelegate, FirebaseAnalyticsPINVOKE.SWIGExceptionHelper.ExceptionDelegate divideByZeroDelegate, FirebaseAnalyticsPINVOKE.SWIGExceptionHelper.ExceptionDelegate indexOutOfRangeDelegate, FirebaseAnalyticsPINVOKE.SWIGExceptionHelper.ExceptionDelegate invalidCastDelegate, FirebaseAnalyticsPINVOKE.SWIGExceptionHelper.ExceptionDelegate invalidOperationDelegate, FirebaseAnalyticsPINVOKE.SWIGExceptionHelper.ExceptionDelegate ioDelegate, FirebaseAnalyticsPINVOKE.SWIGExceptionHelper.ExceptionDelegate nullReferenceDelegate, FirebaseAnalyticsPINVOKE.SWIGExceptionHelper.ExceptionDelegate outOfMemoryDelegate, FirebaseAnalyticsPINVOKE.SWIGExceptionHelper.ExceptionDelegate overflowDelegate, FirebaseAnalyticsPINVOKE.SWIGExceptionHelper.ExceptionDelegate systemExceptionDelegate) { }

	// RVA: 0x2BB6234 Offset: 0x2BB6234 VA: 0x2BB6234
	public static extern void SWIGRegisterExceptionCallbacksArgument_FirebaseAnalytics(FirebaseAnalyticsPINVOKE.SWIGExceptionHelper.ExceptionArgumentDelegate argumentDelegate, FirebaseAnalyticsPINVOKE.SWIGExceptionHelper.ExceptionArgumentDelegate argumentNullDelegate, FirebaseAnalyticsPINVOKE.SWIGExceptionHelper.ExceptionArgumentDelegate argumentOutOfRangeDelegate) { }

	[MonoPInvokeCallbackAttribute] // RVA: 0xE0D480 Offset: 0xE0D480 VA: 0xE0D480
	// RVA: 0x2BB567C Offset: 0x2BB567C VA: 0x2BB567C
	private static void SetPendingApplicationException(string message) { }

	[MonoPInvokeCallbackAttribute] // RVA: 0xE0D4E4 Offset: 0xE0D4E4 VA: 0xE0D4E4
	// RVA: 0x2BB56F8 Offset: 0x2BB56F8 VA: 0x2BB56F8
	private static void SetPendingArithmeticException(string message) { }

	[MonoPInvokeCallbackAttribute] // RVA: 0xE0D548 Offset: 0xE0D548 VA: 0xE0D548
	// RVA: 0x2BB5774 Offset: 0x2BB5774 VA: 0x2BB5774
	private static void SetPendingDivideByZeroException(string message) { }

	[MonoPInvokeCallbackAttribute] // RVA: 0xE0D5AC Offset: 0xE0D5AC VA: 0xE0D5AC
	// RVA: 0x2BB57F0 Offset: 0x2BB57F0 VA: 0x2BB57F0
	private static void SetPendingIndexOutOfRangeException(string message) { }

	[MonoPInvokeCallbackAttribute] // RVA: 0xE0D610 Offset: 0xE0D610 VA: 0xE0D610
	// RVA: 0x2BB586C Offset: 0x2BB586C VA: 0x2BB586C
	private static void SetPendingInvalidCastException(string message) { }

	[MonoPInvokeCallbackAttribute] // RVA: 0xE0D674 Offset: 0xE0D674 VA: 0xE0D674
	// RVA: 0x2BB58E8 Offset: 0x2BB58E8 VA: 0x2BB58E8
	private static void SetPendingInvalidOperationException(string message) { }

	[MonoPInvokeCallbackAttribute] // RVA: 0xE0D6D8 Offset: 0xE0D6D8 VA: 0xE0D6D8
	// RVA: 0x2BB5964 Offset: 0x2BB5964 VA: 0x2BB5964
	private static void SetPendingIOException(string message) { }

	[MonoPInvokeCallbackAttribute] // RVA: 0xE0D73C Offset: 0xE0D73C VA: 0xE0D73C
	// RVA: 0x2BB59E0 Offset: 0x2BB59E0 VA: 0x2BB59E0
	private static void SetPendingNullReferenceException(string message) { }

	[MonoPInvokeCallbackAttribute] // RVA: 0xE0D7A0 Offset: 0xE0D7A0 VA: 0xE0D7A0
	// RVA: 0x2BB5A5C Offset: 0x2BB5A5C VA: 0x2BB5A5C
	private static void SetPendingOutOfMemoryException(string message) { }

	[MonoPInvokeCallbackAttribute] // RVA: 0xE0D804 Offset: 0xE0D804 VA: 0xE0D804
	// RVA: 0x2BB5AD8 Offset: 0x2BB5AD8 VA: 0x2BB5AD8
	private static void SetPendingOverflowException(string message) { }

	[MonoPInvokeCallbackAttribute] // RVA: 0xE0D868 Offset: 0xE0D868 VA: 0xE0D868
	// RVA: 0x2BB5B54 Offset: 0x2BB5B54 VA: 0x2BB5B54
	private static void SetPendingSystemException(string message) { }

	[MonoPInvokeCallbackAttribute] // RVA: 0xE0D8CC Offset: 0xE0D8CC VA: 0xE0D8CC
	// RVA: 0x2BB5BD0 Offset: 0x2BB5BD0 VA: 0x2BB5BD0
	private static void SetPendingArgumentException(string message, string paramName) { }

	[MonoPInvokeCallbackAttribute] // RVA: 0xE0D930 Offset: 0xE0D930 VA: 0xE0D930
	// RVA: 0x2BB5C54 Offset: 0x2BB5C54 VA: 0x2BB5C54
	private static void SetPendingArgumentNullException(string message, string paramName) { }

	[MonoPInvokeCallbackAttribute] // RVA: 0xE0D994 Offset: 0xE0D994 VA: 0xE0D994
	// RVA: 0x2BB5CFC Offset: 0x2BB5CFC VA: 0x2BB5CFC
	private static void SetPendingArgumentOutOfRangeException(string message, string paramName) { }
}

// Namespace: 
