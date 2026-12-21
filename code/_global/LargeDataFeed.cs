// namespace: (global)
// kind: class
// source: dump.cs lines 434520-434580

public class LargeDataFeed : MonoBehaviour, IComparer<DoubleVector2> // TypeDefIndex: 8141
{
	// Fields
	public string Category; // 0x18
	public int DownSampleToPoints; // 0x20
	private List<DoubleVector2> mData; // 0x28
	private double pageSize; // 0x30
	private double currentPagePosition; // 0x38
	private double currentZoom; // 0x40
	private GraphChartBase graph; // 0x48
	private double mCurrentPageSizeFactor; // 0x50

	// Properties
	private double PageSizeFactor { get; }

	// Methods

	// RVA: 0x168A5E0 Offset: 0x168A5E0 VA: 0x168A5E0
	private void Start() { }

	// RVA: 0x168A63C Offset: 0x168A63C VA: 0x168A63C
	private void SetInitialData() { }

	// RVA: 0x168A800 Offset: 0x168A800 VA: 0x168A800
	private bool VerifySorted(List<DoubleVector2> data) { }

	// RVA: 0x168A8D8 Offset: 0x168A8D8 VA: 0x168A8D8
	public void AppendPointRealtime(double x, double y, double slideTime = 0) { }

	// RVA: 0x168A764 Offset: 0x168A764 VA: 0x168A764
	public void SetData(List<DoubleVector2> data) { }

	// RVA: 0x168AB8C Offset: 0x168AB8C VA: 0x168AB8C
	private int FindClosestIndex(double position) { }

	// RVA: 0x168AC24 Offset: 0x168AC24 VA: 0x168AC24
	private double get_PageSizeFactor() { }

	// RVA: 0x168AC54 Offset: 0x168AC54 VA: 0x168AC54
	private void findPointsForPage(double position, out int start, out int end) { }

	// RVA: 0x168AD94 Offset: 0x168AD94 VA: 0x168AD94
	public void Update() { }

	// RVA: 0x168AE94 Offset: 0x168AE94 VA: 0x168AE94
	private void LoadWithoutDownSampling(int start, int end) { }

	// RVA: 0x168AFA8 Offset: 0x168AFA8 VA: 0x168AFA8
	private void LoadWithDownSampling(int start, int end) { }

	// RVA: 0x168AA4C Offset: 0x168AA4C VA: 0x168AA4C
	private void LoadPage(double pagePosition) { }

	// RVA: 0x168B1CC Offset: 0x168B1CC VA: 0x168B1CC Slot: 4
	public int Compare(DoubleVector2 x, DoubleVector2 y) { }

	// RVA: 0x168B1D8 Offset: 0x168B1D8 VA: 0x168B1D8
	public void .ctor() { }
}

// Namespace: 
