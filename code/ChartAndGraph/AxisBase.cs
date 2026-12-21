// namespace: ChartAndGraph
// kind: class
// source: dump.cs lines 573568-573656

public abstract class AxisBase : ChartSettingItemBase, ISerializationCallbackReceiver // TypeDefIndex: 11591
{
	// Fields
	[SerializeField] // RVA: 0xE48D28 Offset: 0xE48D28 VA: 0xE48D28
	private bool SimpleView; // 0x30
	[SerializeField] // RVA: 0xE48D38 Offset: 0xE48D38 VA: 0xE48D38
	[TooltipAttribute] // RVA: 0xE48D38 Offset: 0xE48D38 VA: 0xE48D38
	private AxisFormat format; // 0x34
	[SerializeField] // RVA: 0xE48D84 Offset: 0xE48D84 VA: 0xE48D84
	[TooltipAttribute] // RVA: 0xE48D84 Offset: 0xE48D84 VA: 0xE48D84
	private AutoFloat depth; // 0x38
	[SerializeField] // RVA: 0xE48DD0 Offset: 0xE48DD0 VA: 0xE48DD0
	[TooltipAttribute] // RVA: 0xE48DD0 Offset: 0xE48DD0 VA: 0xE48DD0
	[FormerlySerializedAsAttribute] // RVA: 0xE48DD0 Offset: 0xE48DD0 VA: 0xE48DD0
	private ChartMainDivisionInfo mainDivisions; // 0x40
	[SerializeField] // RVA: 0xE48E40 Offset: 0xE48E40 VA: 0xE48E40
	[TooltipAttribute] // RVA: 0xE48E40 Offset: 0xE48E40 VA: 0xE48E40
	[FormerlySerializedAsAttribute] // RVA: 0xE48E40 Offset: 0xE48E40 VA: 0xE48E40
	private ChartSubDivisionInfo subDivisions; // 0x48
	private Dictionary<double, string> mFormats; // 0x50
	private List<double> mTmpToRemove; // 0x58

	// Properties
	public AxisFormat Format { get; set; }
	public AutoFloat Depth { get; set; }
	public ChartMainDivisionInfo MainDivisions { get; }
	public ChartDivisionInfo SubDivisions { get; }

	// Methods

	// RVA: 0x1302C0C Offset: 0x1302C0C VA: 0x1302C0C
	public AxisFormat get_Format() { }

	// RVA: 0x1302C14 Offset: 0x1302C14 VA: 0x1302C14
	public void set_Format(AxisFormat value) { }

	// RVA: 0x1302C24 Offset: 0x1302C24 VA: 0x1302C24
	public AutoFloat get_Depth() { }

	// RVA: 0x1302C2C Offset: 0x1302C2C VA: 0x1302C2C
	public void set_Depth(AutoFloat value) { }

	// RVA: 0x1302C3C Offset: 0x1302C3C VA: 0x1302C3C
	public ChartMainDivisionInfo get_MainDivisions() { }

	// RVA: 0x1302C44 Offset: 0x1302C44 VA: 0x1302C44
	public ChartDivisionInfo get_SubDivisions() { }

	// RVA: 0x12FEBD8 Offset: 0x12FEBD8 VA: 0x12FEBD8
	public void ClearFormats() { }

	// RVA: 0x1302C4C Offset: 0x1302C4C VA: 0x1302C4C
	public void .ctor() { }

	// RVA: 0x1302D4C Offset: 0x1302D4C VA: 0x1302D4C
	private void AddInnerItems() { }

	// RVA: 0x12FEDE0 Offset: 0x12FEDE0 VA: 0x12FEDE0
	public void ValidateProperties() { }

	// RVA: 0x1302D80 Offset: 0x1302D80 VA: 0x1302D80
	private void GetStartEnd(AnyChart parent, ChartOrientation orientation, float total, out float start, out float end) { }

	// RVA: 0x1302D8C Offset: 0x1302D8C VA: 0x1302D8C
	private void SetMeshUv(IChartMesh mesh, float length, float offset) { }

	// RVA: 0x1302EC4 Offset: 0x1302EC4 VA: 0x1302EC4
	private void DrawDivisions(double scrollOffset, AnyChart parent, Transform parentTransform, ChartDivisionInfo info, IChartMesh mesh, int group, ChartOrientation orientation, double gap, bool oppositeSide, double mainGap) { }

	// RVA: 0x13042CC Offset: 0x13042CC VA: 0x13042CC
	private void GetDirectionVectors(AnyChart parent, ChartDivisionInfo info, ChartOrientation orientation, float scrollOffset, bool oppositeSide, out DoubleVector3 startPosition, out DoubleVector3 lengthDirection, out DoubleVector3 advanceDirection) { }

	// RVA: 0x13013C8 Offset: 0x13013C8 VA: 0x13013C8
	internal void AddSubdivisionToChartMesh(double scrollOffset, AnyChart parent, Transform parentTransform, IChartMesh mesh, ChartOrientation orientation) { }

	// RVA: 0x13045A4 Offset: 0x13045A4 VA: 0x13045A4
	private Nullable<double> GetMainGap(AnyChart parent, double range) { }

	// RVA: 0x13016C8 Offset: 0x13016C8 VA: 0x13016C8
	internal void AddMainDivisionToChartMesh(double scrollOffset, AnyChart parent, Transform parentTransform, IChartMesh mesh, ChartOrientation orientation) { }

	// RVA: 0x1304650 Offset: 0x1304650 VA: 0x1304650 Slot: 16
	private void UnityEngine.ISerializationCallbackReceiver.OnBeforeSerialize() { }

	// RVA: 0x1304654 Offset: 0x1304654 VA: 0x1304654 Slot: 17
	private void UnityEngine.ISerializationCallbackReceiver.OnAfterDeserialize() { }
}

// Namespace: 
