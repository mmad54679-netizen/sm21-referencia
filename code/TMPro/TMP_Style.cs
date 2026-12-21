// namespace: TMPro
// kind: class
// source: dump.cs lines 394484-394542

public class TMP_Style // TypeDefIndex: 7138
{
	// Fields
	[SerializeField] // RVA: 0xE238BC Offset: 0xE238BC VA: 0xE238BC
	private string m_Name; // 0x10
	[SerializeField] // RVA: 0xE238CC Offset: 0xE238CC VA: 0xE238CC
	private int m_HashCode; // 0x18
	[SerializeField] // RVA: 0xE238DC Offset: 0xE238DC VA: 0xE238DC
	private string m_OpeningDefinition; // 0x20
	[SerializeField] // RVA: 0xE238EC Offset: 0xE238EC VA: 0xE238EC
	private string m_ClosingDefinition; // 0x28
	[SerializeField] // RVA: 0xE238FC Offset: 0xE238FC VA: 0xE238FC
	private int[] m_OpeningTagArray; // 0x30
	[SerializeField] // RVA: 0xE2390C Offset: 0xE2390C VA: 0xE2390C
	private int[] m_ClosingTagArray; // 0x38

	// Properties
	public string name { get; set; }
	public int hashCode { get; set; }
	public string styleOpeningDefinition { get; }
	public string styleClosingDefinition { get; }
	public int[] styleOpeningTagArray { get; }
	public int[] styleClosingTagArray { get; }

	// Methods

	// RVA: 0x15158F0 Offset: 0x15158F0 VA: 0x15158F0
	public string get_name() { }

	// RVA: 0x15158F8 Offset: 0x15158F8 VA: 0x15158F8
	public void set_name(string value) { }

	// RVA: 0x1515934 Offset: 0x1515934 VA: 0x1515934
	public int get_hashCode() { }

	// RVA: 0x151593C Offset: 0x151593C VA: 0x151593C
	public void set_hashCode(int value) { }

	// RVA: 0x1515950 Offset: 0x1515950 VA: 0x1515950
	public string get_styleOpeningDefinition() { }

	// RVA: 0x1515958 Offset: 0x1515958 VA: 0x1515958
	public string get_styleClosingDefinition() { }

	// RVA: 0x1515960 Offset: 0x1515960 VA: 0x1515960
	public int[] get_styleOpeningTagArray() { }

	// RVA: 0x1515968 Offset: 0x1515968 VA: 0x1515968
	public int[] get_styleClosingTagArray() { }

	// RVA: 0x1515970 Offset: 0x1515970 VA: 0x1515970
	public void RefreshStyle() { }

	// RVA: 0x1515AE0 Offset: 0x1515AE0 VA: 0x1515AE0
	public void .ctor() { }
}

// Namespace: TMPro
[Serializable]
