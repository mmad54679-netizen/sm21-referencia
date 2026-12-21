// namespace: (global)
// kind: class
// source: dump.cs lines 534283-534590

public class TacticsInstructionsScreen : MonoBehaviour // TypeDefIndex: 10502
{
	// Fields
	public static TacticsInstructionsScreen Instance; // 0x0
	private GameObject rolesContainer; // 0x18
	private Dropdown captainDropdown; // 0x20
	private Dropdown penaltyDropdown; // 0x28
	private Dropdown freeKickLeftDropdown; // 0x30
	private Dropdown freeKickRightDropdown; // 0x38
	private Dropdown cornerLeftDropdown; // 0x40
	private Dropdown cornerRightDropdown; // 0x48
	private List<string> playerNames; // 0x50
	private List<PlayerAttributes> playerAttributes; // 0x58
	private GameObject generalInstructionContainer; // 0x60
	private Dropdown widthDropdown; // 0x68
	private Dropdown mentalityDropdown; // 0x70
	private Dropdown tempoDropdown; // 0x78
	private Dropdown creativityDropdown; // 0x80
	private GameObject attackingContainer; // 0x88
	private Dropdown passingDropdown; // 0x90
	private Dropdown attStyleDropdown; // 0x98
	private Dropdown forwardsDropdown; // 0xA0
	private Dropdown wingersDropdown; // 0xA8
	private Dropdown midfieldDropdown; // 0xB0
	private GameObject defenceContainer; // 0xB8
	private Dropdown pressingDropdown; // 0xC0
	private Dropdown tacklingDropdown; // 0xC8
	private Dropdown backlineDropdown; // 0xD0
	private bool initialised; // 0xD8
	public GameObject TacticsScreenPitch; // 0xE0
	public GameObject BottomBar; // 0xE8

	// Methods

	// RVA: 0x126527C Offset: 0x126527C VA: 0x126527C
	private void Awake() { }

	// RVA: 0x12652D0 Offset: 0x12652D0 VA: 0x12652D0
	private void Start() { }

	// RVA: 0x1265908 Offset: 0x1265908 VA: 0x1265908
	public void SwitchTab(TacticsInstructionsScreen.TeamInstructionTabs selectedTab) { }

	// RVA: 0x126158C Offset: 0x126158C VA: 0x126158C
	public void InitInsructionScreen() { }

	// RVA: 0x1265E18 Offset: 0x1265E18 VA: 0x1265E18
	private void InitDropdowns() { }

	// RVA: 0x1269134 Offset: 0x1269134 VA: 0x1269134
	private void PlayerInstructionRoleChange(TacticsController.TacticsInstructionRole role, int lineupIndex) { }

	// RVA: 0x1269504 Offset: 0x1269504 VA: 0x1269504
	private void UpdatePitchInstructions() { }

	// RVA: 0x126789C Offset: 0x126789C VA: 0x126789C
	private void UpdatePitchDisplay() { }

	// RVA: 0x1265300 Offset: 0x1265300 VA: 0x1265300
	public void UpdatePitchCircles() { }

	// RVA: 0x1269968 Offset: 0x1269968 VA: 0x1269968
	private void SetDropdownBlocker() { }

	// RVA: 0x1269A4C Offset: 0x1269A4C VA: 0x1269A4C
	private byte GetDropDownAttribute(TacticsController.TacticsInstructionRole role) { }

	// RVA: 0x1269A7C Offset: 0x1269A7C VA: 0x1269A7C
	private void PopulateInstructionRoleRatings(TacticsController.TacticsInstructionRole role, GameObject dropDownList) { }

	// RVA: 0x1269C34 Offset: 0x1269C34 VA: 0x1269C34
	private void ClearAllRoleDropdowns() { }

	// RVA: 0x1266894 Offset: 0x1266894 VA: 0x1266894
	private void PopulateRoleDropdowns() { }

	// RVA: 0x1266F90 Offset: 0x1266F90 VA: 0x1266F90
	private void PopulateGeneralDropdowns() { }

	// RVA: 0x12672C8 Offset: 0x12672C8 VA: 0x12672C8
	private void PopulateAttackingDropdowns() { }

