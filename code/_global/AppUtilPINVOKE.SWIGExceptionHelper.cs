// namespace: (global)
// kind: class
// source: dump.cs lines 338754-338843

protected class AppUtilPINVOKE.SWIGExceptionHelper // TypeDefIndex: 5658
{
	// Fields
	private static AppUtilPINVOKE.SWIGExceptionHelper.ExceptionDelegate applicationDelegate; // 0x0
	private static AppUtilPINVOKE.SWIGExceptionHelper.ExceptionDelegate arithmeticDelegate; // 0x8
	private static AppUtilPINVOKE.SWIGExceptionHelper.ExceptionDelegate divideByZeroDelegate; // 0x10
	private static AppUtilPINVOKE.SWIGExceptionHelper.ExceptionDelegate indexOutOfRangeDelegate; // 0x18
	private static AppUtilPINVOKE.SWIGExceptionHelper.ExceptionDelegate invalidCastDelegate; // 0x20
	private static AppUtilPINVOKE.SWIGExceptionHelper.ExceptionDelegate invalidOperationDelegate; // 0x28
	private static AppUtilPINVOKE.SWIGExceptionHelper.ExceptionDelegate ioDelegate; // 0x30
	private static AppUtilPINVOKE.SWIGExceptionHelper.ExceptionDelegate nullReferenceDelegate; // 0x38
	private static AppUtilPINVOKE.SWIGExceptionHelper.ExceptionDelegate outOfMemoryDelegate; // 0x40
	private static AppUtilPINVOKE.SWIGExceptionHelper.ExceptionDelegate overflowDelegate; // 0x48
	private static AppUtilPINVOKE.SWIGExceptionHelper.ExceptionDelegate systemDelegate; // 0x50
	private static AppUtilPINVOKE.SWIGExceptionHelper.ExceptionArgumentDelegate argumentDelegate; // 0x58
	private static AppUtilPINVOKE.SWIGExceptionHelper.ExceptionArgumentDelegate argumentNullDelegate; // 0x60
	private static AppUtilPINVOKE.SWIGExceptionHelper.ExceptionArgumentDelegate argumentOutOfRangeDelegate; // 0x68

	// Methods

	// RVA: 0x281FD98 Offset: 0x281FD98 VA: 0x281FD98
	private static void .cctor() { }

	// RVA: 0x281C6BC Offset: 0x281C6BC VA: 0x281C6BC
	public void .ctor() { }

	// RVA: 0x28200B4 Offset: 0x28200B4 VA: 0x28200B4
	public static extern void SWIGRegisterExceptionCallbacks_AppUtil(AppUtilPINVOKE.SWIGExceptionHelper.ExceptionDelegate applicationDelegate, AppUtilPINVOKE.SWIGExceptionHelper.ExceptionDelegate arithmeticDelegate, AppUtilPINVOKE.SWIGExceptionHelper.ExceptionDelegate divideByZeroDelegate, AppUtilPINVOKE.SWIGExceptionHelper.ExceptionDelegate indexOutOfRangeDelegate, AppUtilPINVOKE.SWIGExceptionHelper.ExceptionDelegate invalidCastDelegate, AppUtilPINVOKE.SWIGExceptionHelper.ExceptionDelegate invalidOperationDelegate, AppUtilPINVOKE.SWIGExceptionHelper.ExceptionDelegate ioDelegate, AppUtilPINVOKE.SWIGExceptionHelper.ExceptionDelegate nullReferenceDelegate, AppUtilPINVOKE.SWIGExceptionHelper.ExceptionDelegate outOfMemoryDelegate, AppUtilPINVOKE.SWIGExceptionHelper.ExceptionDelegate overflowDelegate, AppUtilPINVOKE.SWIGExceptionHelper.ExceptionDelegate systemExceptionDelegate) { }

	// RVA: 0x2820228 Offset: 0x2820228 VA: 0x2820228
	public static extern void SWIGRegisterExceptionCallbacksArgument_AppUtil(AppUtilPINVOKE.SWIGExceptionHelper.ExceptionArgumentDelegate argumentDelegate, AppUtilPINVOKE.SWIGExceptionHelper.ExceptionArgumentDelegate argumentNullDelegate, AppUtilPINVOKE.SWIGExceptionHelper.ExceptionArgumentDelegate argumentOutOfRangeDelegate) { }

