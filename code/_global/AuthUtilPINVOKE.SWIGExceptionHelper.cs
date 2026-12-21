// namespace: (global)
// kind: class
// source: dump.cs lines 362236-362325

protected class AuthUtilPINVOKE.SWIGExceptionHelper // TypeDefIndex: 6324
{
	// Fields
	private static AuthUtilPINVOKE.SWIGExceptionHelper.ExceptionDelegate applicationDelegate; // 0x0
	private static AuthUtilPINVOKE.SWIGExceptionHelper.ExceptionDelegate arithmeticDelegate; // 0x8
	private static AuthUtilPINVOKE.SWIGExceptionHelper.ExceptionDelegate divideByZeroDelegate; // 0x10
	private static AuthUtilPINVOKE.SWIGExceptionHelper.ExceptionDelegate indexOutOfRangeDelegate; // 0x18
	private static AuthUtilPINVOKE.SWIGExceptionHelper.ExceptionDelegate invalidCastDelegate; // 0x20
	private static AuthUtilPINVOKE.SWIGExceptionHelper.ExceptionDelegate invalidOperationDelegate; // 0x28
	private static AuthUtilPINVOKE.SWIGExceptionHelper.ExceptionDelegate ioDelegate; // 0x30
	private static AuthUtilPINVOKE.SWIGExceptionHelper.ExceptionDelegate nullReferenceDelegate; // 0x38
	private static AuthUtilPINVOKE.SWIGExceptionHelper.ExceptionDelegate outOfMemoryDelegate; // 0x40
	private static AuthUtilPINVOKE.SWIGExceptionHelper.ExceptionDelegate overflowDelegate; // 0x48
	private static AuthUtilPINVOKE.SWIGExceptionHelper.ExceptionDelegate systemDelegate; // 0x50
	private static AuthUtilPINVOKE.SWIGExceptionHelper.ExceptionArgumentDelegate argumentDelegate; // 0x58
	private static AuthUtilPINVOKE.SWIGExceptionHelper.ExceptionArgumentDelegate argumentNullDelegate; // 0x60
	private static AuthUtilPINVOKE.SWIGExceptionHelper.ExceptionArgumentDelegate argumentOutOfRangeDelegate; // 0x68

	// Methods

	// RVA: 0x2552940 Offset: 0x2552940 VA: 0x2552940
	private static void .cctor() { }

	// RVA: 0x254E4D4 Offset: 0x254E4D4 VA: 0x254E4D4
	public void .ctor() { }

	// RVA: 0x2552C5C Offset: 0x2552C5C VA: 0x2552C5C
	public static extern void SWIGRegisterExceptionCallbacks_AuthUtil(AuthUtilPINVOKE.SWIGExceptionHelper.ExceptionDelegate applicationDelegate, AuthUtilPINVOKE.SWIGExceptionHelper.ExceptionDelegate arithmeticDelegate, AuthUtilPINVOKE.SWIGExceptionHelper.ExceptionDelegate divideByZeroDelegate, AuthUtilPINVOKE.SWIGExceptionHelper.ExceptionDelegate indexOutOfRangeDelegate, AuthUtilPINVOKE.SWIGExceptionHelper.ExceptionDelegate invalidCastDelegate, AuthUtilPINVOKE.SWIGExceptionHelper.ExceptionDelegate invalidOperationDelegate, AuthUtilPINVOKE.SWIGExceptionHelper.ExceptionDelegate ioDelegate, AuthUtilPINVOKE.SWIGExceptionHelper.ExceptionDelegate nullReferenceDelegate, AuthUtilPINVOKE.SWIGExceptionHelper.ExceptionDelegate outOfMemoryDelegate, AuthUtilPINVOKE.SWIGExceptionHelper.ExceptionDelegate overflowDelegate, AuthUtilPINVOKE.SWIGExceptionHelper.ExceptionDelegate systemExceptionDelegate) { }

	// RVA: 0x2552DD0 Offset: 0x2552DD0 VA: 0x2552DD0
	public static extern void SWIGRegisterExceptionCallbacksArgument_AuthUtil(AuthUtilPINVOKE.SWIGExceptionHelper.ExceptionArgumentDelegate argumentDelegate, AuthUtilPINVOKE.SWIGExceptionHelper.ExceptionArgumentDelegate argumentNullDelegate, AuthUtilPINVOKE.SWIGExceptionHelper.ExceptionArgumentDelegate argumentOutOfRangeDelegate) { }

