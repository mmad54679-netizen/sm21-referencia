// namespace: (global)
// kind: class
// source: dump.cs lines 365673-365762

protected class FirebaseMessagingPINVOKE.SWIGExceptionHelper // TypeDefIndex: 6446
{
	// Fields
	private static FirebaseMessagingPINVOKE.SWIGExceptionHelper.ExceptionDelegate applicationDelegate; // 0x0
	private static FirebaseMessagingPINVOKE.SWIGExceptionHelper.ExceptionDelegate arithmeticDelegate; // 0x8
	private static FirebaseMessagingPINVOKE.SWIGExceptionHelper.ExceptionDelegate divideByZeroDelegate; // 0x10
	private static FirebaseMessagingPINVOKE.SWIGExceptionHelper.ExceptionDelegate indexOutOfRangeDelegate; // 0x18
	private static FirebaseMessagingPINVOKE.SWIGExceptionHelper.ExceptionDelegate invalidCastDelegate; // 0x20
	private static FirebaseMessagingPINVOKE.SWIGExceptionHelper.ExceptionDelegate invalidOperationDelegate; // 0x28
	private static FirebaseMessagingPINVOKE.SWIGExceptionHelper.ExceptionDelegate ioDelegate; // 0x30
	private static FirebaseMessagingPINVOKE.SWIGExceptionHelper.ExceptionDelegate nullReferenceDelegate; // 0x38
	private static FirebaseMessagingPINVOKE.SWIGExceptionHelper.ExceptionDelegate outOfMemoryDelegate; // 0x40
	private static FirebaseMessagingPINVOKE.SWIGExceptionHelper.ExceptionDelegate overflowDelegate; // 0x48
	private static FirebaseMessagingPINVOKE.SWIGExceptionHelper.ExceptionDelegate systemDelegate; // 0x50
	private static FirebaseMessagingPINVOKE.SWIGExceptionHelper.ExceptionArgumentDelegate argumentDelegate; // 0x58
	private static FirebaseMessagingPINVOKE.SWIGExceptionHelper.ExceptionArgumentDelegate argumentNullDelegate; // 0x60
	private static FirebaseMessagingPINVOKE.SWIGExceptionHelper.ExceptionArgumentDelegate argumentOutOfRangeDelegate; // 0x68

	// Methods

	// RVA: 0x2B8D9E0 Offset: 0x2B8D9E0 VA: 0x2B8D9E0
	private static void .cctor() { }

	// RVA: 0x2B8CFC8 Offset: 0x2B8CFC8 VA: 0x2B8CFC8
	public void .ctor() { }

	// RVA: 0x2B8DCFC Offset: 0x2B8DCFC VA: 0x2B8DCFC
	public static extern void SWIGRegisterExceptionCallbacks_FirebaseMessaging(FirebaseMessagingPINVOKE.SWIGExceptionHelper.ExceptionDelegate applicationDelegate, FirebaseMessagingPINVOKE.SWIGExceptionHelper.ExceptionDelegate arithmeticDelegate, FirebaseMessagingPINVOKE.SWIGExceptionHelper.ExceptionDelegate divideByZeroDelegate, FirebaseMessagingPINVOKE.SWIGExceptionHelper.ExceptionDelegate indexOutOfRangeDelegate, FirebaseMessagingPINVOKE.SWIGExceptionHelper.ExceptionDelegate invalidCastDelegate, FirebaseMessagingPINVOKE.SWIGExceptionHelper.ExceptionDelegate invalidOperationDelegate, FirebaseMessagingPINVOKE.SWIGExceptionHelper.ExceptionDelegate ioDelegate, FirebaseMessagingPINVOKE.SWIGExceptionHelper.ExceptionDelegate nullReferenceDelegate, FirebaseMessagingPINVOKE.SWIGExceptionHelper.ExceptionDelegate outOfMemoryDelegate, FirebaseMessagingPINVOKE.SWIGExceptionHelper.ExceptionDelegate overflowDelegate, FirebaseMessagingPINVOKE.SWIGExceptionHelper.ExceptionDelegate systemExceptionDelegate) { }

	// RVA: 0x2B8DE70 Offset: 0x2B8DE70 VA: 0x2B8DE70
	public static extern void SWIGRegisterExceptionCallbacksArgument_FirebaseMessaging(FirebaseMessagingPINVOKE.SWIGExceptionHelper.ExceptionArgumentDelegate argumentDelegate, FirebaseMessagingPINVOKE.SWIGExceptionHelper.ExceptionArgumentDelegate argumentNullDelegate, FirebaseMessagingPINVOKE.SWIGExceptionHelper.ExceptionArgumentDelegate argumentOutOfRangeDelegate) { }

