// namespace: TMPro
// kind: class
// source: dump.cs lines 394543-394587

public class TMP_StyleSheet : ScriptableObject // TypeDefIndex: 7139
{
	// Fields
	private static TMP_StyleSheet s_Instance; // 0x0
	[SerializeField] // RVA: 0xE2391C Offset: 0xE2391C VA: 0xE2391C
	private List<TMP_Style> m_StyleList; // 0x18
	private Dictionary<int, TMP_Style> m_StyleDictionary; // 0x20

	// Properties
	public static TMP_StyleSheet instance { get; }

	// Methods

	// RVA: 0x1515AE8 Offset: 0x1515AE8 VA: 0x1515AE8
	public static TMP_StyleSheet get_instance() { }

	// RVA: 0x1515DC8 Offset: 0x1515DC8 VA: 0x1515DC8
	public static TMP_StyleSheet LoadDefaultStyleSheet() { }

	// RVA: 0x1515DCC Offset: 0x1515DCC VA: 0x1515DCC
	public static TMP_Style GetStyle(int hashCode) { }

	// RVA: 0x1515DF8 Offset: 0x1515DF8 VA: 0x1515DF8
	private TMP_Style GetStyleInternal(int hashCode) { }

	// RVA: 0x1515E78 Offset: 0x1515E78 VA: 0x1515E78
	public void UpdateStyleDictionaryKey(int old_key, int new_key) { }

	// RVA: 0x1515F54 Offset: 0x1515F54 VA: 0x1515F54
	public static void UpdateStyleSheet() { }

	// RVA: 0x1515FA4 Offset: 0x1515FA4 VA: 0x1515FA4
	public static void RefreshStyles() { }

	// RVA: 0x1515C50 Offset: 0x1515C50 VA: 0x1515C50
	private void LoadStyleDictionaryInternal() { }

	// RVA: 0x1515FC0 Offset: 0x1515FC0 VA: 0x1515FC0
	public void .ctor() { }
}

// Namespace: TMPro
[RequireComponent] // RVA: 0xE22AD8 Offset: 0xE22AD8 VA: 0xE22AD8
[RequireComponent] // RVA: 0xE22AD8 Offset: 0xE22AD8 VA: 0xE22AD8
[ExecuteAlways] // RVA: 0xE22AD8 Offset: 0xE22AD8 VA: 0xE22AD8
