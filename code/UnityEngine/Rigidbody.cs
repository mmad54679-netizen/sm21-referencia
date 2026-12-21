// namespace: UnityEngine
// kind: class
// source: dump.cs lines 283865-284014

public class Rigidbody : Component // TypeDefIndex: 4381
{
	// Properties
	public Vector3 velocity { get; set; }
	public Vector3 angularVelocity { get; set; }
	public float mass { get; }
	public bool useGravity { set; }
	public bool isKinematic { get; set; }
	public RigidbodyConstraints constraints { get; set; }
	public Vector3 centerOfMass { get; }
	public Vector3 worldCenterOfMass { get; }
	public Quaternion inertiaTensorRotation { get; }
	public Vector3 inertiaTensor { get; }
	public bool detectCollisions { set; }
	public Vector3 position { get; }
	public Quaternion rotation { get; }
	public RigidbodyInterpolation interpolation { get; set; }
	public float maxAngularVelocity { get; }

	// Methods

	// RVA: 0x2B9C470 Offset: 0x2B9C470 VA: 0x2B9C470
	public Vector3 get_velocity() { }

	// RVA: 0x2B9C520 Offset: 0x2B9C520 VA: 0x2B9C520
	public void set_velocity(Vector3 value) { }

	// RVA: 0x2B9C5C8 Offset: 0x2B9C5C8 VA: 0x2B9C5C8
	public Vector3 get_angularVelocity() { }

	// RVA: 0x2B9C678 Offset: 0x2B9C678 VA: 0x2B9C678
	public void set_angularVelocity(Vector3 value) { }

	// RVA: 0x2B9C720 Offset: 0x2B9C720 VA: 0x2B9C720
	public float get_mass() { }

	// RVA: 0x2B9C760 Offset: 0x2B9C760 VA: 0x2B9C760
	public void set_useGravity(bool value) { }

	// RVA: 0x2B9C7B0 Offset: 0x2B9C7B0 VA: 0x2B9C7B0
	public bool get_isKinematic() { }

	// RVA: 0x2B9C7F0 Offset: 0x2B9C7F0 VA: 0x2B9C7F0
	public void set_isKinematic(bool value) { }

	// RVA: 0x2B9C840 Offset: 0x2B9C840 VA: 0x2B9C840
	public RigidbodyConstraints get_constraints() { }

	// RVA: 0x2B9C880 Offset: 0x2B9C880 VA: 0x2B9C880
	public void set_constraints(RigidbodyConstraints value) { }

	// RVA: 0x2B9C8D0 Offset: 0x2B9C8D0 VA: 0x2B9C8D0
	public Vector3 get_centerOfMass() { }

	// RVA: 0x2B9C980 Offset: 0x2B9C980 VA: 0x2B9C980
	public Vector3 get_worldCenterOfMass() { }

	// RVA: 0x2B9CA30 Offset: 0x2B9CA30 VA: 0x2B9CA30
	public Quaternion get_inertiaTensorRotation() { }

	// RVA: 0x2B9CADC Offset: 0x2B9CADC VA: 0x2B9CADC
	public Vector3 get_inertiaTensor() { }

	// RVA: 0x2B9CB8C Offset: 0x2B9CB8C VA: 0x2B9CB8C
	public void set_detectCollisions(bool value) { }

	// RVA: 0x2B9CBDC Offset: 0x2B9CBDC VA: 0x2B9CBDC
	public Vector3 get_position() { }

	// RVA: 0x2B9CC8C Offset: 0x2B9CC8C VA: 0x2B9CC8C
	public Quaternion get_rotation() { }

	// RVA: 0x2B9CD38 Offset: 0x2B9CD38 VA: 0x2B9CD38
	public RigidbodyInterpolation get_interpolation() { }

	// RVA: 0x2B9CD78 Offset: 0x2B9CD78 VA: 0x2B9CD78
	public void set_interpolation(RigidbodyInterpolation value) { }

	// RVA: 0x2B9CDC8 Offset: 0x2B9CDC8 VA: 0x2B9CDC8
	public float get_maxAngularVelocity() { }

