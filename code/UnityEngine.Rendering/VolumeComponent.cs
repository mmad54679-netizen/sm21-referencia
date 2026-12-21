// namespace: UnityEngine.Rendering
// kind: class
// source: dump.cs lines 315033-315100

public class VolumeComponent : ScriptableObject // TypeDefIndex: 5164
{
	// Fields
	public bool active; // 0x18
	[CompilerGeneratedAttribute] // RVA: 0xDF560C Offset: 0xDF560C VA: 0xDF560C
	private string <displayName>k__BackingField; // 0x20
	[CompilerGeneratedAttribute] // RVA: 0xDF561C Offset: 0xDF561C VA: 0xDF561C
	private ReadOnlyCollection<VolumeParameter> <parameters>k__BackingField; // 0x28
	[SerializeField] // RVA: 0xDF562C Offset: 0xDF562C VA: 0xDF562C
	private bool m_AdvancedMode; // 0x30

	// Properties
	public string displayName { get; set; }
	public ReadOnlyCollection<VolumeParameter> parameters { get; set; }

	// Methods

	[CompilerGeneratedAttribute] // RVA: 0xDF5DD8 Offset: 0xDF5DD8 VA: 0xDF5DD8
	// RVA: 0x2B4AAF4 Offset: 0x2B4AAF4 VA: 0x2B4AAF4
	public string get_displayName() { }

	[CompilerGeneratedAttribute] // RVA: 0xDF5DE8 Offset: 0xDF5DE8 VA: 0xDF5DE8
	// RVA: 0x2B4AAFC Offset: 0x2B4AAFC VA: 0x2B4AAFC
	protected void set_displayName(string value) { }

	[CompilerGeneratedAttribute] // RVA: 0xDF5DF8 Offset: 0xDF5DF8 VA: 0xDF5DF8
	// RVA: 0x2B4AB04 Offset: 0x2B4AB04 VA: 0x2B4AB04
	public ReadOnlyCollection<VolumeParameter> get_parameters() { }

	[CompilerGeneratedAttribute] // RVA: 0xDF5E08 Offset: 0xDF5E08 VA: 0xDF5E08
	// RVA: 0x2B4AB0C Offset: 0x2B4AB0C VA: 0x2B4AB0C
	private void set_parameters(ReadOnlyCollection<VolumeParameter> value) { }

	// RVA: 0x2B4AB14 Offset: 0x2B4AB14 VA: 0x2B4AB14 Slot: 4
	protected virtual void OnEnable() { }

	// RVA: 0x2B4AF24 Offset: 0x2B4AF24 VA: 0x2B4AF24 Slot: 5
	protected virtual void OnDisable() { }

	// RVA: 0x2B4B128 Offset: 0x2B4B128 VA: 0x2B4B128 Slot: 6
	public virtual void Override(VolumeComponent state, float interpFactor) { }

	// RVA: 0x2B4B260 Offset: 0x2B4B260 VA: 0x2B4B260
	public void SetAllOverridesTo(bool state) { }

	// RVA: 0x2B4B270 Offset: 0x2B4B270 VA: 0x2B4B270
	private void SetAllOverridesTo(IEnumerable<VolumeParameter> enumerable, bool state) { }

	// RVA: 0x2B4B720 Offset: 0x2B4B720 VA: 0x2B4B720 Slot: 2
	public override int GetHashCode() { }

	// RVA: 0x2B4B7E4 Offset: 0x2B4B7E4 VA: 0x2B4B7E4 Slot: 7
	protected virtual void OnDestroy() { }

	// RVA: 0x2B4B7E8 Offset: 0x2B4B7E8 VA: 0x2B4B7E8
	public void Release() { }

	// RVA: 0x2B4B890 Offset: 0x2B4B890 VA: 0x2B4B890
	public void .ctor() { }

	[CompilerGeneratedAttribute] // RVA: 0xDF5E18 Offset: 0xDF5E18 VA: 0xDF5E18
	// RVA: 0x2B4B8F0 Offset: 0x2B4B8F0 VA: 0x2B4B8F0
	private VolumeParameter <OnEnable>b__10_2(FieldInfo t) { }
}

// Namespace: 
[CompilerGeneratedAttribute] // RVA: 0xDF50EC Offset: 0xDF50EC VA: 0xDF50EC
[Serializable]
