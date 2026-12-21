// namespace: ChartAndGraph
// kind: class
// source: dump.cs lines 573701-573967

public class ChartDivisionInfo : IInternalSettings // TypeDefIndex: 11595
{
	// Fields
	[SerializeField] // RVA: 0xE48EB0 Offset: 0xE48EB0 VA: 0xE48EB0
	[CanvasAttribute] // RVA: 0xE48EB0 Offset: 0xE48EB0 VA: 0xE48EB0
	[NonCanvasAttribute] // RVA: 0xE48EB0 Offset: 0xE48EB0 VA: 0xE48EB0
	[TooltipAttribute] // RVA: 0xE48EB0 Offset: 0xE48EB0 VA: 0xE48EB0
	protected ChartDivisionInfo.DivisionMessure messure; // 0x10
	[SerializeField] // RVA: 0xE48F1C Offset: 0xE48F1C VA: 0xE48F1C
	[CanvasAttribute] // RVA: 0xE48F1C Offset: 0xE48F1C VA: 0xE48F1C
	[NonCanvasAttribute] // RVA: 0xE48F1C Offset: 0xE48F1C VA: 0xE48F1C
	[TooltipAttribute] // RVA: 0xE48F1C Offset: 0xE48F1C VA: 0xE48F1C
	protected float unitsPerDivision; // 0x14
	[SerializeField] // RVA: 0xE48F88 Offset: 0xE48F88 VA: 0xE48F88
	[CanvasAttribute] // RVA: 0xE48F88 Offset: 0xE48F88 VA: 0xE48F88
	[NonCanvasAttribute] // RVA: 0xE48F88 Offset: 0xE48F88 VA: 0xE48F88
	[TooltipAttribute] // RVA: 0xE48F88 Offset: 0xE48F88 VA: 0xE48F88
	private int total; // 0x18
	[SerializeField] // RVA: 0xE48FF4 Offset: 0xE48FF4 VA: 0xE48FF4
	[CanvasAttribute] // RVA: 0xE48FF4 Offset: 0xE48FF4 VA: 0xE48FF4
	[NonCanvasAttribute] // RVA: 0xE48FF4 Offset: 0xE48FF4 VA: 0xE48FF4
	[TooltipAttribute] // RVA: 0xE48FF4 Offset: 0xE48FF4 VA: 0xE48FF4
	private Material material; // 0x20
	[SerializeField] // RVA: 0xE49060 Offset: 0xE49060 VA: 0xE49060
	[CanvasAttribute] // RVA: 0xE49060 Offset: 0xE49060 VA: 0xE49060
	[NonCanvasAttribute] // RVA: 0xE49060 Offset: 0xE49060 VA: 0xE49060
	[TooltipAttribute] // RVA: 0xE49060 Offset: 0xE49060 VA: 0xE49060
	private MaterialTiling materialTiling; // 0x28
	[SerializeField] // RVA: 0xE490CC Offset: 0xE490CC VA: 0xE490CC
	[SimpleAttribute] // RVA: 0xE490CC Offset: 0xE490CC VA: 0xE490CC
	[NonCanvasAttribute] // RVA: 0xE490CC Offset: 0xE490CC VA: 0xE490CC
	[TooltipAttribute] // RVA: 0xE490CC Offset: 0xE490CC VA: 0xE490CC
	private AutoFloat markBackLength; // 0x30
	[SerializeField] // RVA: 0xE49138 Offset: 0xE49138 VA: 0xE49138
	[SimpleAttribute] // RVA: 0xE49138 Offset: 0xE49138 VA: 0xE49138
	[CanvasAttribute] // RVA: 0xE49138 Offset: 0xE49138 VA: 0xE49138
	[NonCanvasAttribute] // RVA: 0xE49138 Offset: 0xE49138 VA: 0xE49138
	[TooltipAttribute] // RVA: 0xE49138 Offset: 0xE49138 VA: 0xE49138
	private AutoFloat markLength; // 0x38
	[SerializeField] // RVA: 0xE491B4 Offset: 0xE491B4 VA: 0xE491B4
	[SimpleAttribute] // RVA: 0xE491B4 Offset: 0xE491B4 VA: 0xE491B4
	[NonCanvasAttribute] // RVA: 0xE491B4 Offset: 0xE491B4 VA: 0xE491B4
	private AutoFloat markDepth; // 0x40
	[SerializeField] // RVA: 0xE491FC Offset: 0xE491FC VA: 0xE491FC
	[SimpleAttribute] // RVA: 0xE491FC Offset: 0xE491FC VA: 0xE491FC
	[CanvasAttribute] // RVA: 0xE491FC Offset: 0xE491FC VA: 0xE491FC
	[NonCanvasAttribute] // RVA: 0xE491FC Offset: 0xE491FC VA: 0xE491FC
	[TooltipAttribute] // RVA: 0xE491FC Offset: 0xE491FC VA: 0xE491FC
	private float markThickness; // 0x48
	[SerializeField] // RVA: 0xE49278 Offset: 0xE49278 VA: 0xE49278
	[SimpleAttribute] // RVA: 0xE49278 Offset: 0xE49278 VA: 0xE49278
	[CanvasAttribute] // RVA: 0xE49278 Offset: 0xE49278 VA: 0xE49278
	[NonCanvasAttribute] // RVA: 0xE49278 Offset: 0xE49278 VA: 0xE49278
	[TooltipAttribute] // RVA: 0xE49278 Offset: 0xE49278 VA: 0xE49278
	private MonoBehaviour textPrefab; // 0x50
	[SerializeField] // RVA: 0xE492F4 Offset: 0xE492F4 VA: 0xE492F4
	[SimpleAttribute] // RVA: 0xE492F4 Offset: 0xE492F4 VA: 0xE492F4
	[CanvasAttribute] // RVA: 0xE492F4 Offset: 0xE492F4 VA: 0xE492F4
	[NonCanvasAttribute] // RVA: 0xE492F4 Offset: 0xE492F4 VA: 0xE492F4
	[TooltipAttribute] // RVA: 0xE492F4 Offset: 0xE492F4 VA: 0xE492F4
	private string textPrefix; // 0x58
	[SerializeField] // RVA: 0xE49370 Offset: 0xE49370 VA: 0xE49370
	[SimpleAttribute] // RVA: 0xE49370 Offset: 0xE49370 VA: 0xE49370
	[CanvasAttribute] // RVA: 0xE49370 Offset: 0xE49370 VA: 0xE49370
	[NonCanvasAttribute] // RVA: 0xE49370 Offset: 0xE49370 VA: 0xE49370
	[TooltipAttribute] // RVA: 0xE49370 Offset: 0xE49370 VA: 0xE49370
	private string textSuffix; // 0x60
	[RangeAttribute] // RVA: 0xE493EC Offset: 0xE493EC VA: 0xE493EC
	[SimpleAttribute] // RVA: 0xE493EC Offset: 0xE493EC VA: 0xE493EC
	[CanvasAttribute] // RVA: 0xE493EC Offset: 0xE493EC VA: 0xE493EC
	[NonCanvasAttribute] // RVA: 0xE493EC Offset: 0xE493EC VA: 0xE493EC
	[SerializeField] // RVA: 0xE493EC Offset: 0xE493EC VA: 0xE493EC
	[TooltipAttribute] // RVA: 0xE493EC Offset: 0xE493EC VA: 0xE493EC
	private int fractionDigits; // 0x68
	[SimpleAttribute] // RVA: 0xE49480 Offset: 0xE49480 VA: 0xE49480
	[CanvasAttribute] // RVA: 0xE49480 Offset: 0xE49480 VA: 0xE49480
	[NonCanvasAttribute] // RVA: 0xE49480 Offset: 0xE49480 VA: 0xE49480
	[SerializeField] // RVA: 0xE49480 Offset: 0xE49480 VA: 0xE49480
	[TooltipAttribute] // RVA: 0xE49480 Offset: 0xE49480 VA: 0xE49480
	private int fontSize; // 0x6C
	[RangeAttribute] // RVA: 0xE494FC Offset: 0xE494FC VA: 0xE494FC
	[SimpleAttribute] // RVA: 0xE494FC Offset: 0xE494FC VA: 0xE494FC
	[CanvasAttribute] // RVA: 0xE494FC Offset: 0xE494FC VA: 0xE494FC
	[NonCanvasAttribute] // RVA: 0xE494FC Offset: 0xE494FC VA: 0xE494FC
	[TooltipAttribute] // RVA: 0xE494FC Offset: 0xE494FC VA: 0xE494FC
	[SerializeField] // RVA: 0xE494FC Offset: 0xE494FC VA: 0xE494FC
	private float fontSharpness; // 0x70
	[SimpleAttribute] // RVA: 0xE49590 Offset: 0xE49590 VA: 0xE49590
	[NonCanvasAttribute] // RVA: 0xE49590 Offset: 0xE49590 VA: 0xE49590
	[SerializeField] // RVA: 0xE49590 Offset: 0xE49590 VA: 0xE49590
	[TooltipAttribute] // RVA: 0xE49590 Offset: 0xE49590 VA: 0xE49590
	private float textDepth; // 0x74
	[SimpleAttribute] // RVA: 0xE495FC Offset: 0xE495FC VA: 0xE495FC
	[CanvasAttribute] // RVA: 0xE495FC Offset: 0xE495FC VA: 0xE495FC
	[NonCanvasAttribute] // RVA: 0xE495FC Offset: 0xE495FC VA: 0xE495FC
	[SerializeField] // RVA: 0xE495FC Offset: 0xE495FC VA: 0xE495FC
	[TooltipAttribute] // RVA: 0xE495FC Offset: 0xE495FC VA: 0xE495FC
	private float textSeperation; // 0x78
	[SimpleAttribute] // RVA: 0xE49678 Offset: 0xE49678 VA: 0xE49678
	[CanvasAttribute] // RVA: 0xE49678 Offset: 0xE49678 VA: 0xE49678
	[NonCanvasAttribute] // RVA: 0xE49678 Offset: 0xE49678 VA: 0xE49678
	[SerializeField] // RVA: 0xE49678 Offset: 0xE49678 VA: 0xE49678
	[TooltipAttribute] // RVA: 0xE49678 Offset: 0xE49678 VA: 0xE49678
	private ChartDivisionAligment alignment; // 0x7C
	[CompilerGeneratedAttribute] // RVA: 0xE496F4 Offset: 0xE496F4 VA: 0xE496F4
	private EventHandler OnDataUpdate; // 0x80
	[CompilerGeneratedAttribute] // RVA: 0xE49704 Offset: 0xE49704 VA: 0xE49704
	private EventHandler OnDataChanged; // 0x88

