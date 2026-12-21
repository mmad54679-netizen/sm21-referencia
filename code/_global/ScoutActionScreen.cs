// namespace: (global)
// kind: class
// source: dump.cs lines 532335-532407

public class ScoutActionScreen : MonoBehaviour // TypeDefIndex: 10464
{
	// Fields
	private int MaxScoutAmount; // 0x18
	private int CurrentUnlockLevelCount; // 0x1C
	private string FinishSearchID; // 0x20
	public ScoutSearch RewardVidSearch; // 0x28

	// Methods

	// RVA: 0x16FE3F0 Offset: 0x16FE3F0 VA: 0x16FE3F0
	public void DrawScreen() { }

	// RVA: 0x16FEC78 Offset: 0x16FEC78 VA: 0x16FEC78
	private void DrawHeaders() { }

	// RVA: 0x16FE47C Offset: 0x16FE47C VA: 0x16FE47C
	private void DrawScouts() { }

	// RVA: 0x16FF43C Offset: 0x16FF43C VA: 0x16FF43C
	public void DrawInProgressScoutAssignment(int slot) { }

	// RVA: 0x1701C8C Offset: 0x1701C8C VA: 0x1701C8C
	private int GetScoutFinishCost(ScoutSearch search) { }

	// RVA: 0x17017B8 Offset: 0x17017B8 VA: 0x17017B8
	private void DrawPlayerScoutInProgress(ScoutSearch search, GameObject scoutBox) { }

	// RVA: 0x1700028 Offset: 0x1700028 VA: 0x1700028
	private void DrawCountryScoutInProgress(ScoutSearch search, GameObject scoutBox) { }

	// RVA: 0x1701514 Offset: 0x1701514 VA: 0x1701514
	private void DrawLeagueScoutInProgress(ScoutSearch search, GameObject scoutBox) { }

	// RVA: 0x16FFDB0 Offset: 0x16FFDB0 VA: 0x16FFDB0
	private void DrawClubScoutInProgress(ScoutSearch search, GameObject scoutBox) { }

	// RVA: 0x1701DFC Offset: 0x1701DFC VA: 0x1701DFC
	private void DisableUnusedScoutAttributes(GameObject scoutBox, int start) { }

	// RVA: 0x16FF7B0 Offset: 0x16FF7B0 VA: 0x16FF7B0
	private void DrawAvailableScout(int slot) { }

	// RVA: 0x16FFD10 Offset: 0x16FFD10 VA: 0x16FFD10
	private string GetScoutGameObjectPath(int slot) { }

	// RVA: 0x16FFAB0 Offset: 0x16FFAB0 VA: 0x16FFAB0
	private void DrawLockedScout(int slot) { }

	// RVA: 0x1701EF8 Offset: 0x1701EF8 VA: 0x1701EF8
	private int GetNextUnlockLevel() { }

	// RVA: 0x16FE598 Offset: 0x16FE598 VA: 0x16FE598
	private void DrawLevelInfo() { }

	// RVA: 0x1702258 Offset: 0x1702258 VA: 0x1702258
	private void BuyScoutFinish(string searchID, int cost) { }

	// RVA: 0x1702638 Offset: 0x1702638 VA: 0x1702638
	private void ScoutFinishCallback(UnityWebRequest response) { }

	// RVA: 0x1702A1C Offset: 0x1702A1C VA: 0x1702A1C
	private void WatchRewardAd(ScoutSearch search) { }

	// RVA: 0x16FEBFC Offset: 0x16FEBFC VA: 0x16FEBFC
	private void DrawTopBar() { }

	// RVA: 0x1702AC8 Offset: 0x1702AC8 VA: 0x1702AC8
	public void .ctor() { }
}

// Namespace: 
[CompilerGeneratedAttribute] // RVA: 0xE3BCF8 Offset: 0xE3BCF8 VA: 0xE3BCF8
