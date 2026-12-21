// namespace: GooglePlayGames.Native.Cwrapper
// kind: class
// source: dump.cs lines 565016-565045

internal static class AndroidPlatformConfiguration // TypeDefIndex: 11307
{
	// Methods

	// RVA: 0x287B0B4 Offset: 0x287B0B4 VA: 0x287B0B4
	internal static extern void AndroidPlatformConfiguration_SetOnLaunchedWithSnapshot(HandleRef self, AndroidPlatformConfiguration.OnLaunchedWithSnapshotCallback callback, IntPtr callback_arg) { }

	// RVA: 0x287B154 Offset: 0x287B154 VA: 0x287B154
	internal static extern IntPtr AndroidPlatformConfiguration_Construct() { }

	// RVA: 0x287B1C8 Offset: 0x287B1C8 VA: 0x287B1C8
	internal static extern void AndroidPlatformConfiguration_SetOptionalIntentHandlerForUI(HandleRef self, AndroidPlatformConfiguration.IntentHandler intent_handler, IntPtr intent_handler_arg) { }

	// RVA: 0x287B268 Offset: 0x287B268 VA: 0x287B268
	internal static extern void AndroidPlatformConfiguration_Dispose(HandleRef self) { }

	// RVA: 0x287B2E8 Offset: 0x287B2E8 VA: 0x287B2E8
	internal static extern bool AndroidPlatformConfiguration_Valid(HandleRef self) { }

	// RVA: 0x287B370 Offset: 0x287B370 VA: 0x287B370
	internal static extern void AndroidPlatformConfiguration_SetActivity(HandleRef self, IntPtr android_app_activity) { }

	// RVA: 0x287B400 Offset: 0x287B400 VA: 0x287B400
	internal static extern void AndroidPlatformConfiguration_SetOnLaunchedWithQuest(HandleRef self, AndroidPlatformConfiguration.OnLaunchedWithQuestCallback callback, IntPtr callback_arg) { }

	// RVA: 0x287B4A0 Offset: 0x287B4A0 VA: 0x287B4A0
	internal static extern void AndroidPlatformConfiguration_SetOptionalViewForPopups(HandleRef self, IntPtr android_view) { }
}

// Namespace: 
