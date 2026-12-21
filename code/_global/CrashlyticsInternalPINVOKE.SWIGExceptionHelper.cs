// namespace: (global)
// kind: class
// source: dump.cs lines 364450-364539

protected class CrashlyticsInternalPINVOKE.SWIGExceptionHelper // TypeDefIndex: 6402
{
	// Fields
	private static CrashlyticsInternalPINVOKE.SWIGExceptionHelper.ExceptionDelegate applicationDelegate; // 0x0
	private static CrashlyticsInternalPINVOKE.SWIGExceptionHelper.ExceptionDelegate arithmeticDelegate; // 0x8
	private static CrashlyticsInternalPINVOKE.SWIGExceptionHelper.ExceptionDelegate divideByZeroDelegate; // 0x10
	private static CrashlyticsInternalPINVOKE.SWIGExceptionHelper.ExceptionDelegate indexOutOfRangeDelegate; // 0x18
	private static CrashlyticsInternalPINVOKE.SWIGExceptionHelper.ExceptionDelegate invalidCastDelegate; // 0x20
	private static CrashlyticsInternalPINVOKE.SWIGExceptionHelper.ExceptionDelegate invalidOperationDelegate; // 0x28
	private static CrashlyticsInternalPINVOKE.SWIGExceptionHelper.ExceptionDelegate ioDelegate; // 0x30
	private static CrashlyticsInternalPINVOKE.SWIGExceptionHelper.ExceptionDelegate nullReferenceDelegate; // 0x38
	private static CrashlyticsInternalPINVOKE.SWIGExceptionHelper.ExceptionDelegate outOfMemoryDelegate; // 0x40
	private static CrashlyticsInternalPINVOKE.SWIGExceptionHelper.ExceptionDelegate overflowDelegate; // 0x48
	private static CrashlyticsInternalPINVOKE.SWIGExceptionHelper.ExceptionDelegate systemDelegate; // 0x50
	private static CrashlyticsInternalPINVOKE.SWIGExceptionHelper.ExceptionArgumentDelegate argumentDelegate; // 0x58
	private static CrashlyticsInternalPINVOKE.SWIGExceptionHelper.ExceptionArgumentDelegate argumentNullDelegate; // 0x60
	private static CrashlyticsInternalPINVOKE.SWIGExceptionHelper.ExceptionArgumentDelegate argumentOutOfRangeDelegate; // 0x68

	// Methods

	// RVA: 0x2B782DC Offset: 0x2B782DC VA: 0x2B782DC
	private static void .cctor() { }

	// RVA: 0x2B77388 Offset: 0x2B77388 VA: 0x2B77388
	public void .ctor() { }

	// RVA: 0x2B785F8 Offset: 0x2B785F8 VA: 0x2B785F8
	internal static extern void SWIGRegisterExceptionCallbacks_CrashlyticsInternal(CrashlyticsInternalPINVOKE.SWIGExceptionHelper.ExceptionDelegate applicationDelegate, CrashlyticsInternalPINVOKE.SWIGExceptionHelper.ExceptionDelegate arithmeticDelegate, CrashlyticsInternalPINVOKE.SWIGExceptionHelper.ExceptionDelegate divideByZeroDelegate, CrashlyticsInternalPINVOKE.SWIGExceptionHelper.ExceptionDelegate indexOutOfRangeDelegate, CrashlyticsInternalPINVOKE.SWIGExceptionHelper.ExceptionDelegate invalidCastDelegate, CrashlyticsInternalPINVOKE.SWIGExceptionHelper.ExceptionDelegate invalidOperationDelegate, CrashlyticsInternalPINVOKE.SWIGExceptionHelper.ExceptionDelegate ioDelegate, CrashlyticsInternalPINVOKE.SWIGExceptionHelper.ExceptionDelegate nullReferenceDelegate, CrashlyticsInternalPINVOKE.SWIGExceptionHelper.ExceptionDelegate outOfMemoryDelegate, CrashlyticsInternalPINVOKE.SWIGExceptionHelper.ExceptionDelegate overflowDelegate, CrashlyticsInternalPINVOKE.SWIGExceptionHelper.ExceptionDelegate systemExceptionDelegate) { }

	// RVA: 0x2B7876C Offset: 0x2B7876C VA: 0x2B7876C
	internal static extern void SWIGRegisterExceptionCallbacksArgument_CrashlyticsInternal(CrashlyticsInternalPINVOKE.SWIGExceptionHelper.ExceptionArgumentDelegate argumentDelegate, CrashlyticsInternalPINVOKE.SWIGExceptionHelper.ExceptionArgumentDelegate argumentNullDelegate, CrashlyticsInternalPINVOKE.SWIGExceptionHelper.ExceptionArgumentDelegate argumentOutOfRangeDelegate) { }

