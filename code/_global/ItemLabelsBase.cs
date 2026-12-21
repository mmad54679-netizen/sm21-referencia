// namespace: (global)
// kind: class
// source: dump.cs lines 434050-434137

public abstract class ItemLabelsBase : ChartSettingItemBase, ISerializationCallbackReceiver // TypeDefIndex: 8126
{
	// Fields
	[SerializeField] // RVA: 0xE3D730 Offset: 0xE3D730 VA: 0xE3D730
	[TooltipAttribute] // RVA: 0xE3D730 Offset: 0xE3D730 VA: 0xE3D730
	private MonoBehaviour textPrefab; // 0x30
	[SerializeField] // RVA: 0xE3D77C Offset: 0xE3D77C VA: 0xE3D77C
	[TooltipAttribute] // RVA: 0xE3D77C Offset: 0xE3D77C VA: 0xE3D77C
	private TextFormatting textFormat; // 0x38
	[SerializeField] // RVA: 0xE3D7C8 Offset: 0xE3D7C8 VA: 0xE3D7C8
	[TooltipAttribute] // RVA: 0xE3D7C8 Offset: 0xE3D7C8 VA: 0xE3D7C8
	private int fontSize; // 0x40
	[SerializeField] // RVA: 0xE3D814 Offset: 0xE3D814 VA: 0xE3D814
	[RangeAttribute] // RVA: 0xE3D814 Offset: 0xE3D814 VA: 0xE3D814
	[TooltipAttribute] // RVA: 0xE3D814 Offset: 0xE3D814 VA: 0xE3D814
	private float fontSharpness; // 0x44
	[SerializeField] // RVA: 0xE3D878 Offset: 0xE3D878 VA: 0xE3D878
	[TooltipAttribute] // RVA: 0xE3D878 Offset: 0xE3D878 VA: 0xE3D878
	private float seperation; // 0x48
	[SerializeField] // RVA: 0xE3D8C4 Offset: 0xE3D8C4 VA: 0xE3D8C4
	[TooltipAttribute] // RVA: 0xE3D8C4 Offset: 0xE3D8C4 VA: 0xE3D8C4
	private ChartOrientedSize location; // 0x50

	// Properties
	public MonoBehaviour TextPrefab { get; set; }
	public TextFormatting TextFormat { get; set; }
	public int FontSize { get; set; }
	public float FontSharpness { get; set; }
	public float Seperation { get; set; }
	public ChartOrientedSize Location { get; set; }

	// Methods

	// RVA: 0x16883D0 Offset: 0x16883D0 VA: 0x16883D0
	public MonoBehaviour get_TextPrefab() { }

	// RVA: 0x16883D8 Offset: 0x16883D8 VA: 0x16883D8
	public void set_TextPrefab(MonoBehaviour value) { }

	// RVA: 0x16883E8 Offset: 0x16883E8 VA: 0x16883E8
	public void .ctor() { }

	// RVA: 0x16884A8 Offset: 0x16884A8 VA: 0x16884A8
	private void AddChildObjects() { }

	// RVA: 0x16884BC Offset: 0x16884BC VA: 0x16884BC
	public TextFormatting get_TextFormat() { }

	// RVA: 0x16884C4 Offset: 0x16884C4 VA: 0x16884C4
	public void set_TextFormat(TextFormatting value) { }

	// RVA: 0x16884D4 Offset: 0x16884D4 VA: 0x16884D4
	public int get_FontSize() { }

	// RVA: 0x16884DC Offset: 0x16884DC VA: 0x16884DC
	public void set_FontSize(int value) { }

	// RVA: 0x16884EC Offset: 0x16884EC VA: 0x16884EC
	public float get_FontSharpness() { }

	// RVA: 0x16884F4 Offset: 0x16884F4 VA: 0x16884F4
	public void set_FontSharpness(float value) { }

	// RVA: 0x1688504 Offset: 0x1688504 VA: 0x1688504
	public float get_Seperation() { }

	// RVA: 0x168850C Offset: 0x168850C VA: 0x168850C
	public void set_Seperation(float value) { }

	// RVA: 0x168851C Offset: 0x168851C VA: 0x168851C Slot: 18
	public virtual void ValidateProperties() { }

	// RVA: 0x16885AC Offset: 0x16885AC VA: 0x16885AC
	public ChartOrientedSize get_Location() { }

	// RVA: 0x16885B4 Offset: 0x16885B4 VA: 0x16885B4
	public void set_Location(ChartOrientedSize value) { }

	// RVA: 0x16885C4 Offset: 0x16885C4 VA: 0x16885C4 Slot: 16
	private void UnityEngine.ISerializationCallbackReceiver.OnBeforeSerialize() { }

	// RVA: 0x16885C8 Offset: 0x16885C8 VA: 0x16885C8 Slot: 17
	private void UnityEngine.ISerializationCallbackReceiver.OnAfterDeserialize() { }
}

// Namespace: 
[RequireComponent] // RVA: 0xE377E0 Offset: 0xE377E0 VA: 0xE377E0
[ExecuteInEditMode] // RVA: 0xE377E0 Offset: 0xE377E0 VA: 0xE377E0
