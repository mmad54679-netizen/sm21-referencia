// namespace: (global)
// kind: class
// source: dump.cs lines 457516-457586

public class debugCommentary : MonoBehaviour // TypeDefIndex: 8828
{
	// Fields
	public GameObject toggle; // 0x18
	public int actionIdx; // 0x20
	public int textIdx; // 0x24
	private cCommentary commentary; // 0x28
	private int gCommStringIdx; // 0x30
	private List<GameObject> toggles; // 0x38
	public bool copyFlags; // 0x40
	public debugCommentary.cCommEdit[] commEdits; // 0x48
	private static string[] gCommflagButtonsSave; // 0x0
	private static string[] gCommflagButtonsGoal; // 0x8
	private static string[] gCommflagButtonsShot; // 0x10
	public static string[] gCommflagButtonsMiss; // 0x18
	private static string[] gCommflagButtonsPass; // 0x20
	private static string[] gCommflagButtonsFoul; // 0x28

	// Methods

	// RVA: 0x22A4C14 Offset: 0x22A4C14 VA: 0x22A4C14
	private void Start() { }

	// RVA: 0x22A4E00 Offset: 0x22A4E00 VA: 0x22A4E00
	public void setAction(int idx) { }

	// RVA: 0x22A4F98 Offset: 0x22A4F98 VA: 0x22A4F98
	public void setString() { }

	// RVA: 0x22A4C6C Offset: 0x22A4C6C VA: 0x22A4C6C
	public void makeToggleArray(string[] names, List<GameObject> lst) { }

	// RVA: 0x22A50C4 Offset: 0x22A50C4 VA: 0x22A50C4
	public void setToggleFlags(int flags, int mask, List<GameObject> lst) { }

	// RVA: 0x22A51EC Offset: 0x22A51EC VA: 0x22A51EC
	private GameObject makeToggle(string name, Vector3 pos) { }

	// RVA: 0x22A53AC Offset: 0x22A53AC VA: 0x22A53AC
	public void HandleToggleEvent(bool tf) { }

	// RVA: 0x22A5578 Offset: 0x22A5578 VA: 0x22A5578
	public void nextAction() { }

	// RVA: 0x22A55B0 Offset: 0x22A55B0 VA: 0x22A55B0
	public void prevAction() { }

	// RVA: 0x22A55EC Offset: 0x22A55EC VA: 0x22A55EC
	public void nextString() { }

	// RVA: 0x22A5654 Offset: 0x22A5654 VA: 0x22A5654
	public void prevString() { }

	// RVA: 0x22A56C0 Offset: 0x22A56C0 VA: 0x22A56C0
	public void saveComm() { }

	// RVA: 0x22A5AF4 Offset: 0x22A5AF4 VA: 0x22A5AF4
	public void makeComm() { }

	// RVA: 0x22A617C Offset: 0x22A617C VA: 0x22A617C
	public void .ctor() { }

	// RVA: 0x22A656C Offset: 0x22A656C VA: 0x22A656C
	private static void .cctor() { }

	[CompilerGeneratedAttribute] // RVA: 0xE4D5E8 Offset: 0xE4D5E8 VA: 0xE4D5E8
	// RVA: 0x22A73A0 Offset: 0x22A73A0 VA: 0x22A73A0
	private void <makeToggle>b__11_0(bool tf) { }
}

// Namespace: 