	// RVA: 0x1267600 Offset: 0x1267600 VA: 0x1267600
	private void PopulateDefenceDropdowns() { }

	// RVA: 0x1264064 Offset: 0x1264064 VA: 0x1264064
	public void UpdateRoleDropdowns() { }

	// RVA: 0x1269CB0 Offset: 0x1269CB0 VA: 0x1269CB0
	public void UpdateGeneralAttDefDropdowns() { }

	// RVA: 0x1269FA4 Offset: 0x1269FA4 VA: 0x1269FA4
	public void .ctor() { }

	[CompilerGeneratedAttribute] // RVA: 0xE5FADC Offset: 0xE5FADC VA: 0xE5FADC
	// RVA: 0x126A03C Offset: 0x126A03C VA: 0x126A03C
	private void <InitInsructionScreen>b__32_0() { }

	[CompilerGeneratedAttribute] // RVA: 0xE5FAEC Offset: 0xE5FAEC VA: 0xE5FAEC
	// RVA: 0x126A044 Offset: 0x126A044 VA: 0x126A044
	private void <InitInsructionScreen>b__32_1() { }

	[CompilerGeneratedAttribute] // RVA: 0xE5FAFC Offset: 0xE5FAFC VA: 0xE5FAFC
	// RVA: 0x126A04C Offset: 0x126A04C VA: 0x126A04C
	private void <InitInsructionScreen>b__32_2() { }

	[CompilerGeneratedAttribute] // RVA: 0xE5FB0C Offset: 0xE5FB0C VA: 0xE5FB0C
	// RVA: 0x126A054 Offset: 0x126A054 VA: 0x126A054
	private void <InitInsructionScreen>b__32_3() { }

	[CompilerGeneratedAttribute] // RVA: 0xE5FB1C Offset: 0xE5FB1C VA: 0xE5FB1C
	// RVA: 0x126A05C Offset: 0x126A05C VA: 0x126A05C
	private void <InitInsructionScreen>b__32_4(int player) { }

	[CompilerGeneratedAttribute] // RVA: 0xE5FB2C Offset: 0xE5FB2C VA: 0xE5FB2C
	// RVA: 0x126A0F8 Offset: 0x126A0F8 VA: 0x126A0F8
	private void <InitInsructionScreen>b__32_5(int player) { }

	[CompilerGeneratedAttribute] // RVA: 0xE5FB3C Offset: 0xE5FB3C VA: 0xE5FB3C
	// RVA: 0x126A194 Offset: 0x126A194 VA: 0x126A194
	private void <InitDropdowns>b__33_0(int <p0>) { }

	[CompilerGeneratedAttribute] // RVA: 0xE5FB4C Offset: 0xE5FB4C VA: 0xE5FB4C
	// RVA: 0x126A1B4 Offset: 0x126A1B4 VA: 0x126A1B4
	private void <InitDropdowns>b__33_1(int <p0>) { }

	[CompilerGeneratedAttribute] // RVA: 0xE5FB5C Offset: 0xE5FB5C VA: 0xE5FB5C
	// RVA: 0x126A1D8 Offset: 0x126A1D8 VA: 0x126A1D8
	private void <InitDropdowns>b__33_2(int <p0>) { }

	[CompilerGeneratedAttribute] // RVA: 0xE5FB6C Offset: 0xE5FB6C VA: 0xE5FB6C
	// RVA: 0x126A1FC Offset: 0x126A1FC VA: 0x126A1FC
	private void <InitDropdowns>b__33_3(int <p0>) { }

	[CompilerGeneratedAttribute] // RVA: 0xE5FB7C Offset: 0xE5FB7C VA: 0xE5FB7C
	// RVA: 0x126A220 Offset: 0x126A220 VA: 0x126A220
	private void <InitDropdowns>b__33_4(int <p0>) { }

	[CompilerGeneratedAttribute] // RVA: 0xE5FB8C Offset: 0xE5FB8C VA: 0xE5FB8C
	// RVA: 0x126A244 Offset: 0x126A244 VA: 0x126A244
	private void <InitDropdowns>b__33_5(int <p0>) { }

