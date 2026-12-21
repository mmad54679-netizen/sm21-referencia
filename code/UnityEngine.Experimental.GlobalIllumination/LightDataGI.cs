// namespace: UnityEngine.Experimental.GlobalIllumination
// kind: struct
// source: dump.cs lines 283042-283081

public struct LightDataGI // TypeDefIndex: 4350
{
	// Fields
	public int instanceID; // 0x0
	public LinearColor color; // 0x4
	public LinearColor indirectColor; // 0x14
	public Quaternion orientation; // 0x24
	public Vector3 position; // 0x34
	public float range; // 0x40
	public float coneAngle; // 0x44
	public float innerConeAngle; // 0x48
	public float shape0; // 0x4C
	public float shape1; // 0x50
	public LightType type; // 0x54
	public LightMode mode; // 0x55
	public byte shadow; // 0x56
	public FalloffType falloff; // 0x57

	// Methods

	// RVA: 0xF561AC Offset: 0xF561AC VA: 0xF561AC
	public void Init(ref DirectionalLight light) { }

	// RVA: 0xF561B4 Offset: 0xF561B4 VA: 0xF561B4
	public void Init(ref PointLight light) { }

	// RVA: 0xF561BC Offset: 0xF561BC VA: 0xF561BC
	public void Init(ref SpotLight light) { }

	// RVA: 0xF561C4 Offset: 0xF561C4 VA: 0xF561C4
	public void Init(ref RectangleLight light) { }

	// RVA: 0xF561CC Offset: 0xF561CC VA: 0xF561CC
	public void Init(ref DiscLight light) { }

	// RVA: 0xF561D4 Offset: 0xF561D4 VA: 0xF561D4
	public void InitNoBake(int lightInstanceID) { }
}

// Namespace: UnityEngine.Experimental.GlobalIllumination
