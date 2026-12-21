// namespace: (global)
// kind: class
// source: dump.cs lines 535287-535410

public class TrainingReportScreen : MonoBehaviour // TypeDefIndex: 10518
{
	// Fields
	public List<int> Players; // 0x18
	public List<int> DrawnPlayers; // 0x20
	public Dictionary<int, double> Increases; // 0x28
	public Sprite sprite; // 0x30
	private string ColourRed; // 0x38
	private string ColourGray; // 0x40
	private string ColourGreen; // 0x48
	private TrainingPlayerChanges playerChanges; // 0x50
	private int FitnessIncrease; // 0x58
	private bool CanResetFitness; // 0x5C
	private bool increaseCohesion; // 0x5D
	private float cohesionPerc; // 0x60
	public bool NeedsUpdate; // 0x64

	// Methods

	// RVA: 0x163BADC Offset: 0x163BADC VA: 0x163BADC
	public void InitScreen() { }

	// RVA: 0x163CA18 Offset: 0x163CA18 VA: 0x163CA18
	public void UpdateScreen() { }

	// RVA: 0x163D7F4 Offset: 0x163D7F4 VA: 0x163D7F4
	private void ProcessTraining() { }

	// RVA: 0x163C790 Offset: 0x163C790 VA: 0x163C790
	public void InitTrainingButton() { }

	// RVA: 0x163D8BC Offset: 0x163D8BC VA: 0x163D8BC
	public void HandleCreditButtonClick() { }

	// RVA: 0x163DD70 Offset: 0x163DD70 VA: 0x163DD70
	public void PurchaseTrainingForCreditCallback(UnityWebRequest response) { }

	// RVA: 0x163E2D8 Offset: 0x163E2D8 VA: 0x163E2D8
	public void HandleRewardButtonClick() { }

	// RVA: 0x163579C Offset: 0x163579C VA: 0x163579C
	public void SetTrainingButtons() { }

	// RVA: 0x1635B88 Offset: 0x1635B88 VA: 0x1635B88
	public void SetNextTrainingText() { }

	// RVA: 0x163BB68 Offset: 0x163BB68 VA: 0x163BB68
	public void SetFitnessIncrease() { }

	// RVA: 0x163BC2C Offset: 0x163BC2C VA: 0x163BC2C
	public void InitPlayers() { }

	// RVA: 0x163E440 Offset: 0x163E440 VA: 0x163E440
	private void DrawPlayer(GameObject template, int playerID) { }

	// RVA: 0x163EEF0 Offset: 0x163EEF0 VA: 0x163EEF0
	private void SetPlayerFitness(GameObject playerRow, int playerID, bool duringIncrease = False) { }

	// RVA: 0x163E370 Offset: 0x163E370 VA: 0x163E370
	private void CheckTrainingPlayer(int playerID) { }

	// RVA: 0x163EAD4 Offset: 0x163EAD4 VA: 0x163EAD4
	private void SetPlayerBackgroundColour(GameObject player, Color colour) { }

	// RVA: 0x163D3B8 Offset: 0x163D3B8 VA: 0x163D3B8
	public void SortPlayersByIncrease() { }

	// RVA: 0x163CA84 Offset: 0x163CA84 VA: 0x163CA84
	public void CheckForNewPlayers() { }

	[IteratorStateMachineAttribute] // RVA: 0xE60090 Offset: 0xE60090 VA: 0xE60090
	// RVA: 0x1635638 Offset: 0x1635638 VA: 0x1635638
	public IEnumerator UpdatePlayerRatings() { }

	// RVA: 0x163EABC Offset: 0x163EABC VA: 0x163EABC
	private bool ShouldFillNewRatingBar(double newDec, double curDec, int newRating, int curRating) { }

	// RVA: 0x163CBF8 Offset: 0x163CBF8 VA: 0x163CBF8
	public void RemoveOldPlayers() { }

	// RVA: 0x16347C0 Offset: 0x16347C0 VA: 0x16347C0
	public void DrawProgress() { }

	// RVA: 0x163F390 Offset: 0x163F390 VA: 0x163F390
	private void SetCohesionPerc(int[] sessionAmounts) { }

	// RVA: 0x163CEB0 Offset: 0x163CEB0 VA: 0x163CEB0
	public void UpdateProgressBars() { }

	// RVA: 0x163EB70 Offset: 0x163EB70 VA: 0x163EB70
	private void SetPlayerCohesion(GameObject player, int playerID, float cohesionPerc) { }

	[IteratorStateMachineAttribute] // RVA: 0xE600F4 Offset: 0xE600F4 VA: 0xE600F4
	// RVA: 0x163F430 Offset: 0x163F430 VA: 0x163F430
	private IEnumerator IncreaseProgressBar(GameObject playerObj, int playerID) { }

	// RVA: 0x163BDF8 Offset: 0x163BDF8 VA: 0x163BDF8
	private void InitSummary() { }

	// RVA: 0x1634A10 Offset: 0x1634A10 VA: 0x1634A10
	public void DrawSummary() { }

	// RVA: 0x1634744 Offset: 0x1634744 VA: 0x1634744
	public void UpdateCurrentLevelTopBar() { }

	// RVA: 0x163F4E0 Offset: 0x163F4E0 VA: 0x163F4E0
	public void .ctor() { }

	[CompilerGeneratedAttribute] // RVA: 0xE60158 Offset: 0xE60158 VA: 0xE60158
	// RVA: 0x163F5D8 Offset: 0x163F5D8 VA: 0x163F5D8
	private void <InitTrainingButton>b__16_0() { }

	[CompilerGeneratedAttribute] // RVA: 0xE60168 Offset: 0xE60168 VA: 0xE60168
	// RVA: 0x163F66C Offset: 0x163F66C VA: 0x163F66C
	private void <InitTrainingButton>b__16_1() { }

	[CompilerGeneratedAttribute] // RVA: 0xE60178 Offset: 0xE60178 VA: 0xE60178
	// RVA: 0x163F670 Offset: 0x163F670 VA: 0x163F670
	private void <InitTrainingButton>b__16_2() { }
}

// Namespace: 
[CompilerGeneratedAttribute] // RVA: 0xE3BF38 Offset: 0xE3BF38 VA: 0xE3BF38
[Serializable]
