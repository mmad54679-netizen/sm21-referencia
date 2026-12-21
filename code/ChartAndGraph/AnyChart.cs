// namespace: ChartAndGraph
// kind: class
// source: dump.cs lines 573042-573485

public abstract class AnyChart : MonoBehaviour, IInternalUse, ISerializationCallbackReceiver // TypeDefIndex: 11583
{
	// Fields
	private Vector2 mLastSetSize; // 0x18
	private bool mGenerating; // 0x20
	private Dictionary<double, string> mHorizontalValueToStringMap; // 0x28
	private Dictionary<double, string> mVerticalValueToStringMap; // 0x30
	private Dictionary<DoubleVector3, KeyValuePair<string, string>> mVectorToValueMap; // 0x38
	protected GameObject mFixPosition; // 0x40
	public UnityEvent OnRedraw; // 0x48
	[SerializeField] // RVA: 0xE48CA8 Offset: 0xE48CA8 VA: 0xE48CA8
	private bool keepOrthoSize; // 0x50
	[SerializeField] // RVA: 0xE48CB8 Offset: 0xE48CB8 VA: 0xE48CB8
	private bool paperEffectText; // 0x51
	[SerializeField] // RVA: 0xE48CC8 Offset: 0xE48CC8 VA: 0xE48CC8
	private bool vRSpaceText; // 0x52
	[SerializeField] // RVA: 0xE48CD8 Offset: 0xE48CD8 VA: 0xE48CD8
	private float vRSpaceScale; // 0x54
	[SerializeField] // RVA: 0xE48CE8 Offset: 0xE48CE8 VA: 0xE48CE8
	private bool maintainLabelSize; // 0x58
	private HashSet<object> mHovered; // 0x60
	[CompilerGeneratedAttribute] // RVA: 0xE48CF8 Offset: 0xE48CF8 VA: 0xE48CF8
	private bool <IsUnderCanvas>k__BackingField; // 0x68
	[CompilerGeneratedAttribute] // RVA: 0xE48D08 Offset: 0xE48D08 VA: 0xE48D08
	private bool <CanvasChanged>k__BackingField; // 0x69
	protected ItemLabels mItemLabels; // 0x70
	protected VerticalAxis mVerticalAxis; // 0x78
	protected HorizontalAxis mHorizontalAxis; // 0x80
	protected CategoryLabels mCategoryLabels; // 0x88
	protected GroupLabels mGroupLabels; // 0x90
	protected GameObject VerticalMainDevisions; // 0x98
	protected GameObject VerticalSubDevisions; // 0xA0
	protected GameObject HorizontalMainDevisions; // 0xA8
	protected GameObject HorizontalSubDevisions; // 0xB0
	private bool mGenerateOnNextUpdate; // 0xB8
	private bool mRealtimeOnNextUpdate; // 0xB9
	protected bool hideHierarchy; // 0xBA
	private List<IAxisGenerator> mAxis; // 0xC0
	private TextController mTextController; // 0xC8
	[CompilerGeneratedAttribute] // RVA: 0xE48D18 Offset: 0xE48D18 VA: 0xE48D18
	private Action ChartGenerated; // 0xD0

