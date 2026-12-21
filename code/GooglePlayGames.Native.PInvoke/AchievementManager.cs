// namespace: GooglePlayGames.Native.PInvoke
// kind: class
// source: dump.cs lines 561167-561207

internal class AchievementManager // TypeDefIndex: 11195
{
	// Fields
	private readonly GameServices mServices; // 0x10

	// Methods

	// RVA: 0x1DD1DF4 Offset: 0x1DD1DF4 VA: 0x1DD1DF4
	internal void .ctor(GameServices services) { }

	// RVA: 0x1DD1E64 Offset: 0x1DD1E64 VA: 0x1DD1E64
	internal void ShowAllUI(Action<CommonErrorStatus.UIStatus> callback) { }

	// RVA: 0x1DD1FB0 Offset: 0x1DD1FB0 VA: 0x1DD1FB0
	internal void FetchAll(Action<AchievementManager.FetchAllResponse> callback) { }

	[MonoPInvokeCallbackAttribute] // RVA: 0xE631E4 Offset: 0xE631E4 VA: 0xE631E4
	// RVA: 0x1DD1CEC Offset: 0x1DD1CEC VA: 0x1DD1CEC
	private static void InternalFetchAllCallback(IntPtr response, IntPtr data) { }

	// RVA: 0x1DD23A4 Offset: 0x1DD23A4 VA: 0x1DD23A4
	internal void Fetch(string achId, Action<AchievementManager.FetchResponse> callback) { }

	[MonoPInvokeCallbackAttribute] // RVA: 0xE63248 Offset: 0xE63248 VA: 0xE63248
	// RVA: 0x1DD1D70 Offset: 0x1DD1D70 VA: 0x1DD1D70
	private static void InternalFetchCallback(IntPtr response, IntPtr data) { }

	// RVA: 0x1DD24F0 Offset: 0x1DD24F0 VA: 0x1DD24F0
	internal void Increment(string achievementId, uint numSteps) { }

	// RVA: 0x1DD2570 Offset: 0x1DD2570 VA: 0x1DD2570
	internal void SetStepsAtLeast(string achivementId, uint numSteps) { }

	// RVA: 0x1DD25F0 Offset: 0x1DD25F0 VA: 0x1DD25F0
	internal void Reveal(string achievementId) { }

	// RVA: 0x1DD2668 Offset: 0x1DD2668 VA: 0x1DD2668
	internal void Unlock(string achievementId) { }
}

// Namespace: 
