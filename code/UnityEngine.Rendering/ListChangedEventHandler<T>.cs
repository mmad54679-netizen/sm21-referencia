// namespace: UnityEngine.Rendering
// kind: class
// source: dump.cs lines 311080-311119

public sealed class ListChangedEventHandler<T> : MulticastDelegate // TypeDefIndex: 5068
{
	// Methods

	// RVA: -1 Offset: -1
	public void .ctor(object object, IntPtr method) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x252E3D0 Offset: 0x252E3D0 VA: 0x252E3D0
	|-ListChangedEventHandler<object>..ctor
	|-ListChangedEventHandler<DebugUI.Widget>..ctor
	*/

	// RVA: -1 Offset: -1 Slot: 12
	public virtual void Invoke(ObservableList<T> sender, ListChangedEventArgs<T> e) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x252E3E0 Offset: 0x252E3E0 VA: 0x252E3E0
	|-ListChangedEventHandler<object>.Invoke
	*/

	// RVA: -1 Offset: -1 Slot: 13
	public virtual IAsyncResult BeginInvoke(ObservableList<T> sender, ListChangedEventArgs<T> e, AsyncCallback callback, object object) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x252E7C8 Offset: 0x252E7C8 VA: 0x252E7C8
	|-ListChangedEventHandler<object>.BeginInvoke
	*/

	// RVA: -1 Offset: -1 Slot: 14
	public virtual void EndInvoke(IAsyncResult result) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x252E7F8 Offset: 0x252E7F8 VA: 0x252E7F8
	|-ListChangedEventHandler<object>.EndInvoke
	*/
}

// Namespace: UnityEngine.Rendering
[DefaultMemberAttribute] // RVA: 0xDF43A0 Offset: 0xDF43A0 VA: 0xDF43A0
