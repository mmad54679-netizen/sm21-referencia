// namespace: (global)
// kind: class
// source: dump.cs lines 418895-418947

public abstract class ES2Type // TypeDefIndex: 7752
{
	// Fields
	public byte key; // 0x10
	public int hash; // 0x14
	public Type type; // 0x18

	// Methods

	// RVA: 0x22305BC Offset: 0x22305BC VA: 0x22305BC
	public void .ctor(Type type) { }

	// RVA: -1 Offset: -1 Slot: 4
	public abstract void WriteNonAlloc(ES2Writer writer);

	// RVA: -1 Offset: -1 Slot: 5
	public abstract void Write(object data, ES2Writer writer);

	// RVA: 0x2230620 Offset: 0x2230620 VA: 0x2230620 Slot: 6
	public virtual object Read(ES2Reader reader) { }

	// RVA: 0x22306D8 Offset: 0x22306D8 VA: 0x22306D8 Slot: 7
	public virtual void Read(ES2Reader reader, object c) { }

	// RVA: 0x2230788 Offset: 0x2230788 VA: 0x2230788 Slot: 8
	public virtual void Read(ES2Reader reader, Component c) { }

	// RVA: -1 Offset: -1
	public static T GetOrCreate<T>() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x1944C9C Offset: 0x1944C9C VA: 0x1944C9C
	|-ES2Type.GetOrCreate<Game>
	|-ES2Type.GetOrCreate<TasklistManager>
	|-ES2Type.GetOrCreate<object>
	|-ES2Type.GetOrCreate<BoxCollider>
	|-ES2Type.GetOrCreate<CapsuleCollider>
	|-ES2Type.GetOrCreate<MeshCollider>
	|-ES2Type.GetOrCreate<PolygonCollider2D>
	|-ES2Type.GetOrCreate<SkinnedMeshRenderer>
	|-ES2Type.GetOrCreate<SphereCollider>
	|-ES2Type.GetOrCreate<Transform>
	*/

	// RVA: 0x22305FC Offset: 0x22305FC VA: 0x22305FC
	public static int GetHash(Type type) { }

	// RVA: 0x2230794 Offset: 0x2230794 VA: 0x2230794
	public static int GetHash(string value) { }
}

// Namespace: 
[EditorBrowsableAttribute] // RVA: 0xE29964 Offset: 0xE29964 VA: 0xE29964