	[CompilerGeneratedAttribute] // RVA: 0xE5FB9C Offset: 0xE5FB9C VA: 0xE5FB9C
	// RVA: 0x126A268 Offset: 0x126A268 VA: 0x126A268
	private void <InitDropdowns>b__33_6() { }

	[CompilerGeneratedAttribute] // RVA: 0xE5FBAC Offset: 0xE5FBAC VA: 0xE5FBAC
	// RVA: 0x126A2F4 Offset: 0x126A2F4 VA: 0x126A2F4
	private void <InitDropdowns>b__33_7() { }

	[CompilerGeneratedAttribute] // RVA: 0xE5FBBC Offset: 0xE5FBBC VA: 0xE5FBBC
	// RVA: 0x126A380 Offset: 0x126A380 VA: 0x126A380
	private void <InitDropdowns>b__33_8() { }

	[CompilerGeneratedAttribute] // RVA: 0xE5FBCC Offset: 0xE5FBCC VA: 0xE5FBCC
	// RVA: 0x126A40C Offset: 0x126A40C VA: 0x126A40C
	private void <InitDropdowns>b__33_9() { }

	[CompilerGeneratedAttribute] // RVA: 0xE5FBDC Offset: 0xE5FBDC VA: 0xE5FBDC
	// RVA: 0x126A498 Offset: 0x126A498 VA: 0x126A498
	private void <InitDropdowns>b__33_10() { }

	[CompilerGeneratedAttribute] // RVA: 0xE5FBEC Offset: 0xE5FBEC VA: 0xE5FBEC
	// RVA: 0x126A524 Offset: 0x126A524 VA: 0x126A524
	private void <InitDropdowns>b__33_11() { }

	[CompilerGeneratedAttribute] // RVA: 0xE5FBFC Offset: 0xE5FBFC VA: 0xE5FBFC
	// RVA: 0x126A5B0 Offset: 0x126A5B0 VA: 0x126A5B0
	private void <InitDropdowns>b__33_12(int <p0>) { }

	[CompilerGeneratedAttribute] // RVA: 0xE5FC0C Offset: 0xE5FC0C VA: 0xE5FC0C
	// RVA: 0x126A680 Offset: 0x126A680 VA: 0x126A680
	private void <InitDropdowns>b__33_13(int <p0>) { }

	[CompilerGeneratedAttribute] // RVA: 0xE5FC1C Offset: 0xE5FC1C VA: 0xE5FC1C
	// RVA: 0x126A750 Offset: 0x126A750 VA: 0x126A750
	private void <InitDropdowns>b__33_14(int <p0>) { }

	[CompilerGeneratedAttribute] // RVA: 0xE5FC2C Offset: 0xE5FC2C VA: 0xE5FC2C
	// RVA: 0x126A820 Offset: 0x126A820 VA: 0x126A820
	private void <InitDropdowns>b__33_15(int <p0>) { }

	[CompilerGeneratedAttribute] // RVA: 0xE5FC3C Offset: 0xE5FC3C VA: 0xE5FC3C
	// RVA: 0x126A8F0 Offset: 0x126A8F0 VA: 0x126A8F0
	private void <InitDropdowns>b__33_16() { }

	[CompilerGeneratedAttribute] // RVA: 0xE5FC4C Offset: 0xE5FC4C VA: 0xE5FC4C
	// RVA: 0x126A8F4 Offset: 0x126A8F4 VA: 0x126A8F4
	private void <InitDropdowns>b__33_17() { }

	[CompilerGeneratedAttribute] // RVA: 0xE5FC5C Offset: 0xE5FC5C VA: 0xE5FC5C
	// RVA: 0x126A8F8 Offset: 0x126A8F8 VA: 0x126A8F8
	private void <InitDropdowns>b__33_18() { }

	[CompilerGeneratedAttribute] // RVA: 0xE5FC6C Offset: 0xE5FC6C VA: 0xE5FC6C
	// RVA: 0x126A8FC Offset: 0x126A8FC VA: 0x126A8FC
	private void <InitDropdowns>b__33_19() { }

