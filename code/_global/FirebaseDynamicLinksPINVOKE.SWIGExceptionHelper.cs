// namespace: (global)
// kind: class
// source: dump.cs lines 365169-365258

protected class FirebaseDynamicLinksPINVOKE.SWIGExceptionHelper // TypeDefIndex: 6428
{
	// Fields
	private static FirebaseDynamicLinksPINVOKE.SWIGExceptionHelper.ExceptionDelegate applicationDelegate; // 0x0
	private static FirebaseDynamicLinksPINVOKE.SWIGExceptionHelper.ExceptionDelegate arithmeticDelegate; // 0x8
	private static FirebaseDynamicLinksPINVOKE.SWIGExceptionHelper.ExceptionDelegate divideByZeroDelegate; // 0x10
	private static FirebaseDynamicLinksPINVOKE.SWIGExceptionHelper.ExceptionDelegate indexOutOfRangeDelegate; // 0x18
	private static FirebaseDynamicLinksPINVOKE.SWIGExceptionHelper.ExceptionDelegate invalidCastDelegate; // 0x20
	private static FirebaseDynamicLinksPINVOKE.SWIGExceptionHelper.ExceptionDelegate invalidOperationDelegate; // 0x28
	private static FirebaseDynamicLinksPINVOKE.SWIGExceptionHelper.ExceptionDelegate ioDelegate; // 0x30
	private static FirebaseDynamicLinksPINVOKE.SWIGExceptionHelper.ExceptionDelegate nullReferenceDelegate; // 0x38
	private static FirebaseDynamicLinksPINVOKE.SWIGExceptionHelper.ExceptionDelegate outOfMemoryDelegate; // 0x40
	private static FirebaseDynamicLinksPINVOKE.SWIGExceptionHelper.ExceptionDelegate overflowDelegate; // 0x48
	private static FirebaseDynamicLinksPINVOKE.SWIGExceptionHelper.ExceptionDelegate systemDelegate; // 0x50
	private static FirebaseDynamicLinksPINVOKE.SWIGExceptionHelper.ExceptionArgumentDelegate argumentDelegate; // 0x58
	private static FirebaseDynamicLinksPINVOKE.SWIGExceptionHelper.ExceptionArgumentDelegate argumentNullDelegate; // 0x60
	private static FirebaseDynamicLinksPINVOKE.SWIGExceptionHelper.ExceptionArgumentDelegate argumentOutOfRangeDelegate; // 0x68

	// Methods

	// RVA: 0x2B9F084 Offset: 0x2B9F084 VA: 0x2B9F084
	private static void .cctor() { }

	// RVA: 0x2B9E94C Offset: 0x2B9E94C VA: 0x2B9E94C
	public void .ctor() { }

	// RVA: 0x2B9F3A0 Offset: 0x2B9F3A0 VA: 0x2B9F3A0
	public static extern void SWIGRegisterExceptionCallbacks_FirebaseDynamicLinks(FirebaseDynamicLinksPINVOKE.SWIGExceptionHelper.ExceptionDelegate applicationDelegate, FirebaseDynamicLinksPINVOKE.SWIGExceptionHelper.ExceptionDelegate arithmeticDelegate, FirebaseDynamicLinksPINVOKE.SWIGExceptionHelper.ExceptionDelegate divideByZeroDelegate, FirebaseDynamicLinksPINVOKE.SWIGExceptionHelper.ExceptionDelegate indexOutOfRangeDelegate, FirebaseDynamicLinksPINVOKE.SWIGExceptionHelper.ExceptionDelegate invalidCastDelegate, FirebaseDynamicLinksPINVOKE.SWIGExceptionHelper.ExceptionDelegate invalidOperationDelegate, FirebaseDynamicLinksPINVOKE.SWIGExceptionHelper.ExceptionDelegate ioDelegate, FirebaseDynamicLinksPINVOKE.SWIGExceptionHelper.ExceptionDelegate nullReferenceDelegate, FirebaseDynamicLinksPINVOKE.SWIGExceptionHelper.ExceptionDelegate outOfMemoryDelegate, FirebaseDynamicLinksPINVOKE.SWIGExceptionHelper.ExceptionDelegate overflowDelegate, FirebaseDynamicLinksPINVOKE.SWIGExceptionHelper.ExceptionDelegate systemExceptionDelegate) { }

	// RVA: 0x2B9F514 Offset: 0x2B9F514 VA: 0x2B9F514
	public static extern void SWIGRegisterExceptionCallbacksArgument_FirebaseDynamicLinks(FirebaseDynamicLinksPINVOKE.SWIGExceptionHelper.ExceptionArgumentDelegate argumentDelegate, FirebaseDynamicLinksPINVOKE.SWIGExceptionHelper.ExceptionArgumentDelegate argumentNullDelegate, FirebaseDynamicLinksPINVOKE.SWIGExceptionHelper.ExceptionArgumentDelegate argumentOutOfRangeDelegate) { }

