// namespace: UnityEngine
// kind: class
// source: dump.cs lines 275109-275390

public class Transform : Component, IEnumerable // TypeDefIndex: 4037
{
	// Properties
	public Vector3 position { get; set; }
	public Vector3 localPosition { get; set; }
	public Vector3 eulerAngles { get; set; }
	public Vector3 localEulerAngles { get; set; }
	public Vector3 right { get; }
	public Vector3 up { get; }
	public Vector3 forward { get; }
	public Quaternion rotation { get; set; }
	public Quaternion localRotation { get; set; }
	public Vector3 localScale { get; set; }
	public Transform parent { get; set; }
	internal Transform parentInternal { get; set; }
	public Matrix4x4 worldToLocalMatrix { get; }
	public Matrix4x4 localToWorldMatrix { get; }
	public Transform root { get; }
	public int childCount { get; }
	public Vector3 lossyScale { get; }
	[NativePropertyAttribute] // RVA: 0xDBE6C8 Offset: 0xDBE6C8 VA: 0xDBE6C8
	public bool hasChanged { get; set; }

	// Methods

	// RVA: 0x2AF9D4C Offset: 0x2AF9D4C VA: 0x2AF9D4C
	protected void .ctor() { }

	// RVA: 0x2AF9D54 Offset: 0x2AF9D54 VA: 0x2AF9D54
	public Vector3 get_position() { }

	// RVA: 0x2AF9E04 Offset: 0x2AF9E04 VA: 0x2AF9E04
	public void set_position(Vector3 value) { }

	// RVA: 0x2AF9EAC Offset: 0x2AF9EAC VA: 0x2AF9EAC
	public Vector3 get_localPosition() { }

	// RVA: 0x2AF9F5C Offset: 0x2AF9F5C VA: 0x2AF9F5C
	public void set_localPosition(Vector3 value) { }

	// RVA: 0x2AFA004 Offset: 0x2AFA004 VA: 0x2AFA004
	public Vector3 get_eulerAngles() { }

	// RVA: 0x2AFA090 Offset: 0x2AFA090 VA: 0x2AFA090
	public void set_eulerAngles(Vector3 value) { }

	// RVA: 0x2AFA17C Offset: 0x2AFA17C VA: 0x2AFA17C
	public Vector3 get_localEulerAngles() { }

	// RVA: 0x2AFA208 Offset: 0x2AFA208 VA: 0x2AFA208
	public void set_localEulerAngles(Vector3 value) { }

	// RVA: 0x2AFA2F4 Offset: 0x2AFA2F4 VA: 0x2AFA2F4
	public Vector3 get_right() { }

	// RVA: 0x2AFA448 Offset: 0x2AFA448 VA: 0x2AFA448
	public Vector3 get_up() { }

	// RVA: 0x2AFA59C Offset: 0x2AFA59C VA: 0x2AFA59C
	public Vector3 get_forward() { }

	// RVA: 0x2AFA034 Offset: 0x2AFA034 VA: 0x2AFA034
	public Quaternion get_rotation() { }

	// RVA: 0x2AFA124 Offset: 0x2AFA124 VA: 0x2AFA124
	public void set_rotation(Quaternion value) { }

	// RVA: 0x2AFA1AC Offset: 0x2AFA1AC VA: 0x2AFA1AC
	public Quaternion get_localRotation() { }

	// RVA: 0x2AFA29C Offset: 0x2AFA29C VA: 0x2AFA29C
	public void set_localRotation(Quaternion value) { }

	// RVA: 0x2AFA830 Offset: 0x2AFA830 VA: 0x2AFA830
	public Vector3 get_localScale() { }

	// RVA: 0x2AFA8E0 Offset: 0x2AFA8E0 VA: 0x2AFA8E0
	public void set_localScale(Vector3 value) { }

	// RVA: 0x2AFA988 Offset: 0x2AFA988 VA: 0x2AFA988
	public Transform get_parent() { }

