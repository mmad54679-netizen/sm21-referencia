// namespace: UnityEngine.Rendering
// kind: class
// source: dump.cs lines 315268-315345

public abstract class VolumeParameter // TypeDefIndex: 5169
{
	// Fields
	public const string k_DebuggerDisplay = "{m_Value} ({m_OverrideState})";
	[SerializeField] // RVA: 0xDF565C Offset: 0xDF565C VA: 0xDF565C
	protected bool m_OverrideState; // 0x10

	// Properties
	public virtual bool overrideState { get; set; }

	// Methods

	// RVA: 0x2B4D814 Offset: 0x2B4D814 VA: 0x2B4D814 Slot: 4
	public virtual bool get_overrideState() { }

	// RVA: 0x2B4D81C Offset: 0x2B4D81C VA: 0x2B4D81C Slot: 5
	public virtual void set_overrideState(bool value) { }

	// RVA: -1 Offset: -1 Slot: 6
	internal abstract void Interp(VolumeParameter from, VolumeParameter to, float t);

	// RVA: -1 Offset: -1
	public T GetValue<T>() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x1725070 Offset: 0x1725070 VA: 0x1725070
	|-VolumeParameter.GetValue<bool>
	|
	|-RVA: 0x1725110 Offset: 0x1725110 VA: 0x1725110
	|-VolumeParameter.GetValue<int>
	|
	|-RVA: 0x17251B0 Offset: 0x17251B0 VA: 0x17251B0
	|-VolumeParameter.GetValue<Int32Enum>
	|
	|-RVA: 0x1725250 Offset: 0x1725250 VA: 0x1725250
	|-VolumeParameter.GetValue<object>
	|
	|-RVA: 0x17252F0 Offset: 0x17252F0 VA: 0x17252F0
	|-VolumeParameter.GetValue<float>
	|
	|-RVA: 0x1725390 Offset: 0x1725390 VA: 0x1725390
	|-VolumeParameter.GetValue<Color>
	|
	|-RVA: 0x1725430 Offset: 0x1725430 VA: 0x1725430
	|-VolumeParameter.GetValue<LayerMask>
	|
	|-RVA: 0x17254D8 Offset: 0x17254D8 VA: 0x17254D8
	|-VolumeParameter.GetValue<Vector2>
	|
	|-RVA: 0x1725578 Offset: 0x1725578 VA: 0x1725578
	|-VolumeParameter.GetValue<Vector3>
	|
	|-RVA: 0x1725618 Offset: 0x1725618 VA: 0x1725618
	|-VolumeParameter.GetValue<Vector4>
	*/

	// RVA: -1 Offset: -1 Slot: 7
	public abstract void SetValue(VolumeParameter parameter);

	// RVA: 0x2B4D828 Offset: 0x2B4D828 VA: 0x2B4D828 Slot: 8
	protected internal virtual void OnEnable() { }

	// RVA: 0x2B4D82C Offset: 0x2B4D82C VA: 0x2B4D82C Slot: 9
	protected internal virtual void OnDisable() { }

	// RVA: 0x2B4B5CC Offset: 0x2B4B5CC VA: 0x2B4B5CC
	public static bool IsObjectParameter(Type type) { }

	// RVA: 0x2B4D830 Offset: 0x2B4D830 VA: 0x2B4D830 Slot: 10
	public virtual void Release() { }

	// RVA: 0x2B4D834 Offset: 0x2B4D834 VA: 0x2B4D834
	protected void .ctor() { }
}

// Namespace: UnityEngine.Rendering
[DebuggerDisplayAttribute] // RVA: 0xDF4834 Offset: 0xDF4834 VA: 0xDF4834
[Serializable]
