// namespace: (global)
// kind: class
// source: dump.cs lines 290937-290954

public sealed class TerrainCallbacks.TextureChangedCallback : MulticastDelegate // TypeDefIndex: 4555
{
	// Methods

	// RVA: 0x2BA86B0 Offset: 0x2BA86B0 VA: 0x2BA86B0
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x2BA8168 Offset: 0x2BA8168 VA: 0x2BA8168 Slot: 12
	public virtual void Invoke(Terrain terrain, string textureName, RectInt texelRegion, bool synched) { }

	// RVA: 0x2BA86C0 Offset: 0x2BA86C0 VA: 0x2BA86C0 Slot: 13
	public virtual IAsyncResult BeginInvoke(Terrain terrain, string textureName, RectInt texelRegion, bool synched, AsyncCallback callback, object object) { }

	// RVA: 0x2BA8784 Offset: 0x2BA8784 VA: 0x2BA8784 Slot: 14
	public virtual void EndInvoke(IAsyncResult result) { }
}

// Namespace: UnityEngine.Experimental.TerrainAPI
