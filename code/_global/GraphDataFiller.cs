// namespace: (global)
// kind: class
// source: dump.cs lines 433680-433748

public class GraphDataFiller : MonoBehaviour // TypeDefIndex: 8112
{
	// Fields
	public GraphChartBase GraphObject; // 0x18
	public GraphChartBase CategoryPrefab; // 0x20
	public GraphDataFiller.DocumentFormat Format; // 0x28
	public string RemoteUrl; // 0x30
	public string ParentObject; // 0x38
	public bool FillOnStart; // 0x40
	public GraphDataFiller.CategoryData[] Categories; // 0x48
	private object[] mCategoryVisualStyle; // 0x50
	private Dictionary<GraphDataFiller.DataType, GraphDataFiller.CategoryLoader> mLoaders; // 0x58
	private static Dictionary<GraphDataFiller.VectorFormat, GraphDataFiller.VectorFormatData> mVectorFormats; // 0x0
	private ChartParser mParser; // 0x60

	// Methods

	// RVA: 0x1CEE328 Offset: 0x1CEE328 VA: 0x1CEE328
	private static void .cctor() { }

	// RVA: 0x1CEE618 Offset: 0x1CEE618 VA: 0x1CEE618
	private void EnsureCreateDataTypes() { }

	// RVA: 0x1CEE32C Offset: 0x1CEE32C VA: 0x1CEE32C
	private static void CreateVectorFormats() { }

	// RVA: 0x1CEE778 Offset: 0x1CEE778 VA: 0x1CEE778
	private double ParseItem(string item, string format) { }

	// RVA: 0x1CEE8C8 Offset: 0x1CEE8C8 VA: 0x1CEE8C8
	private void LoadArrayForEachElement(GraphDataFiller.CategoryData data) { }

	// RVA: 0x1CEEC68 Offset: 0x1CEEC68 VA: 0x1CEEC68
	private void LoadObjectArray(GraphDataFiller.CategoryData data) { }

	// RVA: 0x1CEEF24 Offset: 0x1CEEF24 VA: 0x1CEEF24
	private void LoadVectorArray(GraphDataFiller.CategoryData data) { }

	// RVA: 0x1CEF21C Offset: 0x1CEF21C VA: 0x1CEF21C
	private void Start() { }

	// RVA: 0x1CEF258 Offset: 0x1CEF258 VA: 0x1CEF258
	public void Fill() { }

	// RVA: 0x1CEF288 Offset: 0x1CEF288 VA: 0x1CEF288
	public void Fill(WWWForm postData) { }

	// RVA: 0x1CEF330 Offset: 0x1CEF330 VA: 0x1CEF330
	private void LoadCategoryVisualStyle(GraphChartBase graph) { }

	// RVA: 0x1CEF4AC Offset: 0x1CEF4AC VA: 0x1CEF4AC
	private void ApplyData(string text) { }

	// RVA: 0x1CEF72C Offset: 0x1CEF72C VA: 0x1CEF72C
	private UnityWebRequest CreateRequest(WWWForm postData) { }

	[IteratorStateMachineAttribute] // RVA: 0xE4B750 Offset: 0xE4B750 VA: 0xE4B750
	// RVA: 0x1CEF2B4 Offset: 0x1CEF2B4 VA: 0x1CEF2B4
	private IEnumerator GetData(WWWForm postData) { }

	// RVA: 0x1CEF740 Offset: 0x1CEF740 VA: 0x1CEF740
	private void Update() { }

	// RVA: 0x1CEF744 Offset: 0x1CEF744 VA: 0x1CEF744
	public void .ctor() { }
}

// Namespace: 
[Serializable]
