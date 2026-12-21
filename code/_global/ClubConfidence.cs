// namespace: (global)
// kind: class
// source: dump.cs lines 483683-483818

public class ClubConfidence // TypeDefIndex: 9413
{
	// Fields
	[CompilerGeneratedAttribute] // RVA: 0xE41160 Offset: 0xE41160 VA: 0xE41160
	private int <BoardConfidence>k__BackingField; // 0x10
	[CompilerGeneratedAttribute] // RVA: 0xE41170 Offset: 0xE41170 VA: 0xE41170
	private int <FanConfidence>k__BackingField; // 0x14
	[CompilerGeneratedAttribute] // RVA: 0xE41180 Offset: 0xE41180 VA: 0xE41180
	private int <CurrentFormPoints>k__BackingField; // 0x18
	[CompilerGeneratedAttribute] // RVA: 0xE41190 Offset: 0xE41190 VA: 0xE41190
	private int <ManagerRating>k__BackingField; // 0x1C
	public List<ClubConfidenceConstants.ConfidenceHighlight> BoardHighlights; // 0x20
	public List<ClubConfidenceConstants.ConfidenceHighlight> FanHighlights; // 0x28
	public DateTime BoardConfidenceMonth; // 0x30
	public List<DebugConfidenceData> DebugConfidenceData; // 0x38
	private int numClubs; // 0x40
	private int numTopClubs; // 0x44
	private int numTopMidClubs; // 0x48
	private int numLowMidClubs; // 0x4C

	// Properties
	public int BoardConfidence { get; set; }
	public int FanConfidence { get; set; }
	public int CurrentFormPoints { get; set; }
	public int ManagerRating { get; set; }

	// Methods

	[CompilerGeneratedAttribute] // RVA: 0xE5295C Offset: 0xE5295C VA: 0xE5295C
	// RVA: 0x14873F0 Offset: 0x14873F0 VA: 0x14873F0
	public int get_BoardConfidence() { }

	[CompilerGeneratedAttribute] // RVA: 0xE5296C Offset: 0xE5296C VA: 0xE5296C
	// RVA: 0x14873F8 Offset: 0x14873F8 VA: 0x14873F8
	public void set_BoardConfidence(int value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE5297C Offset: 0xE5297C VA: 0xE5297C
	// RVA: 0x1487400 Offset: 0x1487400 VA: 0x1487400
	public int get_FanConfidence() { }

	[CompilerGeneratedAttribute] // RVA: 0xE5298C Offset: 0xE5298C VA: 0xE5298C
	// RVA: 0x1487408 Offset: 0x1487408 VA: 0x1487408
	public void set_FanConfidence(int value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE5299C Offset: 0xE5299C VA: 0xE5299C
	// RVA: 0x1487410 Offset: 0x1487410 VA: 0x1487410
	public int get_CurrentFormPoints() { }

	[CompilerGeneratedAttribute] // RVA: 0xE529AC Offset: 0xE529AC VA: 0xE529AC
	// RVA: 0x1487418 Offset: 0x1487418 VA: 0x1487418
	public void set_CurrentFormPoints(int value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE529BC Offset: 0xE529BC VA: 0xE529BC
	// RVA: 0x1487420 Offset: 0x1487420 VA: 0x1487420
	public int get_ManagerRating() { }

	[CompilerGeneratedAttribute] // RVA: 0xE529CC Offset: 0xE529CC VA: 0xE529CC
	// RVA: 0x1487428 Offset: 0x1487428 VA: 0x1487428
	public void set_ManagerRating(int value) { }

	// RVA: 0x1487430 Offset: 0x1487430 VA: 0x1487430
	public static string GetHighlightString(ClubConfidenceConstants.ConfidenceHighlight highlight) { }

	// RVA: 0x14875E0 Offset: 0x14875E0 VA: 0x14875E0
	private void AddBoardHighlight(ClubConfidenceConstants.ConfidenceHighlight highlight) { }

	// RVA: 0x1487818 Offset: 0x1487818 VA: 0x1487818
	private void AddFanHighlight(ClubConfidenceConstants.ConfidenceHighlight highlight) { }

	// RVA: 0x1487A50 Offset: 0x1487A50 VA: 0x1487A50
	private void LimitManagerRating() { }

	// RVA: 0x1487B14 Offset: 0x1487B14 VA: 0x1487B14
	public int GetManagerRating() { }

	// RVA: 0x1487CE0 Offset: 0x1487CE0 VA: 0x1487CE0
	private void LimitBoardConfidence() { }

	// RVA: 0x1487D04 Offset: 0x1487D04 VA: 0x1487D04
	public void CalculateWinCompBoardConfidence(int compID) { }

	// RVA: 0x1487E24 Offset: 0x1487E24 VA: 0x1487E24
	public void CalculateObjectivesCompleteBoardConfidence(ClubObjectiveLength length) { }

	// RVA: 0x1487F84 Offset: 0x1487F84 VA: 0x1487F84
	public void CalculateObjectivesFailedBoardConfidence(ClubObjectiveLength length) { }

	// RVA: 0x14880E4 Offset: 0x14880E4 VA: 0x14880E4
	internal void CalculatePostMatchBoardConfidence(Matchday.MatchResult result, short userClubID, short oppClubID) { }

	// RVA: 0x14882E4 Offset: 0x14882E4 VA: 0x14882E4
	public void CalculateBoardConfidenceMonthly() { }

	// RVA: 0x148854C Offset: 0x148854C VA: 0x148854C
	private void SetChallengeTitleBoardConfidence() { }

	// RVA: 0x14886D0 Offset: 0x14886D0 VA: 0x14886D0
	private void SetPlayoffBoardConfidence() { }

	// RVA: 0x148885C Offset: 0x148885C VA: 0x148885C
	private void SetTopHalfBoardConfidence() { }

	// RVA: 0x14889D8 Offset: 0x14889D8 VA: 0x14889D8
	private void SetMidTableBoardConfidence() { }

	// RVA: 0x1488BE4 Offset: 0x1488BE4 VA: 0x1488BE4
	private void SetRelegationBoardConfidence() { }

	// RVA: 0x1488E90 Offset: 0x1488E90 VA: 0x1488E90
	public void CalculateFanConfidence() { }

	// RVA: 0x14892AC Offset: 0x14892AC VA: 0x14892AC
	private void SetChallengeTitleFanConfidence() { }

	// RVA: 0x14892FC Offset: 0x14892FC VA: 0x14892FC
	private void SetPlayoffFanConfidence() { }

	// RVA: 0x148934C Offset: 0x148934C VA: 0x148934C
	private void SetTopHalfFanConfidence() { }

	// RVA: 0x148939C Offset: 0x148939C VA: 0x148939C
	private void SetMidTableFanConfidence() { }

	// RVA: 0x14893EC Offset: 0x14893EC VA: 0x14893EC
	private void SetAvoidRelegationFanConfidence() { }

	// RVA: 0x1489220 Offset: 0x1489220 VA: 0x1489220
	private void GetCurrentForm() { }

	// RVA: 0x148944C Offset: 0x148944C VA: 0x148944C
	public void .ctor() { }
}

// Namespace: 
[CompilerGeneratedAttribute] // RVA: 0xE39F58 Offset: 0xE39F58 VA: 0xE39F58
[Serializable]
