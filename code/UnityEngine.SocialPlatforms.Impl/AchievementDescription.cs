// namespace: UnityEngine.SocialPlatforms.Impl
// kind: class
// source: dump.cs lines 295169-295222

public class AchievementDescription : IAchievementDescription // TypeDefIndex: 4660
{
	// Fields
	private string m_Title; // 0x10
	private Texture2D m_Image; // 0x18
	private string m_AchievedDescription; // 0x20
	private string m_UnachievedDescription; // 0x28
	private bool m_Hidden; // 0x30
	private int m_Points; // 0x34
	[CompilerGeneratedAttribute] // RVA: 0xDDFA6C Offset: 0xDDFA6C VA: 0xDDFA6C
	[DebuggerBrowsableAttribute] // RVA: 0xDDFA6C Offset: 0xDDFA6C VA: 0xDDFA6C
	private string <id>k__BackingField; // 0x38

	// Properties
	public string id { get; set; }
	public string title { get; }
	public string achievedDescription { get; }
	public string unachievedDescription { get; }
	public bool hidden { get; }
	public int points { get; }

	// Methods

	// RVA: 0x2BBDABC Offset: 0x2BBDABC VA: 0x2BBDABC
	public void .ctor(string id, string title, Texture2D image, string achievedDescription, string unachievedDescription, bool hidden, int points) { }

	// RVA: 0x2BBDB2C Offset: 0x2BBDB2C VA: 0x2BBDB2C Slot: 3
	public override string ToString() { }

	[CompilerGeneratedAttribute] // RVA: 0xDDFC10 Offset: 0xDDFC10 VA: 0xDDFC10
	// RVA: 0x2BBDE04 Offset: 0x2BBDE04 VA: 0x2BBDE04 Slot: 4
	public string get_id() { }

	[CompilerGeneratedAttribute] // RVA: 0xDDFC20 Offset: 0xDDFC20 VA: 0xDDFC20
	// RVA: 0x2BBDE0C Offset: 0x2BBDE0C VA: 0x2BBDE0C Slot: 5
	public void set_id(string value) { }

	// RVA: 0x2BBDDDC Offset: 0x2BBDDDC VA: 0x2BBDDDC Slot: 6
	public string get_title() { }

	// RVA: 0x2BBDDE4 Offset: 0x2BBDDE4 VA: 0x2BBDDE4 Slot: 7
	public string get_achievedDescription() { }

	// RVA: 0x2BBDDEC Offset: 0x2BBDDEC VA: 0x2BBDDEC Slot: 8
	public string get_unachievedDescription() { }

	// RVA: 0x2BBDDFC Offset: 0x2BBDDFC VA: 0x2BBDDFC Slot: 9
	public bool get_hidden() { }

	// RVA: 0x2BBDDF4 Offset: 0x2BBDDF4 VA: 0x2BBDDF4 Slot: 10
	public int get_points() { }
}

// Namespace: UnityEngine.SocialPlatforms.Impl