	[MonoPInvokeCallbackAttribute] // RVA: 0xE0EA8C Offset: 0xE0EA8C VA: 0xE0EA8C
	// RVA: 0x2B77BB4 Offset: 0x2B77BB4 VA: 0x2B77BB4
	private static void SetPendingApplicationException(string message) { }

	[MonoPInvokeCallbackAttribute] // RVA: 0xE0EAF0 Offset: 0xE0EAF0 VA: 0xE0EAF0
	// RVA: 0x2B77C30 Offset: 0x2B77C30 VA: 0x2B77C30
	private static void SetPendingArithmeticException(string message) { }

	[MonoPInvokeCallbackAttribute] // RVA: 0xE0EB54 Offset: 0xE0EB54 VA: 0xE0EB54
	// RVA: 0x2B77CAC Offset: 0x2B77CAC VA: 0x2B77CAC
	private static void SetPendingDivideByZeroException(string message) { }

	[MonoPInvokeCallbackAttribute] // RVA: 0xE0EBB8 Offset: 0xE0EBB8 VA: 0xE0EBB8
	// RVA: 0x2B77D28 Offset: 0x2B77D28 VA: 0x2B77D28
	private static void SetPendingIndexOutOfRangeException(string message) { }

	[MonoPInvokeCallbackAttribute] // RVA: 0xE0EC1C Offset: 0xE0EC1C VA: 0xE0EC1C
	// RVA: 0x2B77DA4 Offset: 0x2B77DA4 VA: 0x2B77DA4
	private static void SetPendingInvalidCastException(string message) { }

	[MonoPInvokeCallbackAttribute] // RVA: 0xE0EC80 Offset: 0xE0EC80 VA: 0xE0EC80
	// RVA: 0x2B77E20 Offset: 0x2B77E20 VA: 0x2B77E20
	private static void SetPendingInvalidOperationException(string message) { }

	[MonoPInvokeCallbackAttribute] // RVA: 0xE0ECE4 Offset: 0xE0ECE4 VA: 0xE0ECE4
	// RVA: 0x2B77E9C Offset: 0x2B77E9C VA: 0x2B77E9C
	private static void SetPendingIOException(string message) { }

	[MonoPInvokeCallbackAttribute] // RVA: 0xE0ED48 Offset: 0xE0ED48 VA: 0xE0ED48
	// RVA: 0x2B77F18 Offset: 0x2B77F18 VA: 0x2B77F18
	private static void SetPendingNullReferenceException(string message) { }

	[MonoPInvokeCallbackAttribute] // RVA: 0xE0EDAC Offset: 0xE0EDAC VA: 0xE0EDAC
	// RVA: 0x2B77F94 Offset: 0x2B77F94 VA: 0x2B77F94
	private static void SetPendingOutOfMemoryException(string message) { }

	[MonoPInvokeCallbackAttribute] // RVA: 0xE0EE10 Offset: 0xE0EE10 VA: 0xE0EE10
	// RVA: 0x2B78010 Offset: 0x2B78010 VA: 0x2B78010
	private static void SetPendingOverflowException(string message) { }

	[MonoPInvokeCallbackAttribute] // RVA: 0xE0EE74 Offset: 0xE0EE74 VA: 0xE0EE74
	// RVA: 0x2B7808C Offset: 0x2B7808C VA: 0x2B7808C
	private static void SetPendingSystemException(string message) { }

	[MonoPInvokeCallbackAttribute] // RVA: 0xE0EED8 Offset: 0xE0EED8 VA: 0xE0EED8
	// RVA: 0x2B78108 Offset: 0x2B78108 VA: 0x2B78108
	private static void SetPendingArgumentException(string message, string paramName) { }

	[MonoPInvokeCallbackAttribute] // RVA: 0xE0EF3C Offset: 0xE0EF3C VA: 0xE0EF3C
	// RVA: 0x2B7818C Offset: 0x2B7818C VA: 0x2B7818C
	private static void SetPendingArgumentNullException(string message, string paramName) { }

	[MonoPInvokeCallbackAttribute] // RVA: 0xE0EFA0 Offset: 0xE0EFA0 VA: 0xE0EFA0
	// RVA: 0x2B78234 Offset: 0x2B78234 VA: 0x2B78234
	private static void SetPendingArgumentOutOfRangeException(string message, string paramName) { }
}

// Namespace: 
