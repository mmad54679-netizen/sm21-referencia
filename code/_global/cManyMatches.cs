// namespace: (global)
// kind: class
// source: dump.cs lines 452979-453137

public class cManyMatches // TypeDefIndex: 8692
{
	// Fields
	public bool running; // 0x10
	public string filePath; // 0x18
	public string summaryFilePath; // 0x20
	public bool started; // 0x28
	public int HOME; // 0x2C
	public int AWAY; // 0x30
	public int currentBatchIdx; // 0x34
	public int matchCount; // 0x38
	public List<cManyMatchesBatch> batches; // 0x40
	public byte[] attackingStyles; // 0x48
	private mmForm[] formations; // 0x50
	public Transform debugScrollArea; // 0x58
	public Transform debugVarsArea; // 0x60
	private int oldHomeAway; // 0x68
	private string titleStr; // 0x70
	private string statStr; // 0x78
	private bool dodgedFirstMatch; // 0x80
	private float numberOfMatchesPow; // 0x84
	private cManyMatches.cUseAttr[] homeAttrs; // 0x88
	private cManyMatches.cUseAttr[] awayAttrs; // 0x90
	private cManyMatches.cUseAttr[] attrs; // 0x98
	public List<int[]> testAttrPlayers; // 0xA0
	public GameObject manyMatchesObj; // 0xA8
	public bool visible; // 0xB0
	private int numElements; // 0xB4
	private bool generatedSettings; // 0xB8
	private GameObject debugSliderRow; // 0xC0
	private GameObject debugBoolRow; // 0xC8
	private GameObject debugDividerRow; // 0xD0
	private GameObject debugPrintRow; // 0xD8
	private GameObject debugPrintMultiline; // 0xE0
	private GameObject debugDropdownRow; // 0xE8
	private GameObject debugButtonRow; // 0xF0
	private Dictionary<int, Toggle> toggles; // 0xF8
	private Dictionary<int, Dropdown> dropdowns; // 0x100
	public Dictionary<int, Slider> sliders; // 0x108
	private Dictionary<int, Text> vars; // 0x110
	public int edatHomeAway; // 0x118
	private string[] edatTitles; // 0x120
	private string[][] edatNames; // 0x128
	private int[] debugThrows; // 0x130
	private int[] debugCatches; // 0x138
	private int[] debugSaves; // 0x140
	private int[] debugPost; // 0x148
	private int[] debugCepts; // 0x150
	private int[] debugFouls; // 0x158
	private int[] debugOffsides; // 0x160
	private float[][] debugForm; // 0x168
	private float debugDeadball; // 0x170
	public cManyMatches.cDebugInfo debugInfo; // 0x178
	public cManyMatches.cDebugStats debugStats; // 0x180

	// Properties
	public bool Running { get; }

	// Methods

	// RVA: 0x153F19C Offset: 0x153F19C VA: 0x153F19C
	public bool get_Running() { }

	// RVA: 0x153F1A4 Offset: 0x153F1A4 VA: 0x153F1A4
	public cInstructions Instructions(int homeAway) { }

	// RVA: 0x153F240 Offset: 0x153F240 VA: 0x153F240
	public void updateGUI() { }

	// RVA: 0x153F5D0 Offset: 0x153F5D0 VA: 0x153F5D0
	public void matchEnd() { }

	// RVA: 0x1540CEC Offset: 0x1540CEC VA: 0x1540CEC
	public void nextMatch() { }

	// RVA: 0x15411B8 Offset: 0x15411B8 VA: 0x15411B8
	public bool iterate() { }

	// RVA: 0x1540F48 Offset: 0x1540F48 VA: 0x1540F48
	public void initBatch(int homeAway = 0) { }

	// RVA: 0x154125C Offset: 0x154125C VA: 0x154125C
	public void stepThroughAttributes(int homeAway = 0, int idx = -1) { }

	// RVA: 0x1541344 Offset: 0x1541344 VA: 0x1541344
	private int findFlag(bool[] flags) { }

	// RVA: 0x1541D08 Offset: 0x1541D08 VA: 0x1541D08
	private int countFlags(bool[] arr) { }

	// RVA: 0x1541D70 Offset: 0x1541D70 VA: 0x1541D70
	public bool stepAttr(int homeAway, int idx) { }

	// RVA: 0x154139C Offset: 0x154139C VA: 0x154139C
	public void setAttr(int homeAway, int idx) { }

	// RVA: 0x1541E38 Offset: 0x1541E38 VA: 0x1541E38
	public int getSkillsIdx(int teamIdx, int teamPos) { }

	// RVA: 0x1540B08 Offset: 0x1540B08 VA: 0x1540B08
	public string genBatchTitleString() { }

	// RVA: 0x1541F2C Offset: 0x1541F2C VA: 0x1541F2C
	public string getFormStr(int formation) { }

	// RVA: 0x1542038 Offset: 0x1542038 VA: 0x1542038
	public void showManyMatches() { }

	// RVA: 0x1542118 Offset: 0x1542118 VA: 0x1542118
	private void WatchVar(string varName, string var) { }

	// RVA: 0x1542358 Offset: 0x1542358 VA: 0x1542358
	private void WatchVarMultiline(string varName, string var) { }

	// RVA: 0x154254C Offset: 0x154254C VA: 0x154254C
	private Toggle EditableBool(string varName, ref bool varUsed) { }

	// RVA: 0x1542790 Offset: 0x1542790 VA: 0x1542790
	private Toggle EditableArrayElement(string varName, ref bool varUsed, bool newArray) { }

	// RVA: 0x15429FC Offset: 0x15429FC VA: 0x15429FC
	private Dropdown EditableDropdown(string varName, string[] dropdownOptions, ref int valueUpdated) { }

	// RVA: 0x1542D94 Offset: 0x1542D94 VA: 0x1542D94
	private void EditableTitle(string text) { }

	// RVA: 0x1542EE4 Offset: 0x1542EE4 VA: 0x1542EE4
	private Button EditableButton(string buttonText, Action methodToRun) { }

	// RVA: 0x15430F4 Offset: 0x15430F4 VA: 0x15430F4
	public Slider EditableSlider(string varName, ref float varUsed, float minVal, float maxVal) { }

	// RVA: 0x153F244 Offset: 0x153F244 VA: 0x153F244
	public void UpdateRuntimeVars() { }

	// RVA: 0x1543498 Offset: 0x1543498 VA: 0x1543498
	public void updateDebugStats() { }

	// RVA: 0x1541004 Offset: 0x1541004 VA: 0x1541004
	public void resetDebugStats() { }

	// RVA: 0x1543650 Offset: 0x1543650 VA: 0x1543650
	public string debugHomeAwayStr(string label, int[] info) { }

	// RVA: 0x1543784 Offset: 0x1543784 VA: 0x1543784
	public string debugHomeAwayStrRatio(string label, int[] info0, int[] info1) { }

	// RVA: 0x153F6C0 Offset: 0x153F6C0 VA: 0x153F6C0
	public string saveDebugStats() { }

	// RVA: 0x15438B8 Offset: 0x15438B8 VA: 0x15438B8
	public void .ctor() { }

	[CompilerGeneratedAttribute] // RVA: 0xE4D5D8 Offset: 0xE4D5D8 VA: 0xE4D5D8
	// RVA: 0x15460AC Offset: 0x15460AC VA: 0x15460AC
	private void <UpdateRuntimeVars>b__65_0() { }
}

// Namespace: 