	// Properties
	public int Total { get; set; }
	public Material Material { get; set; }
	public MaterialTiling MaterialTiling { get; set; }
	public AutoFloat MarkBackLength { get; set; }
	public AutoFloat MarkLength { get; set; }
	public AutoFloat MarkDepth { get; set; }
	public float MarkThickness { get; set; }
	public MonoBehaviour TextPrefab { get; set; }
	public string TextPrefix { get; set; }
	public string TextSuffix { get; set; }
	public int FractionDigits { get; set; }
	public int FontSize { get; set; }
	public float FontSharpness { get; set; }
	public float TextDepth { get; set; }
	public float TextSeperation { get; set; }
	public ChartDivisionAligment Alignment { get; set; }

	// Methods

	// RVA: 0x1D5FA20 Offset: 0x1D5FA20 VA: 0x1D5FA20
	public void ValidateProperites() { }

	// RVA: 0x1D5FB30 Offset: 0x1D5FB30 VA: 0x1D5FB30 Slot: 8
	protected virtual float ValidateTotal(float total) { }

	// RVA: 0x1D5FB34 Offset: 0x1D5FB34 VA: 0x1D5FB34
	public int get_Total() { }

	// RVA: 0x1D5FB3C Offset: 0x1D5FB3C VA: 0x1D5FB3C
	public void set_Total(int value) { }

