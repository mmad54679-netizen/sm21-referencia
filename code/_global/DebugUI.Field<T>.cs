// namespace: (global)
// kind: class
// source: dump.cs lines 311937-312315

public abstract class DebugUI.Field<T> : DebugUI.Widget, DebugUI.IValueField // TypeDefIndex: 5087
{
	// Fields
	[CompilerGeneratedAttribute] // RVA: 0xDF571C Offset: 0xDF571C VA: 0xDF571C
	private Func<T> <getter>k__BackingField; // 0x0
	[CompilerGeneratedAttribute] // RVA: 0xDF572C Offset: 0xDF572C VA: 0xDF572C
	private Action<T> <setter>k__BackingField; // 0x0
	public Action<DebugUI.Field<T>, T> onValueChanged; // 0x0

	// Properties
	public Func<T> getter { get; set; }
	public Action<T> setter { get; set; }

	// Methods

	[CompilerGeneratedAttribute] // RVA: 0xDF7300 Offset: 0xDF7300 VA: 0xDF7300
	// RVA: -1 Offset: -1
	public Func<T> get_getter() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x252A65C Offset: 0x252A65C VA: 0x252A65C
	|-DebugUI.Field<bool>.get_getter
	|
	|-RVA: 0x252A9D8 Offset: 0x252A9D8 VA: 0x252A9D8
	|-DebugUI.Field<int>.get_getter
	|
	|-RVA: 0x252AD40 Offset: 0x252AD40 VA: 0x252AD40
	|-DebugUI.Field<object>.get_getter
	|
	|-RVA: 0x252B008 Offset: 0x252B008 VA: 0x252B008
	|-DebugUI.Field<float>.get_getter
	|
	|-RVA: 0x252B36C Offset: 0x252B36C VA: 0x252B36C
	|-DebugUI.Field<uint>.get_getter
	|
	|-RVA: 0x252B6D4 Offset: 0x252B6D4 VA: 0x252B6D4
	|-DebugUI.Field<Color>.get_getter
	|
	|-RVA: 0x252BA68 Offset: 0x252BA68 VA: 0x252BA68
	|-DebugUI.Field<Vector2>.get_getter
	|
	|-RVA: 0x252BDD0 Offset: 0x252BDD0 VA: 0x252BDD0
	|-DebugUI.Field<Vector3>.get_getter
	|
	|-RVA: 0x252C168 Offset: 0x252C168 VA: 0x252C168
	|-DebugUI.Field<Vector4>.get_getter
	*/

	[CompilerGeneratedAttribute] // RVA: 0xDF7310 Offset: 0xDF7310 VA: 0xDF7310
	// RVA: -1 Offset: -1
	public void set_getter(Func<T> value) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x252A664 Offset: 0x252A664 VA: 0x252A664
	|-DebugUI.Field<bool>.set_getter
	|
	|-RVA: 0x252A9E0 Offset: 0x252A9E0 VA: 0x252A9E0
	|-DebugUI.Field<int>.set_getter
	|
	|-RVA: 0x252AD48 Offset: 0x252AD48 VA: 0x252AD48
	|-DebugUI.Field<object>.set_getter
	|
	|-RVA: 0x252B010 Offset: 0x252B010 VA: 0x252B010
	|-DebugUI.Field<float>.set_getter
	|
	|-RVA: 0x252B374 Offset: 0x252B374 VA: 0x252B374
	|-DebugUI.Field<uint>.set_getter
	|
	|-RVA: 0x252B6DC Offset: 0x252B6DC VA: 0x252B6DC
	|-DebugUI.Field<Color>.set_getter
	|
	|-RVA: 0x252BA70 Offset: 0x252BA70 VA: 0x252BA70
	|-DebugUI.Field<Vector2>.set_getter
	|
	|-RVA: 0x252BDD8 Offset: 0x252BDD8 VA: 0x252BDD8
	|-DebugUI.Field<Vector3>.set_getter
	|
	|-RVA: 0x252C170 Offset: 0x252C170 VA: 0x252C170
	|-DebugUI.Field<Vector4>.set_getter
	*/

