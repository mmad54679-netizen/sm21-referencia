// namespace: Cinemachine.Utility
// kind: class
// source: dump.cs lines 361242-361286

public class PositionPredictor // TypeDefIndex: 6291
{
	// Fields
	private Vector3 m_Position; // 0x10
	private GaussianWindow1D_Vector3 m_Velocity; // 0x20
	private GaussianWindow1D_Vector3 m_Accel; // 0x28
	private float mLastVelAddedTime; // 0x30
	private const float kSmoothingDefault = 10;
	private float mSmoothing; // 0x34

	// Properties
	public float Smoothing { get; set; }
	public bool IsEmpty { get; }

	// Methods

	// RVA: 0x27F5628 Offset: 0x27F5628 VA: 0x27F5628
	public float get_Smoothing() { }

	// RVA: 0x27F5630 Offset: 0x27F5630 VA: 0x27F5630
	public void set_Smoothing(float value) { }

	// RVA: 0x27F5724 Offset: 0x27F5724 VA: 0x27F5724
	public bool get_IsEmpty() { }

	// RVA: 0x27F577C Offset: 0x27F577C VA: 0x27F577C
	public void ApplyTransformDelta(Vector3 positionDelta) { }

	// RVA: 0x27F5830 Offset: 0x27F5830 VA: 0x27F5830
	public void Reset() { }

	// RVA: 0x27F5898 Offset: 0x27F5898 VA: 0x27F5898
	public void AddPosition(Vector3 pos, float deltaTime, float lookaheadTime) { }

	// RVA: 0x27F5B5C Offset: 0x27F5B5C VA: 0x27F5B5C
	public Vector3 PredictPositionDelta(float lookaheadTime) { }

	// RVA: 0x27F5D24 Offset: 0x27F5D24 VA: 0x27F5D24
	public Vector3 PredictPosition(float lookaheadTime) { }

	// RVA: 0x27F5DDC Offset: 0x27F5DDC VA: 0x27F5DDC
	public void .ctor() { }
}

// Namespace: Cinemachine.Utility