	// RVA: 0x1D5FB4C Offset: 0x1D5FB4C VA: 0x1D5FB4C
	public Material get_Material() { }

	// RVA: 0x1D5FB54 Offset: 0x1D5FB54 VA: 0x1D5FB54
	public void set_Material(Material value) { }

	// RVA: 0x1D5FB64 Offset: 0x1D5FB64 VA: 0x1D5FB64
	public MaterialTiling get_MaterialTiling() { }

	// RVA: 0x1D5FB6C Offset: 0x1D5FB6C VA: 0x1D5FB6C
	public void set_MaterialTiling(MaterialTiling value) { }

	// RVA: 0x1D5FB7C Offset: 0x1D5FB7C VA: 0x1D5FB7C
	public AutoFloat get_MarkBackLength() { }

	// RVA: 0x1D5FB84 Offset: 0x1D5FB84 VA: 0x1D5FB84
	public void set_MarkBackLength(AutoFloat value) { }

	// RVA: 0x1D5FB94 Offset: 0x1D5FB94 VA: 0x1D5FB94
	public AutoFloat get_MarkLength() { }

	// RVA: 0x1D5FB9C Offset: 0x1D5FB9C VA: 0x1D5FB9C
	public void set_MarkLength(AutoFloat value) { }

	// RVA: 0x1D5FBAC Offset: 0x1D5FBAC VA: 0x1D5FBAC
	public AutoFloat get_MarkDepth() { }

	// RVA: 0x1D5FBB4 Offset: 0x1D5FBB4 VA: 0x1D5FBB4
	public void set_MarkDepth(AutoFloat value) { }

	// RVA: 0x1D5FBC4 Offset: 0x1D5FBC4 VA: 0x1D5FBC4
	public float get_MarkThickness() { }

	// RVA: 0x1D5FBCC Offset: 0x1D5FBCC VA: 0x1D5FBCC
	public void set_MarkThickness(float value) { }

	// RVA: 0x1D5FBDC Offset: 0x1D5FBDC VA: 0x1D5FBDC
	public MonoBehaviour get_TextPrefab() { }

	// RVA: 0x1D5FBE4 Offset: 0x1D5FBE4 VA: 0x1D5FBE4
	public void set_TextPrefab(MonoBehaviour value) { }