	[CompilerGeneratedAttribute] // RVA: 0xDF7320 Offset: 0xDF7320 VA: 0xDF7320
	// RVA: -1 Offset: -1
	public Action<T> get_setter() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x252A66C Offset: 0x252A66C VA: 0x252A66C
	|-DebugUI.Field<bool>.get_setter
	|
	|-RVA: 0x252A9E8 Offset: 0x252A9E8 VA: 0x252A9E8
	|-DebugUI.Field<int>.get_setter
	|
	|-RVA: 0x252AD50 Offset: 0x252AD50 VA: 0x252AD50
	|-DebugUI.Field<object>.get_setter
	|
	|-RVA: 0x252B018 Offset: 0x252B018 VA: 0x252B018
	|-DebugUI.Field<float>.get_setter
	|
	|-RVA: 0x252B37C Offset: 0x252B37C VA: 0x252B37C
	|-DebugUI.Field<uint>.get_setter
	|
	|-RVA: 0x252B6E4 Offset: 0x252B6E4 VA: 0x252B6E4
	|-DebugUI.Field<Color>.get_setter
	|
	|-RVA: 0x252BA78 Offset: 0x252BA78 VA: 0x252BA78
	|-DebugUI.Field<Vector2>.get_setter
	|
	|-RVA: 0x252BDE0 Offset: 0x252BDE0 VA: 0x252BDE0
	|-DebugUI.Field<Vector3>.get_setter
	|
	|-RVA: 0x252C178 Offset: 0x252C178 VA: 0x252C178
	|-DebugUI.Field<Vector4>.get_setter
	*/

	[CompilerGeneratedAttribute] // RVA: 0xDF7330 Offset: 0xDF7330 VA: 0xDF7330
	// RVA: -1 Offset: -1
	public void set_setter(Action<T> value) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x252A674 Offset: 0x252A674 VA: 0x252A674
	|-DebugUI.Field<bool>.set_setter
	|
	|-RVA: 0x252A9F0 Offset: 0x252A9F0 VA: 0x252A9F0
	|-DebugUI.Field<int>.set_setter
	|
	|-RVA: 0x252AD58 Offset: 0x252AD58 VA: 0x252AD58
	|-DebugUI.Field<object>.set_setter
	|
	|-RVA: 0x252B020 Offset: 0x252B020 VA: 0x252B020
	|-DebugUI.Field<float>.set_setter
	|
	|-RVA: 0x252B384 Offset: 0x252B384 VA: 0x252B384
	|-DebugUI.Field<uint>.set_setter
	|
	|-RVA: 0x252B6EC Offset: 0x252B6EC VA: 0x252B6EC
	|-DebugUI.Field<Color>.set_setter
	|
	|-RVA: 0x252BA80 Offset: 0x252BA80 VA: 0x252BA80
	|-DebugUI.Field<Vector2>.set_setter
	|
	|-RVA: 0x252BDE8 Offset: 0x252BDE8 VA: 0x252BDE8
	|-DebugUI.Field<Vector3>.set_setter
	|
	|-RVA: 0x252C180 Offset: 0x252C180 VA: 0x252C180
	|-DebugUI.Field<Vector4>.set_setter
	*/

	// RVA: -1 Offset: -1 Slot: 14
	private object UnityEngine.Rendering.DebugUI.IValueField.ValidateValue(object value) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x252A67C Offset: 0x252A67C VA: 0x252A67C
	|-DebugUI.Field<bool>.UnityEngine.Rendering.DebugUI.IValueField.ValidateValue
	|
	|-RVA: 0x252AD60 Offset: 0x252AD60 VA: 0x252AD60
	|-DebugUI.Field<Enum>.UnityEngine.Rendering.DebugUI.IValueField.ValidateValue
	|-DebugUI.Field<object>.UnityEngine.Rendering.DebugUI.IValueField.ValidateValue
	|
	|-RVA: 0x252A9F8 Offset: 0x252A9F8 VA: 0x252A9F8
	|-DebugUI.Field<int>.UnityEngine.Rendering.DebugUI.IValueField.ValidateValue
	|
	|-RVA: 0x252B028 Offset: 0x252B028 VA: 0x252B028
	|-DebugUI.Field<float>.UnityEngine.Rendering.DebugUI.IValueField.ValidateValue
	|
	|-RVA: 0x252B38C Offset: 0x252B38C VA: 0x252B38C
	|-DebugUI.Field<uint>.UnityEngine.Rendering.DebugUI.IValueField.ValidateValue
	|
	|-RVA: 0x252B6F4 Offset: 0x252B6F4 VA: 0x252B6F4
	|-DebugUI.Field<Color>.UnityEngine.Rendering.DebugUI.IValueField.ValidateValue
	|
	|-RVA: 0x252BA88 Offset: 0x252BA88 VA: 0x252BA88
	|-DebugUI.Field<Vector2>.UnityEngine.Rendering.DebugUI.IValueField.ValidateValue
	|
	|-RVA: 0x252BDF0 Offset: 0x252BDF0 VA: 0x252BDF0
	|-DebugUI.Field<Vector3>.UnityEngine.Rendering.DebugUI.IValueField.ValidateValue
	|
	|-RVA: 0x252C188 Offset: 0x252C188 VA: 0x252C188
	|-DebugUI.Field<Vector4>.UnityEngine.Rendering.DebugUI.IValueField.ValidateValue
	*/

