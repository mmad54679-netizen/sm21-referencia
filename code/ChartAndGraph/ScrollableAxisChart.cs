// namespace: ChartAndGraph
// kind: class
// source: dump.cs lines 581496-581692

public abstract class ScrollableAxisChart : AxisChart // TypeDefIndex: 11741
{
	// Fields
	private GameObject mMask; // 0xD8
	private Nullable<Vector2> mLastPosition; // 0xE0
	private GraphicRaycaster mCaster; // 0xF0
	protected Dictionary<string, Dictionary<int, BillboardText>> mTexts; // 0xF8
	protected HashSet<BillboardText> mActiveTexts; // 0x100
	[HideInInspector] // RVA: 0xE4AA60 Offset: 0xE4AA60 VA: 0xE4AA60
	[SerializeField] // RVA: 0xE4AA60 Offset: 0xE4AA60 VA: 0xE4AA60
	protected bool autoScrollHorizontally; // 0x108
	[HideInInspector] // RVA: 0xE4AA98 Offset: 0xE4AA98 VA: 0xE4AA98
	[SerializeField] // RVA: 0xE4AA98 Offset: 0xE4AA98 VA: 0xE4AA98
	protected bool scrollable; // 0x109
	[HideInInspector] // RVA: 0xE4AAD0 Offset: 0xE4AAD0 VA: 0xE4AAD0
	[SerializeField] // RVA: 0xE4AAD0 Offset: 0xE4AAD0 VA: 0xE4AAD0
	protected double horizontalScrolling; // 0x110
	[HideInInspector] // RVA: 0xE4AB08 Offset: 0xE4AB08 VA: 0xE4AB08
	[SerializeField] // RVA: 0xE4AB08 Offset: 0xE4AB08 VA: 0xE4AB08
	protected bool autoScrollVertically; // 0x118
	[HideInInspector] // RVA: 0xE4AB40 Offset: 0xE4AB40 VA: 0xE4AB40
	[SerializeField] // RVA: 0xE4AB40 Offset: 0xE4AB40 VA: 0xE4AB40
	protected double verticalScrolling; // 0x120
	public UnityEvent MousePan; // 0x128
	[SerializeField] // RVA: 0xE4AB78 Offset: 0xE4AB78 VA: 0xE4AB78
	private bool horizontalPanning; // 0x130
	[SerializeField] // RVA: 0xE4AB88 Offset: 0xE4AB88 VA: 0xE4AB88
	private bool verticalPanning; // 0x131

	// Properties
	public ScrollableChartData ScrollableData { get; }
	public bool AutoScrollHorizontally { get; set; }
	public bool Scrollable { get; set; }
	public double HorizontalScrolling { get; set; }
	public bool AutoScrollVertically { get; set; }
	public double VerticalScrolling { get; set; }
	private Vector3 PointShift { get; }
	public bool HorizontalPanning { get; set; }
	public bool VerticalPanning { get; set; }

	// Methods

	// RVA: 0x15E8874 Offset: 0x15E8874 VA: 0x15E8874
	public ScrollableChartData get_ScrollableData() { }

	// RVA: 0x15E8904 Offset: 0x15E8904 VA: 0x15E8904
	public bool get_AutoScrollHorizontally() { }

	// RVA: 0x15E890C Offset: 0x15E890C VA: 0x15E890C
	public void set_AutoScrollHorizontally(bool value) { }

	// RVA: 0x15E8924 Offset: 0x15E8924 VA: 0x15E8924 Slot: 51
	protected override void Update() { }

	// RVA: 0x15E8C3C Offset: 0x15E8C3C VA: 0x15E8C3C Slot: 61
	public override void GenerateRealtime() { }

	// RVA: 0x15E8C90 Offset: 0x15E8C90 VA: 0x15E8C90 Slot: 45
	protected override double GetScrollOffset(int axis) { }

	// RVA: 0x15E8D7C Offset: 0x15E8D7C VA: 0x15E8D7C
	protected void AddBillboardText(string cat, int index, BillboardText text) { }

	// RVA: 0x15E8F50 Offset: 0x15E8F50 VA: 0x15E8F50
	protected void ClearBillboard() { }

	// RVA: 0x15E8FA8 Offset: 0x15E8FA8 VA: 0x15E8FA8
	protected void ClearBillboardCategories() { }

	// RVA: 0x15E90BC Offset: 0x15E90BC VA: 0x15E90BC
	public bool get_Scrollable() { }

	// RVA: 0x15E90C4 Offset: 0x15E90C4 VA: 0x15E90C4
	public void set_Scrollable(bool value) { }

	// RVA: 0x15E90DC Offset: 0x15E90DC VA: 0x15E90DC
	public double get_HorizontalScrolling() { }

	// RVA: 0x15E90E4 Offset: 0x15E90E4 VA: 0x15E90E4
	public void set_HorizontalScrolling(double value) { }

	// RVA: 0x15E90F8 Offset: 0x15E90F8 VA: 0x15E90F8
	public bool get_AutoScrollVertically() { }

	// RVA: 0x15E9100 Offset: 0x15E9100 VA: 0x15E9100
	public void set_AutoScrollVertically(bool value) { }

	// RVA: 0x15E9118 Offset: 0x15E9118 VA: 0x15E9118
	public double get_VerticalScrolling() { }

	// RVA: 0x15E9120 Offset: 0x15E9120 VA: 0x15E9120
	public void set_VerticalScrolling(double value) { }

	// RVA: 0x15E9134 Offset: 0x15E9134 VA: 0x15E9134
	public bool PointToClient(Vector3 worldPoint, out double x, out DateTime y) { }