	[MonoPInvokeCallbackAttribute] // RVA: 0xE0FCF4 Offset: 0xE0FCF4 VA: 0xE0FCF4
	// RVA: 0x2B8D2B8 Offset: 0x2B8D2B8 VA: 0x2B8D2B8
	private static void SetPendingApplicationException(string message) { }

	[MonoPInvokeCallbackAttribute] // RVA: 0xE0FD58 Offset: 0xE0FD58 VA: 0xE0FD58
	// RVA: 0x2B8D334 Offset: 0x2B8D334 VA: 0x2B8D334
	private static void SetPendingArithmeticException(string message) { }

	[MonoPInvokeCallbackAttribute] // RVA: 0xE0FDBC Offset: 0xE0FDBC VA: 0xE0FDBC
	// RVA: 0x2B8D3B0 Offset: 0x2B8D3B0 VA: 0x2B8D3B0
	private static void SetPendingDivideByZeroException(string message) { }

	[MonoPInvokeCallbackAttribute] // RVA: 0xE0FE20 Offset: 0xE0FE20 VA: 0xE0FE20
	// RVA: 0x2B8D42C Offset: 0x2B8D42C VA: 0x2B8D42C
	private static void SetPendingIndexOutOfRangeException(string message) { }

	[MonoPInvokeCallbackAttribute] // RVA: 0xE0FE84 Offset: 0xE0FE84 VA: 0xE0FE84
	// RVA: 0x2B8D4A8 Offset: 0x2B8D4A8 VA: 0x2B8D4A8
	private static void SetPendingInvalidCastException(string message) { }

	[MonoPInvokeCallbackAttribute] // RVA: 0xE0FEE8 Offset: 0xE0FEE8 VA: 0xE0FEE8
	// RVA: 0x2B8D524 Offset: 0x2B8D524 VA: 0x2B8D524
	private static void SetPendingInvalidOperationException(string message) { }

	[MonoPInvokeCallbackAttribute] // RVA: 0xE0FF4C Offset: 0xE0FF4C VA: 0xE0FF4C
	// RVA: 0x2B8D5A0 Offset: 0x2B8D5A0 VA: 0x2B8D5A0
	private static void SetPendingIOException(string message) { }

	[MonoPInvokeCallbackAttribute] // RVA: 0xE0FFB0 Offset: 0xE0FFB0 VA: 0xE0FFB0
	// RVA: 0x2B8D61C Offset: 0x2B8D61C VA: 0x2B8D61C
	private static void SetPendingNullReferenceException(string message) { }

	[MonoPInvokeCallbackAttribute] // RVA: 0xE10014 Offset: 0xE10014 VA: 0xE10014
	// RVA: 0x2B8D698 Offset: 0x2B8D698 VA: 0x2B8D698
	private static void SetPendingOutOfMemoryException(string message) { }

	[MonoPInvokeCallbackAttribute] // RVA: 0xE10078 Offset: 0xE10078 VA: 0xE10078
	// RVA: 0x2B8D714 Offset: 0x2B8D714 VA: 0x2B8D714
	private static void SetPendingOverflowException(string message) { }

	[MonoPInvokeCallbackAttribute] // RVA: 0xE100DC Offset: 0xE100DC VA: 0xE100DC
	// RVA: 0x2B8D790 Offset: 0x2B8D790 VA: 0x2B8D790
	private static void SetPendingSystemException(string message) { }

	[MonoPInvokeCallbackAttribute] // RVA: 0xE10140 Offset: 0xE10140 VA: 0xE10140
	// RVA: 0x2B8D80C Offset: 0x2B8D80C VA: 0x2B8D80C
	private static void SetPendingArgumentException(string message, string paramName) { }

	[MonoPInvokeCallbackAttribute] // RVA: 0xE101A4 Offset: 0xE101A4 VA: 0xE101A4
	// RVA: 0x2B8D890 Offset: 0x2B8D890 VA: 0x2B8D890
	private static void SetPendingArgumentNullException(string message, string paramName) { }

	[MonoPInvokeCallbackAttribute] // RVA: 0xE10208 Offset: 0xE10208 VA: 0xE10208
	// RVA: 0x2B8D938 Offset: 0x2B8D938 VA: 0x2B8D938
	private static void SetPendingArgumentOutOfRangeException(string message, string paramName) { }
}

// Namespace: 