	// Properties
	public Dictionary<DoubleVector3, KeyValuePair<string, string>> VectorValueToStringMap { get; }
	public Dictionary<double, string> VerticalValueToStringMap { get; }
	public Dictionary<double, string> HorizontalValueToStringMap { get; }
	protected virtual Camera TextCameraLink { get; }
	protected virtual float TextIdleDistanceLink { get; }
	public bool KeepOrthoSize { get; set; }
	public bool PaperEffectText { get; set; }
	public bool VRSpaceText { get; set; }
	public float VRSpaceScale { get; set; }
	public bool MaintainLabelSize { get; set; }
	protected bool IsUnderCanvas { get; set; }
	protected bool CanvasChanged { get; set; }
	protected abstract float TotalDepthLink { get; }
	protected abstract float TotalHeightLink { get; }
	protected abstract float TotalWidthLink { get; }
	protected abstract IChartData DataLink { get; }
	public abstract bool IsCanvas { get; }
	public float TotalWidth { get; }
	public float TotalHeight { get; }
	public float TotalDepth { get; }
	private bool ChartAndGraph.IInternalUse.HideHierarchy { get; }
	protected bool Invalidating { get; }
	protected TextController TextController { get; set; }
	protected abstract LegenedData LegendInfo { get; }
	public abstract bool SupportRealtimeGeneration { get; }
	protected GameObject FixPosition { get; }
	protected virtual ChartMagin MarginLink { get; }
	protected virtual Vector3 CanvasFitOffset { get; }
	protected virtual AnyChart.FitType FitAspectCanvas { get; }
	protected virtual AnyChart.FitAlign FitAlignCanvas { get; }
	private ItemLabels ChartAndGraph.IInternalUse.ItemLabels { get; set; }
	private VerticalAxis ChartAndGraph.IInternalUse.VerticalAxis { get; set; }
	private HorizontalAxis ChartAndGraph.IInternalUse.HorizontalAxis { get; set; }
	private CategoryLabels ChartAndGraph.IInternalUse.CategoryLabels { get; set; }
	private GroupLabels ChartAndGraph.IInternalUse.GroupLabels { get; set; }
	private TextController ChartAndGraph.IInternalUse.InternalTextController { get; }
	private LegenedData ChartAndGraph.IInternalUse.InternalLegendInfo { get; }
	private Camera ChartAndGraph.IInternalUse.InternalTextCamera { get; }
	private float ChartAndGraph.IInternalUse.InternalTextIdleDistance { get; }
	private float ChartAndGraph.IInternalUse.InternalTotalDepth { get; }
	private float ChartAndGraph.IInternalUse.InternalTotalWidth { get; }
	private float ChartAndGraph.IInternalUse.InternalTotalHeight { get; }
	protected abstract bool SupportsCategoryLabels { get; }
	protected abstract bool SupportsItemLabels { get; }
	protected abstract bool SupportsGroupLables { get; }
	private bool ChartAndGraph.IInternalUse.InternalSupportsCategoryLables { get; }
	private bool ChartAndGraph.IInternalUse.InternalSupportsGroupLabels { get; }
	private bool ChartAndGraph.IInternalUse.InternalSupportsItemLabels { get; }

	// Methods

	// RVA: 0x12FCC58 Offset: 0x12FCC58 VA: 0x12FCC58
	public Dictionary<DoubleVector3, KeyValuePair<string, string>> get_VectorValueToStringMap() { }

	// RVA: 0x12FCC60 Offset: 0x12FCC60 VA: 0x12FCC60
	public Dictionary<double, string> get_VerticalValueToStringMap() { }

	// RVA: 0x12FCC68 Offset: 0x12FCC68 VA: 0x12FCC68
	public Dictionary<double, string> get_HorizontalValueToStringMap() { }

	// RVA: 0x12FCC70 Offset: 0x12FCC70 VA: 0x12FCC70 Slot: 36
	protected virtual Camera get_TextCameraLink() { }

	// RVA: 0x12FCC78 Offset: 0x12FCC78 VA: 0x12FCC78 Slot: 37
	protected virtual float get_TextIdleDistanceLink() { }

	// RVA: 0x12FCC80 Offset: 0x12FCC80 VA: 0x12FCC80
	public bool get_KeepOrthoSize() { }

	// RVA: 0x12FCC88 Offset: 0x12FCC88 VA: 0x12FCC88
	public void set_KeepOrthoSize(bool value) { }

	// RVA: 0x12FCEA4 Offset: 0x12FCEA4 VA: 0x12FCEA4
	public bool get_PaperEffectText() { }

	// RVA: 0x12FCEAC Offset: 0x12FCEAC VA: 0x12FCEAC
	public void set_PaperEffectText(bool value) { }

	// RVA: 0x12FCEB8 Offset: 0x12FCEB8 VA: 0x12FCEB8
	public bool get_VRSpaceText() { }

	// RVA: 0x12FCEC0 Offset: 0x12FCEC0 VA: 0x12FCEC0
	public void set_VRSpaceText(bool value) { }

	// RVA: 0x12FCECC Offset: 0x12FCECC VA: 0x12FCECC
	public float get_VRSpaceScale() { }

	// RVA: 0x12FCED4 Offset: 0x12FCED4 VA: 0x12FCED4
	public void set_VRSpaceScale(float value) { }

	// RVA: 0x12FCEDC Offset: 0x12FCEDC VA: 0x12FCEDC
	public bool get_MaintainLabelSize() { }

