// namespace: (global)
// kind: class
// source: dump.cs lines 283140-283159

public sealed class Lightmapping.RequestLightsDelegate : MulticastDelegate // TypeDefIndex: 4353
{
	// Methods

	// RVA: 0x2315820 Offset: 0x2315820 VA: 0x2315820
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x231534C Offset: 0x231534C VA: 0x231534C Slot: 12
	public virtual void Invoke(Light[] requests, NativeArray<LightDataGI> lightsOutput) { }

	// RVA: 0x2315BD0 Offset: 0x2315BD0 VA: 0x2315BD0 Slot: 13
	public virtual IAsyncResult BeginInvoke(Light[] requests, NativeArray<LightDataGI> lightsOutput, AsyncCallback callback, object object) { }

	// RVA: 0x2315C6C Offset: 0x2315C6C VA: 0x2315C6C Slot: 14
	public virtual void EndInvoke(IAsyncResult result) { }
}

// Namespace: 
[CompilerGeneratedAttribute] // RVA: 0xDB1B9C Offset: 0xDB1B9C VA: 0xDB1B9C
[Serializable]