	// RVA: -1 Offset: -1 Slot: 15
	public virtual T ValidateValue(T value) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x252A744 Offset: 0x252A744 VA: 0x252A744
	|-DebugUI.Field<bool>.ValidateValue
	|
	|-RVA: 0x252ADE4 Offset: 0x252ADE4 VA: 0x252ADE4
	|-DebugUI.Field<Enum>.ValidateValue
	|-DebugUI.Field<object>.ValidateValue
	|
	|-RVA: 0x252AABC Offset: 0x252AABC VA: 0x252AABC
	|-DebugUI.Field<int>.ValidateValue
	|
	|-RVA: 0x252B0EC Offset: 0x252B0EC VA: 0x252B0EC
	|-DebugUI.Field<float>.ValidateValue
	|
	|-RVA: 0x252B450 Offset: 0x252B450 VA: 0x252B450
	|-DebugUI.Field<uint>.ValidateValue
	|
	|-RVA: 0x252B7C0 Offset: 0x252B7C0 VA: 0x252B7C0
	|-DebugUI.Field<Color>.ValidateValue
	|
	|-RVA: 0x252BB4C Offset: 0x252BB4C VA: 0x252BB4C
	|-DebugUI.Field<Vector2>.ValidateValue
	|
	|-RVA: 0x252BEBC Offset: 0x252BEBC VA: 0x252BEBC
	|-DebugUI.Field<Vector3>.ValidateValue
	|
	|-RVA: 0x252C254 Offset: 0x252C254 VA: 0x252C254
	|-DebugUI.Field<Vector4>.ValidateValue
	*/

	// RVA: -1 Offset: -1 Slot: 12
	private object UnityEngine.Rendering.DebugUI.IValueField.GetValue() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x252A74C Offset: 0x252A74C VA: 0x252A74C
	|-DebugUI.Field<bool>.UnityEngine.Rendering.DebugUI.IValueField.GetValue
	|
	|-RVA: 0x252ADEC Offset: 0x252ADEC VA: 0x252ADEC
	|-DebugUI.Field<Enum>.UnityEngine.Rendering.DebugUI.IValueField.GetValue
	|-DebugUI.Field<object>.UnityEngine.Rendering.DebugUI.IValueField.GetValue
	|
	|-RVA: 0x252AAC4 Offset: 0x252AAC4 VA: 0x252AAC4
	|-DebugUI.Field<int>.UnityEngine.Rendering.DebugUI.IValueField.GetValue
	|
	|-RVA: 0x252B0F0 Offset: 0x252B0F0 VA: 0x252B0F0
	|-DebugUI.Field<float>.UnityEngine.Rendering.DebugUI.IValueField.GetValue
	|
	|-RVA: 0x252B458 Offset: 0x252B458 VA: 0x252B458
	|-DebugUI.Field<uint>.UnityEngine.Rendering.DebugUI.IValueField.GetValue
	|
	|-RVA: 0x252B7C4 Offset: 0x252B7C4 VA: 0x252B7C4
	|-DebugUI.Field<Color>.UnityEngine.Rendering.DebugUI.IValueField.GetValue
	|
	|-RVA: 0x252BB50 Offset: 0x252BB50 VA: 0x252BB50
	|-DebugUI.Field<Vector2>.UnityEngine.Rendering.DebugUI.IValueField.GetValue
	|
	|-RVA: 0x252BEC0 Offset: 0x252BEC0 VA: 0x252BEC0
	|-DebugUI.Field<Vector3>.UnityEngine.Rendering.DebugUI.IValueField.GetValue
	|
	|-RVA: 0x252C258 Offset: 0x252C258 VA: 0x252C258
	|-DebugUI.Field<Vector4>.UnityEngine.Rendering.DebugUI.IValueField.GetValue
	*/

	// RVA: -1 Offset: -1
	public T GetValue() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x252A7B4 Offset: 0x252A7B4 VA: 0x252A7B4
	|-DebugUI.Field<bool>.GetValue
	|
	|-RVA: 0x252AE10 Offset: 0x252AE10 VA: 0x252AE10
	|-DebugUI.Field<Enum>.GetValue
	|-DebugUI.Field<object>.GetValue
	|
	|-RVA: 0x252AB28 Offset: 0x252AB28 VA: 0x252AB28
	|-DebugUI.Field<int>.GetValue
	|
	|-RVA: 0x252B154 Offset: 0x252B154 VA: 0x252B154
	|-DebugUI.Field<float>.GetValue
	|
	|-RVA: 0x252B4BC Offset: 0x252B4BC VA: 0x252B4BC
	|-DebugUI.Field<uint>.GetValue
	|
	|-RVA: 0x252B834 Offset: 0x252B834 VA: 0x252B834
	|-DebugUI.Field<Color>.GetValue
	|
	|-RVA: 0x252BBB4 Offset: 0x252BBB4 VA: 0x252BBB4
	|-DebugUI.Field<Vector2>.GetValue
	|
	|-RVA: 0x252BF30 Offset: 0x252BF30 VA: 0x252BF30
	|-DebugUI.Field<Vector3>.GetValue
	|
	|-RVA: 0x252C2C8 Offset: 0x252C2C8 VA: 0x252C2C8
	|-DebugUI.Field<Vector4>.GetValue
	*/