	[MonoPInvokeCallbackAttribute] // RVA: 0xDFCB24 Offset: 0xDFCB24 VA: 0xDFCB24
	// RVA: 0x281F670 Offset: 0x281F670 VA: 0x281F670
	private static void SetPendingApplicationException(string message) { }

	[MonoPInvokeCallbackAttribute] // RVA: 0xDFCB88 Offset: 0xDFCB88 VA: 0xDFCB88
	// RVA: 0x281F6EC Offset: 0x281F6EC VA: 0x281F6EC
	private static void SetPendingArithmeticException(string message) { }

	[MonoPInvokeCallbackAttribute] // RVA: 0xDFCBEC Offset: 0xDFCBEC VA: 0xDFCBEC
	// RVA: 0x281F768 Offset: 0x281F768 VA: 0x281F768
	private static void SetPendingDivideByZeroException(string message) { }

	[MonoPInvokeCallbackAttribute] // RVA: 0xDFCC50 Offset: 0xDFCC50 VA: 0xDFCC50
	// RVA: 0x281F7E4 Offset: 0x281F7E4 VA: 0x281F7E4
	private static void SetPendingIndexOutOfRangeException(string message) { }

	[MonoPInvokeCallbackAttribute] // RVA: 0xDFCCB4 Offset: 0xDFCCB4 VA: 0xDFCCB4
	// RVA: 0x281F860 Offset: 0x281F860 VA: 0x281F860
	private static void SetPendingInvalidCastException(string message) { }

	[MonoPInvokeCallbackAttribute] // RVA: 0xDFCD18 Offset: 0xDFCD18 VA: 0xDFCD18
	// RVA: 0x281F8DC Offset: 0x281F8DC VA: 0x281F8DC
	private static void SetPendingInvalidOperationException(string message) { }

	[MonoPInvokeCallbackAttribute] // RVA: 0xDFCD7C Offset: 0xDFCD7C VA: 0xDFCD7C
	// RVA: 0x281F958 Offset: 0x281F958 VA: 0x281F958
	private static void SetPendingIOException(string message) { }

	[MonoPInvokeCallbackAttribute] // RVA: 0xDFCDE0 Offset: 0xDFCDE0 VA: 0xDFCDE0
	// RVA: 0x281F9D4 Offset: 0x281F9D4 VA: 0x281F9D4
	private static void SetPendingNullReferenceException(string message) { }

	[MonoPInvokeCallbackAttribute] // RVA: 0xDFCE44 Offset: 0xDFCE44 VA: 0xDFCE44
	// RVA: 0x281FA50 Offset: 0x281FA50 VA: 0x281FA50
	private static void SetPendingOutOfMemoryException(string message) { }

	[MonoPInvokeCallbackAttribute] // RVA: 0xDFCEA8 Offset: 0xDFCEA8 VA: 0xDFCEA8
	// RVA: 0x281FACC Offset: 0x281FACC VA: 0x281FACC
	private static void SetPendingOverflowException(string message) { }

	[MonoPInvokeCallbackAttribute] // RVA: 0xDFCF0C Offset: 0xDFCF0C VA: 0xDFCF0C
	// RVA: 0x281FB48 Offset: 0x281FB48 VA: 0x281FB48
	private static void SetPendingSystemException(string message) { }

	[MonoPInvokeCallbackAttribute] // RVA: 0xDFCF70 Offset: 0xDFCF70 VA: 0xDFCF70
	// RVA: 0x281FBC4 Offset: 0x281FBC4 VA: 0x281FBC4
	private static void SetPendingArgumentException(string message, string paramName) { }

	[MonoPInvokeCallbackAttribute] // RVA: 0xDFCFD4 Offset: 0xDFCFD4 VA: 0xDFCFD4
	// RVA: 0x281FC48 Offset: 0x281FC48 VA: 0x281FC48
	private static void SetPendingArgumentNullException(string message, string paramName) { }

	[MonoPInvokeCallbackAttribute] // RVA: 0xDFD038 Offset: 0xDFD038 VA: 0xDFD038
	// RVA: 0x281FCF0 Offset: 0x281FCF0 VA: 0x281FCF0
	private static void SetPendingArgumentOutOfRangeException(string message, string paramName) { }
}

// Namespace: 
