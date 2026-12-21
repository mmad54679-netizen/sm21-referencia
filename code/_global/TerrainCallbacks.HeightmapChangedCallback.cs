// namespace: (global)
// kind: class
// source: dump.cs lines 290919-290936

public sealed class TerrainCallbacks.HeightmapChangedCallback : MulticastDelegate // TypeDefIndex: 4554
{
	// Methods

	// RVA: 0x2BA85D4 Offset: 0x2BA85D4 VA: 0x2BA85D4
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x2BA7BF4 Offset: 0x2BA7BF4 VA: 0x2BA7BF4 Slot: 12
	public virtual void Invoke(Terrain terrain, RectInt heightRegion, bool synched) { }

	// RVA: 0x2BA85E4 Offset: 0x2BA85E4 VA: 0x2BA85E4 Slot: 13
	public virtual IAsyncResult BeginInvoke(Terrain terrain, RectInt heightRegion, bool synched, AsyncCallback callback, object object) { }

	// RVA: 0x2BA86A4 Offset: 0x2BA86A4 VA: 0x2BA86A4 Slot: 14
	public virtual void EndInvoke(IAsyncResult result) { }
}

// Namespace: 
