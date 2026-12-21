// namespace: UnityEngine.Rendering
// kind: struct
// source: dump.cs lines 280875-280918

public struct SortingSettings : IEquatable<SortingSettings> // TypeDefIndex: 4297
{
	// Fields
	private Matrix4x4 m_WorldToCameraMatrix; // 0x0
	private Vector3 m_CameraPosition; // 0x40
	private Vector3 m_CustomAxis; // 0x4C
	private SortingCriteria m_Criteria; // 0x58
	private DistanceMetric m_DistanceMetric; // 0x5C
	private Matrix4x4 m_PreviousVPMatrix; // 0x60
	private Matrix4x4 m_NonJitteredVPMatrix; // 0xA0

	// Properties
	public Vector3 customAxis { set; }
	public SortingCriteria criteria { get; set; }
	public DistanceMetric distanceMetric { set; }

	// Methods

	// RVA: 0xF5536C Offset: 0xF5536C VA: 0xF5536C
	public void .ctor(Camera camera) { }

	// RVA: 0xF553BC Offset: 0xF553BC VA: 0xF553BC
	public void set_customAxis(Vector3 value) { }

	// RVA: 0xF553C8 Offset: 0xF553C8 VA: 0xF553C8
	public SortingCriteria get_criteria() { }

	// RVA: 0xF553D0 Offset: 0xF553D0 VA: 0xF553D0
	public void set_criteria(SortingCriteria value) { }

	// RVA: 0xF553D8 Offset: 0xF553D8 VA: 0xF553D8
	public void set_distanceMetric(DistanceMetric value) { }

	// RVA: 0xF553E0 Offset: 0xF553E0 VA: 0xF553E0 Slot: 4
	public bool Equals(SortingSettings other) { }

	// RVA: 0xF55420 Offset: 0xF55420 VA: 0xF55420 Slot: 0
	public override bool Equals(object obj) { }

	// RVA: 0xF55428 Offset: 0xF55428 VA: 0xF55428 Slot: 2
	public override int GetHashCode() { }
}

// Namespace: UnityEngine.Rendering