	// RVA: 0x2AFAA08 Offset: 0x2AFAA08 VA: 0x2AFAA08
	public void set_parent(Transform value) { }

	// RVA: 0x2AFA9C8 Offset: 0x2AFA9C8 VA: 0x2AFA9C8
	internal Transform get_parentInternal() { }

	// RVA: 0x2AFAAD4 Offset: 0x2AFAAD4 VA: 0x2AFAAD4
	internal void set_parentInternal(Transform value) { }

	// RVA: 0x2AFAB28 Offset: 0x2AFAB28 VA: 0x2AFAB28
	private Transform GetParent() { }

	// RVA: 0x2AFAB68 Offset: 0x2AFAB68 VA: 0x2AFAB68
	public void SetParent(Transform p) { }

	[FreeFunctionAttribute] // RVA: 0xDBA17C Offset: 0xDBA17C VA: 0xDBA17C
	// RVA: 0x2AFABBC Offset: 0x2AFABBC VA: 0x2AFABBC
	public void SetParent(Transform parent, bool worldPositionStays) { }

	// RVA: 0x2AFAC14 Offset: 0x2AFAC14 VA: 0x2AFAC14
	public Matrix4x4 get_worldToLocalMatrix() { }

	// RVA: 0x2AFACDC Offset: 0x2AFACDC VA: 0x2AFACDC
	public Matrix4x4 get_localToWorldMatrix() { }

	// RVA: 0x2AFADA4 Offset: 0x2AFADA4 VA: 0x2AFADA4
	public void Translate(Vector3 translation, Space relativeTo) { }

	// RVA: 0x2AFAF28 Offset: 0x2AFAF28 VA: 0x2AFAF28
	public void Translate(Vector3 translation) { }

	// RVA: 0x2AFAF30 Offset: 0x2AFAF30 VA: 0x2AFAF30
	public void Translate(float x, float y, float z) { }

	// RVA: 0x2AFAF44 Offset: 0x2AFAF44 VA: 0x2AFAF44
	public void Rotate(Vector3 eulers, Space relativeTo) { }

	// RVA: 0x2AFB160 Offset: 0x2AFB160 VA: 0x2AFB160
	public void Rotate(Vector3 eulers) { }

	[NativeMethodAttribute] // RVA: 0xDBA1C0 Offset: 0xDBA1C0 VA: 0xDBA1C0
	// RVA: 0x2AFB168 Offset: 0x2AFB168 VA: 0x2AFB168
	internal void RotateAroundInternal(Vector3 axis, float angle) { }

	// RVA: 0x2AFB230 Offset: 0x2AFB230 VA: 0x2AFB230
	public void Rotate(Vector3 axis, float angle, Space relativeTo) { }

	// RVA: 0x2AFB2C8 Offset: 0x2AFB2C8 VA: 0x2AFB2C8
	public void Rotate(Vector3 axis, float angle) { }

	// RVA: 0x2AFB2D0 Offset: 0x2AFB2D0 VA: 0x2AFB2D0
	public void LookAt(Transform target, Vector3 worldUp) { }

	// RVA: 0x2AFB3A4 Offset: 0x2AFB3A4 VA: 0x2AFB3A4
	public void LookAt(Transform target) { }

	// RVA: 0x2AFB3A0 Offset: 0x2AFB3A0 VA: 0x2AFB3A0
	public void LookAt(Vector3 worldPosition, Vector3 worldUp) { }

	// RVA: 0x2AFB508 Offset: 0x2AFB508 VA: 0x2AFB508
	public void LookAt(Vector3 worldPosition) { }

	[FreeFunctionAttribute] // RVA: 0xDBA1F8 Offset: 0xDBA1F8 VA: 0xDBA1F8
	// RVA: 0x2AFB4A4 Offset: 0x2AFB4A4 VA: 0x2AFB4A4
	private void Internal_LookAt(Vector3 worldPosition, Vector3 worldUp) { }

	// RVA: 0x2AFAEBC Offset: 0x2AFAEBC VA: 0x2AFAEBC
	public Vector3 TransformDirection(Vector3 direction) { }

