// namespace: (global)
// kind: class
// source: dump.cs lines 507071-507140

public class MatchdayBoost // TypeDefIndex: 9838
{
	// Fields
	public bool ReshowBoost; // 0x10
	public const int NUM_PLAYER_OPTIONS = 3;
	public const int NUM_TOP_PLAYERS = 18;
	private int[] playerOptions; // 0x18
	private float[] playerBoostAmount; // 0x20
	private byte[] playerNewRating; // 0x28
	private bool success; // 0x30
	private int selectedPlayerIdx; // 0x34
	public bool[] selectedPlayer; // 0x38

	// Methods

	// RVA: 0x135E1E0 Offset: 0x135E1E0 VA: 0x135E1E0
	public bool FillPlayerOptions() { }

	// RVA: 0x1361BBC Offset: 0x1361BBC VA: 0x1361BBC
	public void BoostButtonClicked(int index, int boostAmount) { }

	// RVA: 0x1361CD8 Offset: 0x1361CD8 VA: 0x1361CD8
	private static void BoostPlayerCallback(UnityWebRequest response) { }

	// RVA: 0x1362044 Offset: 0x1362044 VA: 0x1362044
	public void SelectPlayer(int index) { }

	// RVA: 0x13620F0 Offset: 0x13620F0 VA: 0x13620F0
	public bool DidUsePreMatchBoost() { }

	// RVA: 0x13620F8 Offset: 0x13620F8 VA: 0x13620F8
	public List<int> GetSelectedPreMatchBoostPlayers() { }

	// RVA: 0x13621E4 Offset: 0x13621E4 VA: 0x13621E4
	public float GetSelectedPreMatchBoostAmount(int playerId) { }

	// RVA: 0x1362294 Offset: 0x1362294 VA: 0x1362294
	public byte GetSelectedPreMatchNewRating(int playerId) { }

	// RVA: 0x136233C Offset: 0x136233C VA: 0x136233C
	public int[] GetBoostPlayerOptions() { }

	// RVA: 0x1362344 Offset: 0x1362344 VA: 0x1362344
	public float[] GetBoostPlayerAmounts() { }

	// RVA: 0x136234C Offset: 0x136234C VA: 0x136234C
	public byte[] GetBoostPlayerNewRatings() { }

	// RVA: 0x1361F1C Offset: 0x1361F1C VA: 0x1361F1C
	public void AwardPreMatchBoost() { }

	// RVA: 0x1362354 Offset: 0x1362354 VA: 0x1362354
	public bool[] GetSelectedPlayers() { }

	// RVA: 0x136235C Offset: 0x136235C VA: 0x136235C
	public int GetLastSelectedPlayer() { }

	// RVA: 0x1361878 Offset: 0x1361878 VA: 0x1361878
	private List<int> GetPlayerChoices() { }

	// RVA: 0x1361B0C Offset: 0x1361B0C VA: 0x1361B0C
	private int SelectRandomPlayer(List<int> topPlayers) { }

	// RVA: 0x135E130 Offset: 0x135E130 VA: 0x135E130
	public void .ctor() { }
}

// Namespace: 
[CompilerGeneratedAttribute] // RVA: 0xE3A418 Offset: 0xE3A418 VA: 0xE3A418
[Serializable]