	[CompilerGeneratedAttribute] // RVA: 0xE5FC7C Offset: 0xE5FC7C VA: 0xE5FC7C
	// RVA: 0x126A900 Offset: 0x126A900 VA: 0x126A900
	private void <InitDropdowns>b__33_20(int <p0>) { }

	[CompilerGeneratedAttribute] // RVA: 0xE5FC8C Offset: 0xE5FC8C VA: 0xE5FC8C
	// RVA: 0x126A9D0 Offset: 0x126A9D0 VA: 0x126A9D0
	private void <InitDropdowns>b__33_21(int <p0>) { }

	[CompilerGeneratedAttribute] // RVA: 0xE5FC9C Offset: 0xE5FC9C VA: 0xE5FC9C
	// RVA: 0x126AAA0 Offset: 0x126AAA0 VA: 0x126AAA0
	private void <InitDropdowns>b__33_22(int <p0>) { }

	[CompilerGeneratedAttribute] // RVA: 0xE5FCAC Offset: 0xE5FCAC VA: 0xE5FCAC
	// RVA: 0x126AB70 Offset: 0x126AB70 VA: 0x126AB70
	private void <InitDropdowns>b__33_23(int <p0>) { }

	[CompilerGeneratedAttribute] // RVA: 0xE5FCBC Offset: 0xE5FCBC VA: 0xE5FCBC
	// RVA: 0x126AC40 Offset: 0x126AC40 VA: 0x126AC40
	private void <InitDropdowns>b__33_24() { }

	[CompilerGeneratedAttribute] // RVA: 0xE5FCCC Offset: 0xE5FCCC VA: 0xE5FCCC
	// RVA: 0x126AC44 Offset: 0x126AC44 VA: 0x126AC44
	private void <InitDropdowns>b__33_25() { }

	[CompilerGeneratedAttribute] // RVA: 0xE5FCDC Offset: 0xE5FCDC VA: 0xE5FCDC
	// RVA: 0x126AC48 Offset: 0x126AC48 VA: 0x126AC48
	private void <InitDropdowns>b__33_26() { }

	[CompilerGeneratedAttribute] // RVA: 0xE5FCEC Offset: 0xE5FCEC VA: 0xE5FCEC
	// RVA: 0x126AC4C Offset: 0x126AC4C VA: 0x126AC4C
	private void <InitDropdowns>b__33_27() { }

	[CompilerGeneratedAttribute] // RVA: 0xE5FCFC Offset: 0xE5FCFC VA: 0xE5FCFC
	// RVA: 0x126AC50 Offset: 0x126AC50 VA: 0x126AC50
	private void <InitDropdowns>b__33_28(int <p0>) { }

	[CompilerGeneratedAttribute] // RVA: 0xE5FD0C Offset: 0xE5FD0C VA: 0xE5FD0C
	// RVA: 0x126AD20 Offset: 0x126AD20 VA: 0x126AD20
	private void <InitDropdowns>b__33_29(int <p0>) { }

	[CompilerGeneratedAttribute] // RVA: 0xE5FD1C Offset: 0xE5FD1C VA: 0xE5FD1C
	// RVA: 0x126ADF0 Offset: 0x126ADF0 VA: 0x126ADF0
	private void <InitDropdowns>b__33_30(int <p0>) { }

	[CompilerGeneratedAttribute] // RVA: 0xE5FD2C Offset: 0xE5FD2C VA: 0xE5FD2C
	// RVA: 0x126AEC0 Offset: 0x126AEC0 VA: 0x126AEC0
	private void <InitDropdowns>b__33_31() { }

	[CompilerGeneratedAttribute] // RVA: 0xE5FD3C Offset: 0xE5FD3C VA: 0xE5FD3C
	// RVA: 0x126AEC4 Offset: 0x126AEC4 VA: 0x126AEC4
	private void <InitDropdowns>b__33_32() { }

	[CompilerGeneratedAttribute] // RVA: 0xE5FD4C Offset: 0xE5FD4C VA: 0xE5FD4C
	// RVA: 0x126AEC8 Offset: 0x126AEC8 VA: 0x126AEC8
	private void <InitDropdowns>b__33_33() { }