	[MonoPInvokeCallbackAttribute] // RVA: 0xE0DE04 Offset: 0xE0DE04 VA: 0xE0DE04
	// RVA: 0x2552218 Offset: 0x2552218 VA: 0x2552218
	private static void SetPendingApplicationException(string message) { }

	[MonoPInvokeCallbackAttribute] // RVA: 0xE0DE68 Offset: 0xE0DE68 VA: 0xE0DE68
	// RVA: 0x2552294 Offset: 0x2552294 VA: 0x2552294
	private static void SetPendingArithmeticException(string message) { }

	[MonoPInvokeCallbackAttribute] // RVA: 0xE0DECC Offset: 0xE0DECC VA: 0xE0DECC
	// RVA: 0x2552310 Offset: 0x2552310 VA: 0x2552310
	private static void SetPendingDivideByZeroException(string message) { }

	[MonoPInvokeCallbackAttribute] // RVA: 0xE0DF30 Offset: 0xE0DF30 VA: 0xE0DF30
	// RVA: 0x255238C Offset: 0x255238C VA: 0x255238C
	private static void SetPendingIndexOutOfRangeException(string message) { }

	[MonoPInvokeCallbackAttribute] // RVA: 0xE0DF94 Offset: 0xE0DF94 VA: 0xE0DF94
	// RVA: 0x2552408 Offset: 0x2552408 VA: 0x2552408
	private static void SetPendingInvalidCastException(string message) { }

	[MonoPInvokeCallbackAttribute] // RVA: 0xE0DFF8 Offset: 0xE0DFF8 VA: 0xE0DFF8
	// RVA: 0x2552484 Offset: 0x2552484 VA: 0x2552484
	private static void SetPendingInvalidOperationException(string message) { }

	[MonoPInvokeCallbackAttribute] // RVA: 0xE0E05C Offset: 0xE0E05C VA: 0xE0E05C
	// RVA: 0x2552500 Offset: 0x2552500 VA: 0x2552500
	private static void SetPendingIOException(string message) { }

	[MonoPInvokeCallbackAttribute] // RVA: 0xE0E0C0 Offset: 0xE0E0C0 VA: 0xE0E0C0
	// RVA: 0x255257C Offset: 0x255257C VA: 0x255257C
	private static void SetPendingNullReferenceException(string message) { }

	[MonoPInvokeCallbackAttribute] // RVA: 0xE0E124 Offset: 0xE0E124 VA: 0xE0E124
	// RVA: 0x25525F8 Offset: 0x25525F8 VA: 0x25525F8
	private static void SetPendingOutOfMemoryException(string message) { }

	[MonoPInvokeCallbackAttribute] // RVA: 0xE0E188 Offset: 0xE0E188 VA: 0xE0E188
	// RVA: 0x2552674 Offset: 0x2552674 VA: 0x2552674
	private static void SetPendingOverflowException(string message) { }

	[MonoPInvokeCallbackAttribute] // RVA: 0xE0E1EC Offset: 0xE0E1EC VA: 0xE0E1EC
	// RVA: 0x25526F0 Offset: 0x25526F0 VA: 0x25526F0
	private static void SetPendingSystemException(string message) { }

	[MonoPInvokeCallbackAttribute] // RVA: 0xE0E250 Offset: 0xE0E250 VA: 0xE0E250
	// RVA: 0x255276C Offset: 0x255276C VA: 0x255276C
	private static void SetPendingArgumentException(string message, string paramName) { }

	[MonoPInvokeCallbackAttribute] // RVA: 0xE0E2B4 Offset: 0xE0E2B4 VA: 0xE0E2B4
	// RVA: 0x25527F0 Offset: 0x25527F0 VA: 0x25527F0
	private static void SetPendingArgumentNullException(string message, string paramName) { }

	[MonoPInvokeCallbackAttribute] // RVA: 0xE0E318 Offset: 0xE0E318 VA: 0xE0E318
	// RVA: 0x2552898 Offset: 0x2552898 VA: 0x2552898
	private static void SetPendingArgumentOutOfRangeException(string message, string paramName) { }
}

// Namespace: 
