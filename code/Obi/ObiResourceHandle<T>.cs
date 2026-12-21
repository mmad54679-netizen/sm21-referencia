// namespace: Obi
// kind: class
// source: dump.cs lines 407683-407765

public class ObiResourceHandle<T> // TypeDefIndex: 7534
{
	// Fields
	public T owner; // 0x0
	public int index; // 0x0
	private int referenceCount; // 0x0

	// Properties
	public bool isValid { get; }

	// Methods

	// RVA: -1 Offset: -1
	public bool get_isValid() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x25CEF48 Offset: 0x25CEF48 VA: 0x25CEF48
	|-ObiResourceHandle<ObiColliderBase>.get_isValid
	|-ObiResourceHandle<ObiCollisionMaterial>.get_isValid
	|-ObiResourceHandle<ObiDistanceField>.get_isValid
	|-ObiResourceHandle<ObiRigidbodyBase>.get_isValid
	|-ObiResourceHandle<object>.get_isValid
	|-ObiResourceHandle<EdgeCollider2D>.get_isValid
	|-ObiResourceHandle<Mesh>.get_isValid
	|-ObiResourceHandle<TerrainData>.get_isValid
	*/

	// RVA: -1 Offset: -1
	public void Invalidate() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x25CEF58 Offset: 0x25CEF58 VA: 0x25CEF58
	|-ObiResourceHandle<ObiColliderBase>.Invalidate
	|-ObiResourceHandle<ObiCollisionMaterial>.Invalidate
	|-ObiResourceHandle<ObiDistanceField>.Invalidate
	|-ObiResourceHandle<ObiRigidbodyBase>.Invalidate
	|-ObiResourceHandle<object>.Invalidate
	|-ObiResourceHandle<EdgeCollider2D>.Invalidate
	|-ObiResourceHandle<Mesh>.Invalidate
	|-ObiResourceHandle<TerrainData>.Invalidate
	*/

	// RVA: -1 Offset: -1
	public void Reference() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x25CEF64 Offset: 0x25CEF64 VA: 0x25CEF64
	|-ObiResourceHandle<ObiDistanceField>.Reference
	|-ObiResourceHandle<object>.Reference
	|-ObiResourceHandle<EdgeCollider2D>.Reference
	|-ObiResourceHandle<Mesh>.Reference
	|-ObiResourceHandle<TerrainData>.Reference
	*/

	// RVA: -1 Offset: -1
	public bool Dereference() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x25CEF74 Offset: 0x25CEF74 VA: 0x25CEF74
	|-ObiResourceHandle<ObiDistanceField>.Dereference
	|-ObiResourceHandle<object>.Dereference
	|-ObiResourceHandle<EdgeCollider2D>.Dereference
	|-ObiResourceHandle<Mesh>.Dereference
	|-ObiResourceHandle<TerrainData>.Dereference
	*/

	// RVA: -1 Offset: -1
	public void .ctor(int index = -1) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x25CEF8C Offset: 0x25CEF8C VA: 0x25CEF8C
	|-ObiResourceHandle<ObiColliderBase>..ctor
	|-ObiResourceHandle<ObiCollisionMaterial>..ctor
	|-ObiResourceHandle<ObiDistanceField>..ctor
	|-ObiResourceHandle<ObiRigidbodyBase>..ctor
	|-ObiResourceHandle<object>..ctor
	|-ObiResourceHandle<EdgeCollider2D>..ctor
	|-ObiResourceHandle<Mesh>..ctor
	|-ObiResourceHandle<TerrainData>..ctor
	*/
}

// Namespace: Obi