	[CompilerGeneratedAttribute] // RVA: 0xE5FD5C Offset: 0xE5FD5C VA: 0xE5FD5C
	// RVA: 0x126AECC Offset: 0x126AECC VA: 0x126AECC
	private void <PopulateGeneralDropdowns>b__43_0(string i) { }

	[CompilerGeneratedAttribute] // RVA: 0xE5FD6C Offset: 0xE5FD6C VA: 0xE5FD6C
	// RVA: 0x126AFA0 Offset: 0x126AFA0 VA: 0x126AFA0
	private void <PopulateGeneralDropdowns>b__43_1(string i) { }

	[CompilerGeneratedAttribute] // RVA: 0xE5FD7C Offset: 0xE5FD7C VA: 0xE5FD7C
	// RVA: 0x126B074 Offset: 0x126B074 VA: 0x126B074
	private void <PopulateGeneralDropdowns>b__43_2(string i) { }

	[CompilerGeneratedAttribute] // RVA: 0xE5FD8C Offset: 0xE5FD8C VA: 0xE5FD8C
	// RVA: 0x126B148 Offset: 0x126B148 VA: 0x126B148
	private void <PopulateGeneralDropdowns>b__43_3(string i) { }

	[CompilerGeneratedAttribute] // RVA: 0xE5FD9C Offset: 0xE5FD9C VA: 0xE5FD9C
	// RVA: 0x126B21C Offset: 0x126B21C VA: 0x126B21C
	private void <PopulateAttackingDropdowns>b__44_0(string i) { }

	[CompilerGeneratedAttribute] // RVA: 0xE5FDAC Offset: 0xE5FDAC VA: 0xE5FDAC
	// RVA: 0x126B2F0 Offset: 0x126B2F0 VA: 0x126B2F0
	private void <PopulateAttackingDropdowns>b__44_1(string i) { }

	[CompilerGeneratedAttribute] // RVA: 0xE5FDBC Offset: 0xE5FDBC VA: 0xE5FDBC
	// RVA: 0x126B3C4 Offset: 0x126B3C4 VA: 0x126B3C4
	private void <PopulateAttackingDropdowns>b__44_2(string i) { }

	[CompilerGeneratedAttribute] // RVA: 0xE5FDCC Offset: 0xE5FDCC VA: 0xE5FDCC
	// RVA: 0x126B498 Offset: 0x126B498 VA: 0x126B498
	private void <PopulateAttackingDropdowns>b__44_3(string i) { }

	[CompilerGeneratedAttribute] // RVA: 0xE5FDDC Offset: 0xE5FDDC VA: 0xE5FDDC
	// RVA: 0x126B56C Offset: 0x126B56C VA: 0x126B56C
	private void <PopulateDefenceDropdowns>b__45_0(string i) { }

	[CompilerGeneratedAttribute] // RVA: 0xE5FDEC Offset: 0xE5FDEC VA: 0xE5FDEC
	// RVA: 0x126B640 Offset: 0x126B640 VA: 0x126B640
	private void <PopulateDefenceDropdowns>b__45_1(string i) { }

	[CompilerGeneratedAttribute] // RVA: 0xE5FDFC Offset: 0xE5FDFC VA: 0xE5FDFC
	// RVA: 0x126B714 Offset: 0x126B714 VA: 0x126B714
	private void <PopulateDefenceDropdowns>b__45_2(string i) { }

	[CompilerGeneratedAttribute] // RVA: 0xE5FE0C Offset: 0xE5FE0C VA: 0xE5FE0C
	// RVA: 0x126B7E8 Offset: 0x126B7E8 VA: 0x126B7E8
	private void <UpdateRoleDropdowns>b__46_0(int player) { }

	[CompilerGeneratedAttribute] // RVA: 0xE5FE1C Offset: 0xE5FE1C VA: 0xE5FE1C
	// RVA: 0x126B884 Offset: 0x126B884 VA: 0x126B884
	private void <UpdateRoleDropdowns>b__46_1(int player) { }
}

// Namespace: 
