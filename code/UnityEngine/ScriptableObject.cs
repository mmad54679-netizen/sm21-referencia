// namespace: UnityEngine
// kind: class
// source: dump.cs lines 273620-273653

public class ScriptableObject : Object // TypeDefIndex: 3994
{
	// Methods

	// RVA: 0x22FBB3C Offset: 0x22FBB3C VA: 0x22FBB3C
	public void .ctor() { }

	// RVA: 0x2302A94 Offset: 0x2302A94 VA: 0x2302A94
	public static ScriptableObject CreateInstance(Type type) { }

	// RVA: -1 Offset: -1
	public static T CreateInstance<T>() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x1725A0C Offset: 0x1725A0C VA: 0x1725A0C
	|-ScriptableObject.CreateInstance<ObiParticleGroup>
	|-ScriptableObject.CreateInstance<TMP_FontAsset>
	|-ScriptableObject.CreateInstance<Settings>
	|-ScriptableObject.CreateInstance<VolumeProfile>
	|-ScriptableObject.CreateInstance<MarkerTrack>
	|-ScriptableObject.CreateInstance<object>
	|-ScriptableObject.CreateInstance<PlayerConnection>
	*/

	[NativeMethodAttribute] // RVA: 0xDB926C Offset: 0xDB926C VA: 0xDB926C
	// RVA: 0x2302A54 Offset: 0x2302A54 VA: 0x2302A54
	private static void CreateScriptableObject(ScriptableObject self) { }

	[FreeFunctionAttribute] // RVA: 0xDB92A0 Offset: 0xDB92A0 VA: 0xDB92A0
	// RVA: 0x2302AD8 Offset: 0x2302AD8 VA: 0x2302AD8
	internal static ScriptableObject CreateScriptableObjectInstanceFromType(Type type, bool applyDefaultsAndReset) { }
}

// Namespace: UnityEngine