	// RVA: 0x1D5FBF4 Offset: 0x1D5FBF4 VA: 0x1D5FBF4
	public string get_TextPrefix() { }

	// RVA: 0x1D5FBFC Offset: 0x1D5FBFC VA: 0x1D5FBFC
	public void set_TextPrefix(string value) { }

	// RVA: 0x1D5FC0C Offset: 0x1D5FC0C VA: 0x1D5FC0C
	public string get_TextSuffix() { }

	// RVA: 0x1D5FC14 Offset: 0x1D5FC14 VA: 0x1D5FC14
	public void set_TextSuffix(string value) { }

	// RVA: 0x1D5FC24 Offset: 0x1D5FC24 VA: 0x1D5FC24
	public int get_FractionDigits() { }

	// RVA: 0x1D5FC2C Offset: 0x1D5FC2C VA: 0x1D5FC2C
	public void set_FractionDigits(int value) { }

	// RVA: 0x1D5FC3C Offset: 0x1D5FC3C VA: 0x1D5FC3C
	public int get_FontSize() { }

	// RVA: 0x1D5FC44 Offset: 0x1D5FC44 VA: 0x1D5FC44
	public void set_FontSize(int value) { }

	// RVA: 0x1D5FC54 Offset: 0x1D5FC54 VA: 0x1D5FC54
	public float get_FontSharpness() { }

	// RVA: 0x1D5FC5C Offset: 0x1D5FC5C VA: 0x1D5FC5C
	public void set_FontSharpness(float value) { }

	// RVA: 0x1D5FC6C Offset: 0x1D5FC6C VA: 0x1D5FC6C
	public float get_TextDepth() { }

	// RVA: 0x1D5FC74 Offset: 0x1D5FC74 VA: 0x1D5FC74
	public void set_TextDepth(float value) { }

	// RVA: 0x1D5FC84 Offset: 0x1D5FC84 VA: 0x1D5FC84
	public float get_TextSeperation() { }

	// RVA: 0x1D5FC8C Offset: 0x1D5FC8C VA: 0x1D5FC8C
	public void set_TextSeperation(float value) { }

	// RVA: 0x1D5FC9C Offset: 0x1D5FC9C VA: 0x1D5FC9C
	public ChartDivisionAligment get_Alignment() { }

	// RVA: 0x1D5FCA4 Offset: 0x1D5FCA4 VA: 0x1D5FCA4
	public void set_Alignment(ChartDivisionAligment value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE64ED8 Offset: 0xE64ED8 VA: 0xE64ED8
	// RVA: 0x1D5FCB4 Offset: 0x1D5FCB4 VA: 0x1D5FCB4
	private void add_OnDataUpdate(EventHandler value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE64EE8 Offset: 0xE64EE8 VA: 0xE64EE8
	// RVA: 0x1D5FD58 Offset: 0x1D5FD58 VA: 0x1D5FD58
	private void remove_OnDataUpdate(EventHandler value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE64EF8 Offset: 0xE64EF8 VA: 0xE64EF8
	// RVA: 0x1D5FDFC Offset: 0x1D5FDFC VA: 0x1D5FDFC
	private void add_OnDataChanged(EventHandler value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE64F08 Offset: 0xE64F08 VA: 0xE64F08
	// RVA: 0x1D5FEA0 Offset: 0x1D5FEA0 VA: 0x1D5FEA0
	private void remove_OnDataChanged(EventHandler value) { }

	// RVA: 0x1D5FF44 Offset: 0x1D5FF44 VA: 0x1D5FF44 Slot: 9
	protected virtual void RaiseOnChanged() { }

	// RVA: 0x1D5FFDC Offset: 0x1D5FFDC VA: 0x1D5FFDC Slot: 4
	private void ChartAndGraph.IInternalSettings.add_InternalOnDataUpdate(EventHandler value) { }

	// RVA: 0x1D5FFE0 Offset: 0x1D5FFE0 VA: 0x1D5FFE0 Slot: 5
	private void ChartAndGraph.IInternalSettings.remove_InternalOnDataUpdate(EventHandler value) { }

	// RVA: 0x1D5FFE4 Offset: 0x1D5FFE4 VA: 0x1D5FFE4 Slot: 6
	private void ChartAndGraph.IInternalSettings.add_InternalOnDataChanged(EventHandler value) { }

	// RVA: 0x1D5FFE8 Offset: 0x1D5FFE8 VA: 0x1D5FFE8 Slot: 7
	private void ChartAndGraph.IInternalSettings.remove_InternalOnDataChanged(EventHandler value) { }

	// RVA: 0x1D5FFEC Offset: 0x1D5FFEC VA: 0x1D5FFEC
	public void .ctor() { }
}

// Namespace: 
