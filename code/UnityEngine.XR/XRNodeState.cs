// namespace: UnityEngine.XR
// kind: struct
// source: dump.cs lines 292255-292286

public struct XRNodeState // TypeDefIndex: 4594
{
	// Fields
	private XRNode m_Type; // 0x0
	private AvailableTrackingData m_AvailableFields; // 0x4
	private Vector3 m_Position; // 0x8
	private Quaternion m_Rotation; // 0x14
	private Vector3 m_Velocity; // 0x24
	private Vector3 m_AngularVelocity; // 0x30
	private Vector3 m_Acceleration; // 0x3C
	private Vector3 m_AngularAcceleration; // 0x48
	private int m_Tracked; // 0x54
	private ulong m_UniqueID; // 0x58

	// Properties
	public ulong uniqueID { set; }
	public XRNode nodeType { set; }
	public bool tracked { set; }

	// Methods

	// RVA: 0xF6B018 Offset: 0xF6B018 VA: 0xF6B018
	public void set_uniqueID(ulong value) { }

	// RVA: 0xF6B020 Offset: 0xF6B020 VA: 0xF6B020
	public void set_nodeType(XRNode value) { }

	// RVA: 0xF6B028 Offset: 0xF6B028 VA: 0xF6B028
	public void set_tracked(bool value) { }
}

// Namespace: UnityEngine.XR
