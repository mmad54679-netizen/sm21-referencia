// namespace: UnityEngine.Rendering.LookDev
// kind: class
// source: dump.cs lines 316915-316942

public class StageRuntimeInterface // TypeDefIndex: 5213
{
	// Fields
	private Func<bool, GameObject> m_AddGameObject; // 0x10
	private Func<Camera> m_GetCamera; // 0x18
	private Func<Light> m_GetSunLight; // 0x20
	public object SRPData; // 0x28

	// Properties
	public Camera camera { get; }
	public Light sunLight { get; }

	// Methods

	// RVA: 0x1DB8C84 Offset: 0x1DB8C84 VA: 0x1DB8C84
	public void .ctor(Func<bool, GameObject> AddGameObject, Func<Camera> GetCamera, Func<Light> GetSunLight) { }

	// RVA: 0x1DB8CC4 Offset: 0x1DB8CC4 VA: 0x1DB8CC4
	public GameObject AddGameObject(bool persistent = False) { }

	// RVA: 0x1DB8D2C Offset: 0x1DB8D2C VA: 0x1DB8D2C
	public Camera get_camera() { }

	// RVA: 0x1DB8D84 Offset: 0x1DB8D84 VA: 0x1DB8D84
	public Light get_sunLight() { }
}

// Namespace: UnityEngine.Rendering.UI