	[MonoPInvokeCallbackAttribute] // RVA: 0xE0F400 Offset: 0xE0F400 VA: 0xE0F400
	// RVA: 0x2B9E95C Offset: 0x2B9E95C VA: 0x2B9E95C
	private static void SetPendingApplicationException(string message) { }

	[MonoPInvokeCallbackAttribute] // RVA: 0xE0F464 Offset: 0xE0F464 VA: 0xE0F464
	// RVA: 0x2B9E9D8 Offset: 0x2B9E9D8 VA: 0x2B9E9D8
	private static void SetPendingArithmeticException(string message) { }

	[MonoPInvokeCallbackAttribute] // RVA: 0xE0F4C8 Offset: 0xE0F4C8 VA: 0xE0F4C8
	// RVA: 0x2B9EA54 Offset: 0x2B9EA54 VA: 0x2B9EA54
	private static void SetPendingDivideByZeroException(string message) { }

	[MonoPInvokeCallbackAttribute] // RVA: 0xE0F52C Offset: 0xE0F52C VA: 0xE0F52C
	// RVA: 0x2B9EAD0 Offset: 0x2B9EAD0 VA: 0x2B9EAD0
	private static void SetPendingIndexOutOfRangeException(string message) { }

	[MonoPInvokeCallbackAttribute] // RVA: 0xE0F590 Offset: 0xE0F590 VA: 0xE0F590
	// RVA: 0x2B9EB4C Offset: 0x2B9EB4C VA: 0x2B9EB4C
	private static void SetPendingInvalidCastException(string message) { }

	[MonoPInvokeCallbackAttribute] // RVA: 0xE0F5F4 Offset: 0xE0F5F4 VA: 0xE0F5F4
	// RVA: 0x2B9EBC8 Offset: 0x2B9EBC8 VA: 0x2B9EBC8
	private static void SetPendingInvalidOperationException(string message) { }

	[MonoPInvokeCallbackAttribute] // RVA: 0xE0F658 Offset: 0xE0F658 VA: 0xE0F658
	// RVA: 0x2B9EC44 Offset: 0x2B9EC44 VA: 0x2B9EC44
	private static void SetPendingIOException(string message) { }

	[MonoPInvokeCallbackAttribute] // RVA: 0xE0F6BC Offset: 0xE0F6BC VA: 0xE0F6BC
	// RVA: 0x2B9ECC0 Offset: 0x2B9ECC0 VA: 0x2B9ECC0
	private static void SetPendingNullReferenceException(string message) { }

	[MonoPInvokeCallbackAttribute] // RVA: 0xE0F720 Offset: 0xE0F720 VA: 0xE0F720
	// RVA: 0x2B9ED3C Offset: 0x2B9ED3C VA: 0x2B9ED3C
	private static void SetPendingOutOfMemoryException(string message) { }

	[MonoPInvokeCallbackAttribute] // RVA: 0xE0F784 Offset: 0xE0F784 VA: 0xE0F784
	// RVA: 0x2B9EDB8 Offset: 0x2B9EDB8 VA: 0x2B9EDB8
	private static void SetPendingOverflowException(string message) { }

	[MonoPInvokeCallbackAttribute] // RVA: 0xE0F7E8 Offset: 0xE0F7E8 VA: 0xE0F7E8
	// RVA: 0x2B9EE34 Offset: 0x2B9EE34 VA: 0x2B9EE34
	private static void SetPendingSystemException(string message) { }

	[MonoPInvokeCallbackAttribute] // RVA: 0xE0F84C Offset: 0xE0F84C VA: 0xE0F84C
	// RVA: 0x2B9EEB0 Offset: 0x2B9EEB0 VA: 0x2B9EEB0
	private static void SetPendingArgumentException(string message, string paramName) { }

	[MonoPInvokeCallbackAttribute] // RVA: 0xE0F8B0 Offset: 0xE0F8B0 VA: 0xE0F8B0
	// RVA: 0x2B9EF34 Offset: 0x2B9EF34 VA: 0x2B9EF34
	private static void SetPendingArgumentNullException(string message, string paramName) { }

	[MonoPInvokeCallbackAttribute] // RVA: 0xE0F914 Offset: 0xE0F914 VA: 0xE0F914
	// RVA: 0x2B9EFDC Offset: 0x2B9EFDC VA: 0x2B9EFDC
	private static void SetPendingArgumentOutOfRangeException(string message, string paramName) { }
}

// Namespace: 
