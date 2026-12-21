// namespace: (global)
// kind: class
// source: dump.cs lines 532490-532565

public class ScoutReportScreen : MonoBehaviour // TypeDefIndex: 10469
{
	// Fields
	private List<ScoutSearch> searchsDrawn; // 0x18
	private List<int> scoutedPositions; // 0x20
	private double minVal; // 0x28
	private double maxVal; // 0x30
	private FilterSettings FilterSettings; // 0x38
	private int[] ratingBands; // 0x40
	private int[] ageBands; // 0x48
	private double[] valueBands; // 0x50

	// Methods

	// RVA: 0x10504B8 Offset: 0x10504B8 VA: 0x10504B8
	public void Awake() { }

	// RVA: 0x1050944 Offset: 0x1050944 VA: 0x1050944
	public void DrawScreen() { }

	// RVA: 0x1051808 Offset: 0x1051808 VA: 0x1051808
	private void EnableFilteredResults() { }

	// RVA: 0x1050978 Offset: 0x1050978 VA: 0x1050978
	private void DrawResults() { }

	// RVA: 0x1051AD0 Offset: 0x1051AD0 VA: 0x1051AD0
	private void DrawPlayersFromReport(ScoutSearch scoutSearch) { }

	// RVA: 0x1051CA8 Offset: 0x1051CA8 VA: 0x1051CA8
	private void DrawPlayer(ScoutSearchPlayer player, DateTime dateend) { }

	// RVA: 0x1052C3C Offset: 0x1052C3C VA: 0x1052C3C
	private void DeleteReport(ScoutSearchPlayer player, GameObject row) { }

	// RVA: 0x1050C4C Offset: 0x1050C4C VA: 0x1050C4C
	private void InitFilters() { }

	// RVA: 0x1052CC8 Offset: 0x1052CC8 VA: 0x1052CC8
	private List<Dropdown.OptionData> GetAgeData() { }

	// RVA: 0x1052E20 Offset: 0x1052E20 VA: 0x1052E20
	private List<Dropdown.OptionData> GetPositionData() { }

	// RVA: 0x1053008 Offset: 0x1053008 VA: 0x1053008
	private List<Dropdown.OptionData> GetValueData() { }

	// RVA: 0x1053270 Offset: 0x1053270 VA: 0x1053270
	private List<Dropdown.OptionData> GetRatingData() { }

	// RVA: 0x1053484 Offset: 0x1053484 VA: 0x1053484
	private double RoundDown(double val) { }

	// RVA: 0x105352C Offset: 0x105352C VA: 0x105352C
	private double RoundUp(double val) { }

	// RVA: 0x10535D4 Offset: 0x10535D4 VA: 0x10535D4
	private void SetFilterValue(ScoutReportScreen.FilterType filterType, int value) { }

	// RVA: 0x10537D8 Offset: 0x10537D8 VA: 0x10537D8
	private void FilterResults() { }

	// RVA: 0x1053CB8 Offset: 0x1053CB8 VA: 0x1053CB8
	private bool ShouldDisablePlayer(ScoutSearchPlayer player) { }

	// RVA: 0x1053F0C Offset: 0x1053F0C VA: 0x1053F0C
	private void FillPlayerInfo(int playerID, short clubID, GameObject playerClone) { }

	// RVA: 0x105178C Offset: 0x105178C VA: 0x105178C
	private void DrawTopBar() { }

	// RVA: 0x1054660 Offset: 0x1054660 VA: 0x1054660
	public void .ctor() { }
}

// Namespace: 