	// RVA: 0x12FCEE4 Offset: 0x12FCEE4 VA: 0x12FCEE4
	public void set_MaintainLabelSize(bool value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE64E78 Offset: 0xE64E78 VA: 0xE64E78
	// RVA: 0x12FCEF0 Offset: 0x12FCEF0 VA: 0x12FCEF0
	protected bool get_IsUnderCanvas() { }

	[CompilerGeneratedAttribute] // RVA: 0xE64E88 Offset: 0xE64E88 VA: 0xE64E88
	// RVA: 0x12FCEF8 Offset: 0x12FCEF8 VA: 0x12FCEF8
	private void set_IsUnderCanvas(bool value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE64E98 Offset: 0xE64E98 VA: 0xE64E98
	// RVA: 0x12FCF04 Offset: 0x12FCF04 VA: 0x12FCF04
	protected bool get_CanvasChanged() { }

	[CompilerGeneratedAttribute] // RVA: 0xE64EA8 Offset: 0xE64EA8 VA: 0xE64EA8
	// RVA: 0x12FCF0C Offset: 0x12FCF0C VA: 0x12FCF0C
	private void set_CanvasChanged(bool value) { }

	// RVA: 0x12FCF18 Offset: 0x12FCF18 VA: 0x12FCF18
	private void AxisChanged(object sender, EventArgs e) { }

	// RVA: 0x12FCF1C Offset: 0x12FCF1C VA: 0x12FCF1C Slot: 38
	protected virtual void OnPropertyUpdated() { }

	// RVA: 0x12FCF2C Offset: 0x12FCF2C VA: 0x12FCF2C
	private void Labels_OnDataChanged(object sender, EventArgs e) { }

	// RVA: 0x12FCF3C Offset: 0x12FCF3C VA: 0x12FCF3C
	private void Labels_OnDataUpdate(object sender, EventArgs e) { }

	// RVA: 0x12FCF4C Offset: 0x12FCF4C VA: 0x12FCF4C Slot: 39
	protected virtual void OnLabelSettingChanged() { }

	// RVA: -1 Offset: -1 Slot: 40
	protected abstract float get_TotalDepthLink();

	// RVA: -1 Offset: -1 Slot: 41
	protected abstract float get_TotalHeightLink();

	// RVA: -1 Offset: -1 Slot: 42
	protected abstract float get_TotalWidthLink();

	// RVA: -1 Offset: -1 Slot: 43
	protected abstract IChartData get_DataLink();

	// RVA: -1 Offset: -1 Slot: 44
	public abstract bool get_IsCanvas();

	// RVA: 0x12FCF5C Offset: 0x12FCF5C VA: 0x12FCF5C
	public float get_TotalWidth() { }

	// RVA: 0x12FCF6C Offset: 0x12FCF6C VA: 0x12FCF6C
	public float get_TotalHeight() { }

	// RVA: 0x12FCF7C Offset: 0x12FCF7C VA: 0x12FCF7C
	public float get_TotalDepth() { }

	// RVA: 0x12FCF8C Offset: 0x12FCF8C VA: 0x12FCF8C Slot: 45
	protected virtual double GetScrollOffset(int axis) { }

	// RVA: 0x12FCF94 Offset: 0x12FCF94 VA: 0x12FCF94 Slot: 33
	private bool ChartAndGraph.IInternalUse.get_HideHierarchy() { }

	// RVA: 0x12FCF9C Offset: 0x12FCF9C VA: 0x12FCF9C
	protected void FixAxisLabels() { }

	// RVA: 0x12FD09C Offset: 0x12FD09C VA: 0x12FD09C Slot: 46
	protected virtual void OnAxisValuesChanged() { }

	// RVA: 0x12FD0A0 Offset: 0x12FD0A0 VA: 0x12FD0A0 Slot: 47
	protected virtual void OnLabelSettingsSet() { }

	// RVA: 0x12FD0A4 Offset: 0x12FD0A4 VA: 0x12FD0A4 Slot: 48
	protected virtual void Start() { }

	// RVA: 0x12FD0F8 Offset: 0x12FD0F8 VA: 0x12FD0F8
	private void DoCanvas(bool start) { }

	// RVA: 0x12FD250 Offset: 0x12FD250 VA: 0x12FD250
	private void CreateTextController() { }

	// RVA: 0x12FD1C8 Offset: 0x12FD1C8 VA: 0x12FD1C8
	protected void EnsureTextController() { }

	// RVA: 0x12FD4DC Offset: 0x12FD4DC VA: 0x12FD4DC
	protected bool get_Invalidating() { }

	// RVA: 0x12FD4E4 Offset: 0x12FD4E4 VA: 0x12FD4E4 Slot: 49
	protected virtual void InvalidateRealtime() { }

	// RVA: 0x12FD4FC Offset: 0x12FD4FC VA: 0x12FD4FC Slot: 50
	protected virtual void Invalidate() { }

	// RVA: 0x12FD514 Offset: 0x12FD514 VA: 0x12FD514 Slot: 51
	protected virtual void Update() { }

	// RVA: 0x12FD770 Offset: 0x12FD770 VA: 0x12FD770 Slot: 52
	protected virtual void LateUpdate() { }

	// RVA: 0x12FD774 Offset: 0x12FD774 VA: 0x12FD774 Slot: 53
	protected virtual void OnValidate() { }

	// RVA: 0x12FD7D4 Offset: 0x12FD7D4 VA: 0x12FD7D4
	protected TextController get_TextController() { }

	// RVA: 0x12FD7F8 Offset: 0x12FD7F8 VA: 0x12FD7F8
	private void set_TextController(TextController value) { }

	// RVA: -1 Offset: -1 Slot: 54
	protected abstract LegenedData get_LegendInfo();

	// RVA: -1 Offset: -1 Slot: 55
	protected abstract bool HasValues(AxisBase axis);

	// RVA: -1 Offset: -1 Slot: 56
	protected abstract double MaxValue(AxisBase axis);

	// RVA: -1 Offset: -1 Slot: 57
	protected abstract double MinValue(AxisBase axis);

	// RVA: 0x12FD800 Offset: 0x12FD800 VA: 0x12FD800 Slot: 58
	protected virtual void OnEnable() { }

	// RVA: 0x12FD97C Offset: 0x12FD97C VA: 0x12FD97C Slot: 59
	protected virtual void OnDisable() { }

	// RVA: -1 Offset: -1 Slot: 60
	public abstract bool get_SupportRealtimeGeneration();

	// RVA: 0x12FD75C Offset: 0x12FD75C VA: 0x12FD75C
	protected void InvokeOnRedraw() { }

	// RVA: 0x12FDAF4 Offset: 0x12FDAF4 VA: 0x12FDAF4 Slot: 61
	public virtual void GenerateRealtime() { }

	// RVA: 0x12FCCB0 Offset: 0x12FCCB0 VA: 0x12FCCB0
	public void GenerateChart() { }

	// RVA: 0x12FE0E4 Offset: 0x12FE0E4 VA: 0x12FE0E4 Slot: 62
	public virtual void InternalGenerateChart() { }

	// RVA: 0x12FE138 Offset: 0x12FE138 VA: 0x12FE138 Slot: 63
	protected virtual void ClearChart() { }

	// RVA: 0x12FE6B0 Offset: 0x12FE6B0 VA: 0x12FE6B0
	protected GameObject get_FixPosition() { }

	// RVA: 0x12FE6B8 Offset: 0x12FE6B8 VA: 0x12FE6B8 Slot: 64
	protected virtual ChartMagin get_MarginLink() { }

	// RVA: 0x12FE6F8 Offset: 0x12FE6F8 VA: 0x12FE6F8 Slot: 65
	protected virtual Vector3 get_CanvasFitOffset() { }

	// RVA: 0x12FE738 Offset: 0x12FE738 VA: 0x12FE738 Slot: 66
	protected virtual AnyChart.FitType get_FitAspectCanvas() { }

	// RVA: 0x12FE740 Offset: 0x12FE740 VA: 0x12FE740 Slot: 67
	protected virtual AnyChart.FitAlign get_FitAlignCanvas() { }

	// RVA: 0x12FDAF8 Offset: 0x12FDAF8 VA: 0x12FDAF8
	private void FitCanvas() { }

	// RVA: 0x12FE748 Offset: 0x12FE748 VA: 0x12FE748 Slot: 68
	protected virtual void OnNonHoverted() { }

	// RVA: 0x12FE74C Offset: 0x12FE74C VA: 0x12FE74C Slot: 69
	protected virtual void OnItemLeave(object userData, string type) { }

	// RVA: 0x12FE7F0 Offset: 0x12FE7F0 VA: 0x12FE7F0 Slot: 70
	protected virtual void OnItemSelected(object userData) { }

	// RVA: 0x12FE7F4 Offset: 0x12FE7F4 VA: 0x12FE7F4 Slot: 71
	protected virtual void OnItemHoverted(object userData) { }

	// RVA: 0x12FE85C Offset: 0x12FE85C VA: 0x12FE85C Slot: 72
	protected internal virtual IAxisGenerator InternalUpdateAxis(ref GameObject axisObject, AxisBase axisBase, ChartOrientation axisOrientation, bool isSubDiv, bool forceRecreate, double scrollOffset) { }

	// RVA: 0x12FEC30 Offset: 0x12FEC30 VA: 0x12FEC30 Slot: 73
	protected virtual void ValidateProperties() { }

	// RVA: 0x12FEE1C Offset: 0x12FEE1C VA: 0x12FEE1C
	protected void GenerateAxis(bool force) { }

	[CompilerGeneratedAttribute] // RVA: 0xE64EB8 Offset: 0xE64EB8 VA: 0xE64EB8
	// RVA: 0x12FF080 Offset: 0x12FF080 VA: 0x12FF080
	private void add_ChartGenerated(Action value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE64EC8 Offset: 0xE64EC8 VA: 0xE64EC8
	// RVA: 0x12FF124 Offset: 0x12FF124 VA: 0x12FF124
	private void remove_ChartGenerated(Action value) { }

	// RVA: 0x12FF1C8 Offset: 0x12FF1C8 VA: 0x12FF1C8
	protected void RaiseChartGenerated() { }

	// RVA: 0x12FF1DC Offset: 0x12FF1DC VA: 0x12FF1DC Slot: 31
	private void ChartAndGraph.IInternalUse.add_Generated(Action value) { }

	// RVA: 0x12FF1E0 Offset: 0x12FF1E0 VA: 0x12FF1E0 Slot: 32
	private void ChartAndGraph.IInternalUse.remove_Generated(Action value) { }

	// RVA: 0x12FF1E4 Offset: 0x12FF1E4 VA: 0x12FF1E4 Slot: 21
	private void ChartAndGraph.IInternalUse.InternalItemSelected(object userData) { }

	// RVA: 0x12FF1F4 Offset: 0x12FF1F4 VA: 0x12FF1F4 Slot: 22
	private void ChartAndGraph.IInternalUse.InternalItemLeave(object userData) { }

	// RVA: 0x12FF260 Offset: 0x12FF260 VA: 0x12FF260 Slot: 23
	private void ChartAndGraph.IInternalUse.InternalItemHovered(object userData) { }

	// RVA: 0x12FF270 Offset: 0x12FF270 VA: 0x12FF270 Slot: 24
	private void ChartAndGraph.IInternalUse.CallOnValidate() { }

	// RVA: 0x12FF280 Offset: 0x12FF280 VA: 0x12FF280 Slot: 6
	private ItemLabels ChartAndGraph.IInternalUse.get_ItemLabels() { }

	// RVA: 0x12FF288 Offset: 0x12FF288 VA: 0x12FF288 Slot: 7
	private void ChartAndGraph.IInternalUse.set_ItemLabels(ItemLabels value) { }

	// RVA: 0x12FF5CC Offset: 0x12FF5CC VA: 0x12FF5CC Slot: 12
	private VerticalAxis ChartAndGraph.IInternalUse.get_VerticalAxis() { }

	// RVA: 0x12FF5D4 Offset: 0x12FF5D4 VA: 0x12FF5D4 Slot: 13
	private void ChartAndGraph.IInternalUse.set_VerticalAxis(VerticalAxis value) { }

	// RVA: 0x12FF908 Offset: 0x12FF908 VA: 0x12FF908 Slot: 10
	private HorizontalAxis ChartAndGraph.IInternalUse.get_HorizontalAxis() { }

	// RVA: 0x12FF910 Offset: 0x12FF910 VA: 0x12FF910 Slot: 11
	private void ChartAndGraph.IInternalUse.set_HorizontalAxis(HorizontalAxis value) { }

	// RVA: 0x12FFC44 Offset: 0x12FFC44 VA: 0x12FFC44 Slot: 4
	private CategoryLabels ChartAndGraph.IInternalUse.get_CategoryLabels() { }

	// RVA: 0x12FFC4C Offset: 0x12FFC4C VA: 0x12FFC4C Slot: 5
	private void ChartAndGraph.IInternalUse.set_CategoryLabels(CategoryLabels value) { }

	// RVA: 0x12FFF90 Offset: 0x12FFF90 VA: 0x12FFF90 Slot: 8
	private GroupLabels ChartAndGraph.IInternalUse.get_GroupLabels() { }

	// RVA: 0x12FFF98 Offset: 0x12FFF98 VA: 0x12FFF98 Slot: 9
	private void ChartAndGraph.IInternalUse.set_GroupLabels(GroupLabels value) { }

	// RVA: 0x13002DC Offset: 0x13002DC VA: 0x13002DC Slot: 16
	private TextController ChartAndGraph.IInternalUse.get_InternalTextController() { }

	// RVA: 0x1300300 Offset: 0x1300300 VA: 0x1300300 Slot: 17
	private LegenedData ChartAndGraph.IInternalUse.get_InternalLegendInfo() { }

	// RVA: 0x1300310 Offset: 0x1300310 VA: 0x1300310 Slot: 14
	private Camera ChartAndGraph.IInternalUse.get_InternalTextCamera() { }

	// RVA: 0x1300320 Offset: 0x1300320 VA: 0x1300320 Slot: 15
	private float ChartAndGraph.IInternalUse.get_InternalTextIdleDistance() { }

	// RVA: 0x1300330 Offset: 0x1300330 VA: 0x1300330 Slot: 18
	private bool ChartAndGraph.IInternalUse.InternalHasValues(AxisBase axis) { }

	// RVA: 0x1300340 Offset: 0x1300340 VA: 0x1300340 Slot: 19
	private double ChartAndGraph.IInternalUse.InternalMaxValue(AxisBase axis) { }

	// RVA: 0x1300350 Offset: 0x1300350 VA: 0x1300350 Slot: 20
	private double ChartAndGraph.IInternalUse.InternalMinValue(AxisBase axis) { }

	// RVA: 0x1300360 Offset: 0x1300360 VA: 0x1300360 Slot: 34
	private void UnityEngine.ISerializationCallbackReceiver.OnBeforeSerialize() { }

	// RVA: 0x130043C Offset: 0x130043C VA: 0x130043C Slot: 35
	private void UnityEngine.ISerializationCallbackReceiver.OnAfterDeserialize() { }

	// RVA: 0x1300504 Offset: 0x1300504 VA: 0x1300504 Slot: 74
	protected virtual void OnBeforeSerializeEvent() { }

	// RVA: 0x1300508 Offset: 0x1300508 VA: 0x1300508 Slot: 75
	protected virtual void OnAfterDeserializeEvent() { }

	// RVA: 0x130050C Offset: 0x130050C VA: 0x130050C Slot: 26
	private float ChartAndGraph.IInternalUse.get_InternalTotalDepth() { }

	// RVA: 0x130051C Offset: 0x130051C VA: 0x130051C Slot: 25
	private float ChartAndGraph.IInternalUse.get_InternalTotalWidth() { }

	// RVA: 0x130052C Offset: 0x130052C VA: 0x130052C Slot: 27
	private float ChartAndGraph.IInternalUse.get_InternalTotalHeight() { }

	// RVA: -1 Offset: -1 Slot: 76
	protected abstract bool get_SupportsCategoryLabels();

	// RVA: -1 Offset: -1 Slot: 77
	protected abstract bool get_SupportsItemLabels();

	// RVA: -1 Offset: -1 Slot: 78
	protected abstract bool get_SupportsGroupLables();

	// RVA: 0x130053C Offset: 0x130053C VA: 0x130053C Slot: 29
	private bool ChartAndGraph.IInternalUse.get_InternalSupportsCategoryLables() { }

	// RVA: 0x130054C Offset: 0x130054C VA: 0x130054C Slot: 30
	private bool ChartAndGraph.IInternalUse.get_InternalSupportsGroupLabels() { }

	// RVA: 0x130055C Offset: 0x130055C VA: 0x130055C Slot: 28
	private bool ChartAndGraph.IInternalUse.get_InternalSupportsItemLabels() { }

	// RVA: 0x130056C Offset: 0x130056C VA: 0x130056C
	protected void .ctor() { }
}

// Namespace: 
