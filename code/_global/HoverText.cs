// namespace: (global)
// kind: class
// source: dump.cs lines 434336-434380

public class HoverText : MonoBehaviour // TypeDefIndex: 8133
{
	// Fields
	public Text TextPrefab; // 0x18
	public int FontSize; // 0x20
	public Vector3 TextOffset; // 0x24
	private int fractionDigits; // 0x30
	private AnyChart mChart; // 0x38
	private List<Text> mItems; // 0x40
	private List<CharItemEffectController> mRemoved; // 0x48

	// Methods

	// RVA: 0x13FB968 Offset: 0x13FB968 VA: 0x13FB968
	private void Start() { }

	// RVA: 0x13FBBB4 Offset: 0x13FBBB4 VA: 0x13FBBB4
	private void NonHover() { }

	// RVA: 0x13FBE10 Offset: 0x13FBE10 VA: 0x13FBE10
	private void Update() { }

	[IteratorStateMachineAttribute] // RVA: 0xE4B814 Offset: 0xE4B814 VA: 0xE4B814
	// RVA: 0x13FBF08 Offset: 0x13FBF08 VA: 0x13FBF08
	private IEnumerator SelectText(Text text) { }

	// RVA: 0x13FBC5C Offset: 0x13FBC5C VA: 0x13FBC5C
	private void RemoveText(Text text) { }

	// RVA: 0x13FBFA4 Offset: 0x13FBFA4 VA: 0x13FBFA4
	private void PopText(string data, Vector3 position, bool worldPositionStays) { }

	// RVA: 0x13FC378 Offset: 0x13FC378 VA: 0x13FC378
	private void BarHover(BarChart.BarEventArgs args) { }

	// RVA: 0x13FC41C Offset: 0x13FC41C VA: 0x13FC41C
	private void GraphHover(GraphChartBase.GraphEventArgs args) { }

	// RVA: 0x13FC538 Offset: 0x13FC538 VA: 0x13FC538
	public void .ctor() { }
}

// Namespace: 
[CompilerGeneratedAttribute] // RVA: 0xE38E78 Offset: 0xE38E78 VA: 0xE38E78
[Serializable]