	// RVA: -1 Offset: -1 Slot: 13
	public void SetValue(object value) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x252A800 Offset: 0x252A800 VA: 0x252A800
	|-DebugUI.Field<bool>.SetValue
	|
	|-RVA: 0x252AE5C Offset: 0x252AE5C VA: 0x252AE5C
	|-DebugUI.Field<Enum>.SetValue
	|-DebugUI.Field<object>.SetValue
	|
	|-RVA: 0x252AB74 Offset: 0x252AB74 VA: 0x252AB74
	|-DebugUI.Field<int>.SetValue
	|
	|-RVA: 0x252B1A0 Offset: 0x252B1A0 VA: 0x252B1A0
	|-DebugUI.Field<float>.SetValue
	|
	|-RVA: 0x252B508 Offset: 0x252B508 VA: 0x252B508
	|-DebugUI.Field<uint>.SetValue
	|
	|-RVA: 0x252B880 Offset: 0x252B880 VA: 0x252B880
	|-DebugUI.Field<Color>.SetValue
	|
	|-RVA: 0x252BC00 Offset: 0x252BC00 VA: 0x252BC00
	|-DebugUI.Field<Vector2>.SetValue
	|
	|-RVA: 0x252BF7C Offset: 0x252BF7C VA: 0x252BF7C
	|-DebugUI.Field<Vector3>.SetValue
	|
	|-RVA: 0x252C314 Offset: 0x252C314 VA: 0x252C314
	|-DebugUI.Field<Vector4>.SetValue
	*/

	// RVA: -1 Offset: -1
	public void SetValue(T value) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x252A8A4 Offset: 0x252A8A4 VA: 0x252A8A4
	|-DebugUI.Field<bool>.SetValue
	|
	|-RVA: 0x252AC18 Offset: 0x252AC18 VA: 0x252AC18
	|-DebugUI.Field<int>.SetValue
	|
	|-RVA: 0x252AEFC Offset: 0x252AEFC VA: 0x252AEFC
	|-DebugUI.Field<object>.SetValue
	|
	|-RVA: 0x252B244 Offset: 0x252B244 VA: 0x252B244
	|-DebugUI.Field<float>.SetValue
	|
	|-RVA: 0x252B5AC Offset: 0x252B5AC VA: 0x252B5AC
	|-DebugUI.Field<uint>.SetValue
	|
	|-RVA: 0x252B928 Offset: 0x252B928 VA: 0x252B928
	|-DebugUI.Field<Color>.SetValue
	|
	|-RVA: 0x252BCA4 Offset: 0x252BCA4 VA: 0x252BCA4
	|-DebugUI.Field<Vector2>.SetValue
	|
	|-RVA: 0x252C024 Offset: 0x252C024 VA: 0x252C024
	|-DebugUI.Field<Vector3>.SetValue
	|
	|-RVA: 0x252C3BC Offset: 0x252C3BC VA: 0x252C3BC
	|-DebugUI.Field<Vector4>.SetValue
	*/

	// RVA: -1 Offset: -1
	protected void .ctor() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x252A9C0 Offset: 0x252A9C0 VA: 0x252A9C0
	|-DebugUI.Field<bool>..ctor
	|
	|-RVA: 0x252AFF0 Offset: 0x252AFF0 VA: 0x252AFF0
	|-DebugUI.Field<Enum>..ctor
	|-DebugUI.Field<object>..ctor
	|
	|-RVA: 0x252AD28 Offset: 0x252AD28 VA: 0x252AD28
	|-DebugUI.Field<int>..ctor
	|
	|-RVA: 0x252B354 Offset: 0x252B354 VA: 0x252B354
	|-DebugUI.Field<float>..ctor
	|
	|-RVA: 0x252B6BC Offset: 0x252B6BC VA: 0x252B6BC
	|-DebugUI.Field<uint>..ctor
	|
	|-RVA: 0x252BA50 Offset: 0x252BA50 VA: 0x252BA50
	|-DebugUI.Field<Color>..ctor
	|
	|-RVA: 0x252BDB8 Offset: 0x252BDB8 VA: 0x252BDB8
	|-DebugUI.Field<Vector2>..ctor
	|
	|-RVA: 0x252C150 Offset: 0x252C150 VA: 0x252C150
	|-DebugUI.Field<Vector3>..ctor
	|
	|-RVA: 0x252C4E4 Offset: 0x252C4E4 VA: 0x252C4E4
	|-DebugUI.Field<Vector4>..ctor
	*/
}

// Namespace: 