	// RVA: 0x2B9CE08 Offset: 0x2B9CE08 VA: 0x2B9CE08
	public void MovePosition(Vector3 position) { }

	// RVA: 0x2B9CEB0 Offset: 0x2B9CEB0 VA: 0x2B9CEB0
	public void MoveRotation(Quaternion rot) { }

	// RVA: 0x2B9CF58 Offset: 0x2B9CF58 VA: 0x2B9CF58
	public void WakeUp() { }

	// RVA: 0x2B9CF98 Offset: 0x2B9CF98 VA: 0x2B9CF98
	public Vector3 GetPointVelocity(Vector3 worldPoint) { }

	// RVA: 0x2B9D05C Offset: 0x2B9D05C VA: 0x2B9D05C
	public void AddForce(Vector3 force, ForceMode mode) { }

	[ExcludeFromDocsAttribute] // RVA: 0xDC00EC Offset: 0xDC00EC VA: 0xDC00EC
	// RVA: 0x2B9D11C Offset: 0x2B9D11C VA: 0x2B9D11C
	public void AddForce(Vector3 force) { }

	// RVA: 0x2B9D124 Offset: 0x2B9D124 VA: 0x2B9D124
	public void .ctor() { }

	// RVA: 0x2B9C4D0 Offset: 0x2B9C4D0 VA: 0x2B9C4D0
	private void get_velocity_Injected(out Vector3 ret) { }

	// RVA: 0x2B9C578 Offset: 0x2B9C578 VA: 0x2B9C578
	private void set_velocity_Injected(ref Vector3 value) { }

	// RVA: 0x2B9C628 Offset: 0x2B9C628 VA: 0x2B9C628
	private void get_angularVelocity_Injected(out Vector3 ret) { }

	// RVA: 0x2B9C6D0 Offset: 0x2B9C6D0 VA: 0x2B9C6D0
	private void set_angularVelocity_Injected(ref Vector3 value) { }

	// RVA: 0x2B9C930 Offset: 0x2B9C930 VA: 0x2B9C930
	private void get_centerOfMass_Injected(out Vector3 ret) { }

	// RVA: 0x2B9C9E0 Offset: 0x2B9C9E0 VA: 0x2B9C9E0
	private void get_worldCenterOfMass_Injected(out Vector3 ret) { }

	// RVA: 0x2B9CA8C Offset: 0x2B9CA8C VA: 0x2B9CA8C
	private void get_inertiaTensorRotation_Injected(out Quaternion ret) { }

	// RVA: 0x2B9CB3C Offset: 0x2B9CB3C VA: 0x2B9CB3C
	private void get_inertiaTensor_Injected(out Vector3 ret) { }

	// RVA: 0x2B9CC3C Offset: 0x2B9CC3C VA: 0x2B9CC3C
	private void get_position_Injected(out Vector3 ret) { }

	// RVA: 0x2B9CCE8 Offset: 0x2B9CCE8 VA: 0x2B9CCE8
	private void get_rotation_Injected(out Quaternion ret) { }

	// RVA: 0x2B9CE60 Offset: 0x2B9CE60 VA: 0x2B9CE60
	private void MovePosition_Injected(ref Vector3 position) { }

	// RVA: 0x2B9CF08 Offset: 0x2B9CF08 VA: 0x2B9CF08
	private void MoveRotation_Injected(ref Quaternion rot) { }

	// RVA: 0x2B9D004 Offset: 0x2B9D004 VA: 0x2B9D004
	private void GetPointVelocity_Injected(ref Vector3 worldPoint, out Vector3 ret) { }

	// RVA: 0x2B9D0C4 Offset: 0x2B9D0C4 VA: 0x2B9D0C4
	private void AddForce_Injected(ref Vector3 force, ForceMode mode) { }
}

// Namespace: UnityEngine
[RequireComponent] // RVA: 0xDBFB84 Offset: 0xDBFB84 VA: 0xDBFB84
[NativeHeaderAttribute] // RVA: 0xDBFB84 Offset: 0xDBFB84 VA: 0xDBFB84
[RequiredByNativeCodeAttribute] // RVA: 0xDBFB84 Offset: 0xDBFB84 VA: 0xDBFB84