	// RVA: 0x2AFB654 Offset: 0x2AFB654 VA: 0x2AFB654
	public Vector3 InverseTransformDirection(Vector3 direction) { }

	// RVA: 0x2AFB718 Offset: 0x2AFB718 VA: 0x2AFB718
	public Vector3 TransformVector(Vector3 vector) { }

	// RVA: 0x2AFB7DC Offset: 0x2AFB7DC VA: 0x2AFB7DC
	public Vector3 InverseTransformVector(Vector3 vector) { }

	// RVA: 0x2AFB8A0 Offset: 0x2AFB8A0 VA: 0x2AFB8A0
	public Vector3 TransformPoint(Vector3 position) { }

	// RVA: 0x2AFB964 Offset: 0x2AFB964 VA: 0x2AFB964
	public Vector3 InverseTransformPoint(Vector3 position) { }

	// RVA: 0x2AFBA28 Offset: 0x2AFBA28 VA: 0x2AFBA28
	public Transform get_root() { }

	// RVA: 0x2AFBA68 Offset: 0x2AFBA68 VA: 0x2AFBA68
	private Transform GetRoot() { }

	[NativeMethodAttribute] // RVA: 0xDBA23C Offset: 0xDBA23C VA: 0xDBA23C
	// RVA: 0x2AFBAA8 Offset: 0x2AFBAA8 VA: 0x2AFBAA8
	public int get_childCount() { }

	// RVA: 0x2AFBAE8 Offset: 0x2AFBAE8 VA: 0x2AFBAE8
	public void SetAsFirstSibling() { }

	// RVA: 0x2AFBB28 Offset: 0x2AFBB28 VA: 0x2AFBB28
	public void SetAsLastSibling() { }

	// RVA: 0x2AFBB68 Offset: 0x2AFBB68 VA: 0x2AFBB68
	public void SetSiblingIndex(int index) { }

	// RVA: 0x2AFBBB8 Offset: 0x2AFBBB8 VA: 0x2AFBBB8
	public int GetSiblingIndex() { }

	[FreeFunctionAttribute] // RVA: 0xDBA274 Offset: 0xDBA274 VA: 0xDBA274
	// RVA: 0x2AFBBF8 Offset: 0x2AFBBF8 VA: 0x2AFBBF8
	private static Transform FindRelativeTransformWithPath(Transform transform, string path, bool isActiveOnly) { }

	// RVA: 0x2AFBC50 Offset: 0x2AFBC50 VA: 0x2AFBC50
	public Transform Find(string n) { }

	[NativeMethodAttribute] // RVA: 0xDBA284 Offset: 0xDBA284 VA: 0xDBA284
	// RVA: 0x2AFBD08 Offset: 0x2AFBD08 VA: 0x2AFBD08
	public Vector3 get_lossyScale() { }

	[FreeFunctionAttribute] // RVA: 0xDBA2BC Offset: 0xDBA2BC VA: 0xDBA2BC
	// RVA: 0x2AFBDB8 Offset: 0x2AFBDB8 VA: 0x2AFBDB8
	public bool IsChildOf(Transform parent) { }

	// RVA: 0x2AFBE08 Offset: 0x2AFBE08 VA: 0x2AFBE08
	public bool get_hasChanged() { }

	// RVA: 0x2AFBE48 Offset: 0x2AFBE48 VA: 0x2AFBE48
	public void set_hasChanged(bool value) { }

	// RVA: 0x2AFBE98 Offset: 0x2AFBE98 VA: 0x2AFBE98 Slot: 4
	public IEnumerator GetEnumerator() { }

	[NativeThrowsAttribute] // RVA: 0xDBA300 Offset: 0xDBA300 VA: 0xDBA300
	[FreeFunctionAttribute] // RVA: 0xDBA300 Offset: 0xDBA300 VA: 0xDBA300
	// RVA: 0x2AFBF38 Offset: 0x2AFBF38 VA: 0x2AFBF38
	public Transform GetChild(int index) { }