	// RVA: 0x15E946C Offset: 0x15E946C VA: 0x15E946C
	public bool PointToClient(Vector3 worldPoint, out DateTime x, out DateTime y) { }

	// RVA: 0x15E9550 Offset: 0x15E9550 VA: 0x15E9550
	public bool PointToClient(Vector3 worldPoint, out DateTime x, out double y) { }

	// RVA: 0x15E9628 Offset: 0x15E9628 VA: 0x15E9628
	public bool PointToWorldSpace(out Vector3 result, DateTime x, double y, string category) { }

	// RVA: 0x15E99AC Offset: 0x15E99AC VA: 0x15E99AC
	public bool PointToWorldSpace(out Vector3 result, double x, DateTime y, string category) { }

	// RVA: 0x15E9A5C Offset: 0x15E9A5C VA: 0x15E9A5C
	public bool PointToWorldSpace(out Vector3 result, DateTime x, DateTime y, string category) { }

	// RVA: -1 Offset: -1 Slot: 79
	protected abstract double GetCategoryDepth(string category);

	// RVA: -1 Offset: -1 Slot: 80
	internal abstract void SetAsMixedSeries();

	// RVA: 0x15E9B1C Offset: 0x15E9B1C VA: 0x15E9B1C Slot: 81
	internal virtual MixedSeriesData.CategoryFilter GetDefaultFilter() { }

	// RVA: 0x15E9B78 Offset: 0x15E9B78 VA: 0x15E9B78
	private DoubleVector3 PointToNormalized(double x, double y) { }

	// RVA: 0x15E9D84 Offset: 0x15E9D84 VA: 0x15E9D84
	private DoubleVector3 NormalizedToPoint(double x, double y) { }

	// RVA: 0x15E9E24 Offset: 0x15E9E24 VA: 0x15E9E24
	private Vector3 get_PointShift() { }

	// RVA: 0x15E96D4 Offset: 0x15E96D4 VA: 0x15E96D4
	public bool PointToWorldSpace(out Vector3 result, double x, double y, string category) { }

	// RVA: 0x15E9E84 Offset: 0x15E9E84 VA: 0x15E9E84
	public bool MouseToClient(out double x, out double y) { }

	// RVA: 0x15E9210 Offset: 0x15E9210 VA: 0x15E9210
	public bool PointToClient(Vector3 worldPoint, out double x, out double y) { }

	// RVA: 0x15EA224 Offset: 0x15EA224 VA: 0x15EA224
	public bool TrimRect(DoubleRect rect, out DoubleRect trimmed) { }

	// RVA: 0x15EA430 Offset: 0x15EA430 VA: 0x15EA430
	public bool IsRectVisible(DoubleRect rect) { }

	// RVA: 0x15EA4E8 Offset: 0x15EA4E8 VA: 0x15EA4E8
	public bool RectToCanvas(RectTransform assignTo, DoubleRect rect, string catgeory) { }

	// RVA: -1 Offset: -1 Slot: 82
	protected abstract float GetScrollingRange(int axis);

	// RVA: 0x15EA7C4 Offset: 0x15EA7C4 VA: 0x15EA7C4
	public bool get_HorizontalPanning() { }

	// RVA: 0x15EA7CC Offset: 0x15EA7CC VA: 0x15EA7CC
	public void set_HorizontalPanning(bool value) { }

	// RVA: 0x15EA7E4 Offset: 0x15EA7E4 VA: 0x15EA7E4
	public bool get_VerticalPanning() { }

	// RVA: 0x15EA7EC Offset: 0x15EA7EC VA: 0x15EA7EC
	public void set_VerticalPanning(bool value) { }

	// RVA: 0x15EA804 Offset: 0x15EA804 VA: 0x15EA804
	protected GameObject CreateRectMask(Rect viewRect) { }

	// RVA: 0x15EAA80 Offset: 0x15EAA80 VA: 0x15EAA80 Slot: 63
	protected override void ClearChart() { }

	// RVA: 0x15EAB38 Offset: 0x15EAB38 VA: 0x15EAB38
	protected string StringFromAxisFormat(DoubleVector3 val, AxisBase axis, bool isX) { }

	// RVA: 0x15EAC5C Offset: 0x15EAC5C VA: 0x15EAC5C
	protected string StringFromAxisFormat(DoubleVector3 val, AxisBase axis, int fractionDigits, bool isX) { }

	// RVA: 0x15E9C18 Offset: 0x15E9C18 VA: 0x15E9C18
	protected void GetScrollParams(out double minX, out double minY, out double maxX, out double maxY, out double xScroll, out double yScroll, out double xSize, out double ySize, out double xOut) { }

	// RVA: 0x15EAE5C Offset: 0x15EAE5C VA: 0x15EAE5C
	private void MouseDraged(Vector2 delta) { }

	// RVA: 0x15E8970 Offset: 0x15E8970 VA: 0x15E8970
	private void HandleMouseDrag() { }

	// RVA: 0x15EB02C Offset: 0x15EB02C VA: 0x15EB02C
	protected void TriggerActiveTextsOut() { }

	// RVA: 0x15EB29C Offset: 0x15EB29C VA: 0x15EB29C
	protected void AddActiveText(BillboardText b) { }

	// RVA: 0x15EB304 Offset: 0x15EB304 VA: 0x15EB304
	protected void SelectActiveText(BillboardText b) { }

	// RVA: 0x15EB42C Offset: 0x15EB42C VA: 0x15EB42C
	protected void .ctor() { }
}

// Namespace: ChartAndGraph
