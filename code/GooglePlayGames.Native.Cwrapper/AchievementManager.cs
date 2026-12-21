// namespace: GooglePlayGames.Native.Cwrapper
// kind: class
// source: dump.cs lines 564914-564961

internal static class AchievementManager // TypeDefIndex: 11303
{
	// Methods

	// RVA: 0x2879EA0 Offset: 0x2879EA0 VA: 0x2879EA0
	internal static extern void AchievementManager_FetchAll(HandleRef self, Types.DataSource data_source, AchievementManager.FetchAllCallback callback, IntPtr callback_arg) { }

	// RVA: 0x2879F50 Offset: 0x2879F50 VA: 0x2879F50
	internal static extern void AchievementManager_Reveal(HandleRef self, string achievement_id) { }

	// RVA: 0x2879FF4 Offset: 0x2879FF4 VA: 0x2879FF4
	internal static extern void AchievementManager_Unlock(HandleRef self, string achievement_id) { }

	// RVA: 0x287A098 Offset: 0x287A098 VA: 0x287A098
	internal static extern void AchievementManager_ShowAllUI(HandleRef self, AchievementManager.ShowAllUICallback callback, IntPtr callback_arg) { }

	// RVA: 0x287A138 Offset: 0x287A138 VA: 0x287A138
	internal static extern void AchievementManager_SetStepsAtLeast(HandleRef self, string achievement_id, uint steps) { }

	// RVA: 0x287A1E4 Offset: 0x287A1E4 VA: 0x287A1E4
	internal static extern void AchievementManager_Increment(HandleRef self, string achievement_id, uint steps) { }

	// RVA: 0x287A290 Offset: 0x287A290 VA: 0x287A290
	internal static extern void AchievementManager_Fetch(HandleRef self, Types.DataSource data_source, string achievement_id, AchievementManager.FetchCallback callback, IntPtr callback_arg) { }

	// RVA: 0x287A35C Offset: 0x287A35C VA: 0x287A35C
	internal static extern void AchievementManager_FetchAllResponse_Dispose(HandleRef self) { }

	// RVA: 0x287A3DC Offset: 0x287A3DC VA: 0x287A3DC
	internal static extern CommonErrorStatus.ResponseStatus AchievementManager_FetchAllResponse_GetStatus(HandleRef self) { }

	// RVA: 0x287A45C Offset: 0x287A45C VA: 0x287A45C
	internal static extern UIntPtr AchievementManager_FetchAllResponse_GetData_Length(HandleRef self) { }

	// RVA: 0x287A4DC Offset: 0x287A4DC VA: 0x287A4DC
	internal static extern IntPtr AchievementManager_FetchAllResponse_GetData_GetElement(HandleRef self, UIntPtr index) { }

	// RVA: 0x287A56C Offset: 0x287A56C VA: 0x287A56C
	internal static extern void AchievementManager_FetchResponse_Dispose(HandleRef self) { }

	// RVA: 0x287A5EC Offset: 0x287A5EC VA: 0x287A5EC
	internal static extern CommonErrorStatus.ResponseStatus AchievementManager_FetchResponse_GetStatus(HandleRef self) { }

	// RVA: 0x287A66C Offset: 0x287A66C VA: 0x287A66C
	internal static extern IntPtr AchievementManager_FetchResponse_GetData(HandleRef self) { }
}

// Namespace: 