	// RVA: 0x2AF9DB4 Offset: 0x2AF9DB4 VA: 0x2AF9DB4
	private void get_position_Injected(out Vector3 ret) { }

	// RVA: 0x2AF9E5C Offset: 0x2AF9E5C VA: 0x2AF9E5C
	private void set_position_Injected(ref Vector3 value) { }

	// RVA: 0x2AF9F0C Offset: 0x2AF9F0C VA: 0x2AF9F0C
	private void get_localPosition_Injected(out Vector3 ret) { }

	// RVA: 0x2AF9FB4 Offset: 0x2AF9FB4 VA: 0x2AF9FB4
	private void set_localPosition_Injected(ref Vector3 value) { }

	// RVA: 0x2AFA6F0 Offset: 0x2AFA6F0 VA: 0x2AFA6F0
	private void get_rotation_Injected(out Quaternion ret) { }

	// RVA: 0x2AFA740 Offset: 0x2AFA740 VA: 0x2AFA740
	private void set_rotation_Injected(ref Quaternion value) { }

	// RVA: 0x2AFA790 Offset: 0x2AFA790 VA: 0x2AFA790
	private void get_localRotation_Injected(out Quaternion ret) { }

	// RVA: 0x2AFA7E0 Offset: 0x2AFA7E0 VA: 0x2AFA7E0
	private void set_localRotation_Injected(ref Quaternion value) { }

	// RVA: 0x2AFA890 Offset: 0x2AFA890 VA: 0x2AFA890
	private void get_localScale_Injected(out Vector3 ret) { }

	// RVA: 0x2AFA938 Offset: 0x2AFA938 VA: 0x2AFA938
	private void set_localScale_Injected(ref Vector3 value) { }

	// RVA: 0x2AFAC8C Offset: 0x2AFAC8C VA: 0x2AFAC8C
	private void get_worldToLocalMatrix_Injected(out Matrix4x4 ret) { }

	// RVA: 0x2AFAD54 Offset: 0x2AFAD54 VA: 0x2AFAD54
	private void get_localToWorldMatrix_Injected(out Matrix4x4 ret) { }

	// RVA: 0x2AFB1D0 Offset: 0x2AFB1D0 VA: 0x2AFB1D0
	private void RotateAroundInternal_Injected(ref Vector3 axis, float angle) { }

	// RVA: 0x2AFB5A4 Offset: 0x2AFB5A4 VA: 0x2AFB5A4
	private void Internal_LookAt_Injected(ref Vector3 worldPosition, ref Vector3 worldUp) { }

	// RVA: 0x2AFB5FC Offset: 0x2AFB5FC VA: 0x2AFB5FC
	private void TransformDirection_Injected(ref Vector3 direction, out Vector3 ret) { }

	// RVA: 0x2AFB6C0 Offset: 0x2AFB6C0 VA: 0x2AFB6C0
	private void InverseTransformDirection_Injected(ref Vector3 direction, out Vector3 ret) { }

	// RVA: 0x2AFB784 Offset: 0x2AFB784 VA: 0x2AFB784
	private void TransformVector_Injected(ref Vector3 vector, out Vector3 ret) { }

	// RVA: 0x2AFB848 Offset: 0x2AFB848 VA: 0x2AFB848
	private void InverseTransformVector_Injected(ref Vector3 vector, out Vector3 ret) { }

	// RVA: 0x2AFB90C Offset: 0x2AFB90C VA: 0x2AFB90C
	private void TransformPoint_Injected(ref Vector3 position, out Vector3 ret) { }

	// RVA: 0x2AFB9D0 Offset: 0x2AFB9D0 VA: 0x2AFB9D0
	private void InverseTransformPoint_Injected(ref Vector3 position, out Vector3 ret) { }

	// RVA: 0x2AFBD68 Offset: 0x2AFBD68 VA: 0x2AFBD68
	private void get_lossyScale_Injected(out Vector3 ret) { }
}

// Namespace: 
