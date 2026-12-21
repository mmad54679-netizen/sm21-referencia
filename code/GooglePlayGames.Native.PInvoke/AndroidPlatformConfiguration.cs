// namespace: GooglePlayGames.Native.PInvoke
// kind: class
// source: dump.cs lines 561263-561290

internal sealed class AndroidPlatformConfiguration : PlatformConfiguration // TypeDefIndex: 11198
{
	// Methods

	// RVA: 0x1DD2DCC Offset: 0x1DD2DCC VA: 0x1DD2DCC
	private void .ctor(IntPtr selfPointer) { }

	// RVA: 0x1DD2DD4 Offset: 0x1DD2DD4 VA: 0x1DD2DD4
	internal void SetActivity(IntPtr activity) { }

	// RVA: 0x1DD2DFC Offset: 0x1DD2DFC VA: 0x1DD2DFC
	internal void SetOptionalIntentHandlerForUI(Action<IntPtr> intentHandler) { }

	// RVA: 0x1DD2ED4 Offset: 0x1DD2ED4 VA: 0x1DD2ED4
	internal void SetOptionalViewForPopups(IntPtr view) { }

	// RVA: 0x1DD2EFC Offset: 0x1DD2EFC VA: 0x1DD2EFC Slot: 5
	protected override void CallDispose(HandleRef selfPointer) { }

	[MonoPInvokeCallbackAttribute] // RVA: 0xE632AC Offset: 0xE632AC VA: 0xE632AC
	// RVA: 0x1DD2D48 Offset: 0x1DD2D48 VA: 0x1DD2D48
	private static void InternalIntentHandler(IntPtr intent, IntPtr userData) { }

	// RVA: 0x1DD2F0C Offset: 0x1DD2F0C VA: 0x1DD2F0C
	internal static AndroidPlatformConfiguration Create() { }
}

// Namespace: 
