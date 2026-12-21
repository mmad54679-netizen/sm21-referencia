// namespace: UnityEngine.Experimental.Rendering.RenderGraphModule
// kind: class
// source: dump.cs lines 309264-309301

public sealed class RenderFunc<PassData> : MulticastDelegate // TypeDefIndex: 5021
{
	// Methods

	// RVA: -1 Offset: -1
	public void .ctor(object object, IntPtr method) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x2525A48 Offset: 0x2525A48 VA: 0x2525A48
	|-RenderFunc<object>..ctor
	*/

	// RVA: -1 Offset: -1 Slot: 12
	public virtual void Invoke(PassData data, RenderGraphContext renderGraphContext) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x2525A58 Offset: 0x2525A58 VA: 0x2525A58
	|-RenderFunc<object>.Invoke
	*/

	// RVA: -1 Offset: -1 Slot: 13
	public virtual IAsyncResult BeginInvoke(PassData data, RenderGraphContext renderGraphContext, AsyncCallback callback, object object) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x2525F1C Offset: 0x2525F1C VA: 0x2525F1C
	|-RenderFunc<object>.BeginInvoke
	*/

	// RVA: -1 Offset: -1 Slot: 14
	public virtual void EndInvoke(IAsyncResult result) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x2525FB8 Offset: 0x2525FB8 VA: 0x2525FB8
	|-RenderFunc<object>.EndInvoke
	*/
}

// Namespace: UnityEngine.Experimental.Rendering.RenderGraphModule
