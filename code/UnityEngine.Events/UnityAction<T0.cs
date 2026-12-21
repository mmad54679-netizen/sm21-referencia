// namespace: UnityEngine.Events
// kind: class
// source: dump.cs lines 277053-277130

public sealed class UnityAction<T0, T1> : MulticastDelegate // TypeDefIndex: 4072
{
	// Methods

	// RVA: -1 Offset: -1
	public void .ctor(object object, IntPtr method) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x25206E4 Offset: 0x25206E4 VA: 0x25206E4
	|-UnityAction<object, int>..ctor
	|
	|-RVA: 0x2520BA8 Offset: 0x2520BA8 VA: 0x2520BA8
	|-UnityAction<object, object>..ctor
	|-UnityAction<string, string>..ctor
	|
	|-RVA: 0x2520FDC Offset: 0x2520FDC VA: 0x2520FDC
	|-UnityAction<Scene, Int32Enum>..ctor
	|
	|-RVA: 0x2521324 Offset: 0x2521324 VA: 0x2521324
	|-UnityAction<Scene, Scene>..ctor
	*/

	// RVA: -1 Offset: -1 Slot: 12
	public virtual void Invoke(T0 arg0, T1 arg1) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x25206F4 Offset: 0x25206F4 VA: 0x25206F4
	|-UnityAction<object, int>.Invoke
	|
	|-RVA: 0x2520BB8 Offset: 0x2520BB8 VA: 0x2520BB8
	|-UnityAction<object, object>.Invoke
	|-UnityAction<string, string>.Invoke
	|
	|-RVA: 0x2520FEC Offset: 0x2520FEC VA: 0x2520FEC
	|-UnityAction<Scene, Int32Enum>.Invoke
	|-UnityAction<Scene, LoadSceneMode>.Invoke
	|
	|-RVA: 0x2521334 Offset: 0x2521334 VA: 0x2521334
	|-UnityAction<Scene, Scene>.Invoke
	*/

	// RVA: -1 Offset: -1 Slot: 13
	public virtual IAsyncResult BeginInvoke(T0 arg0, T1 arg1, AsyncCallback callback, object object) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x2520B00 Offset: 0x2520B00 VA: 0x2520B00
	|-UnityAction<object, int>.BeginInvoke
	|
	|-RVA: 0x2520FA0 Offset: 0x2520FA0 VA: 0x2520FA0
	|-UnityAction<object, object>.BeginInvoke
	|
	|-RVA: 0x2521270 Offset: 0x2521270 VA: 0x2521270
	|-UnityAction<Scene, Int32Enum>.BeginInvoke
	|
	|-RVA: 0x25215B8 Offset: 0x25215B8 VA: 0x25215B8
	|-UnityAction<Scene, Scene>.BeginInvoke
	*/

	// RVA: -1 Offset: -1 Slot: 14
	public virtual void EndInvoke(IAsyncResult result) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x2520B9C Offset: 0x2520B9C VA: 0x2520B9C
	|-UnityAction<object, int>.EndInvoke
	|
	|-RVA: 0x2520FD0 Offset: 0x2520FD0 VA: 0x2520FD0
	|-UnityAction<object, object>.EndInvoke
	|
	|-RVA: 0x2521318 Offset: 0x2521318 VA: 0x2521318
	|-UnityAction<Scene, Int32Enum>.EndInvoke
	|
	|-RVA: 0x252165C Offset: 0x252165C VA: 0x252165C
	|-UnityAction<Scene, Scene>.EndInvoke
	*/
}

// Namespace: UnityEngine.Events
[Serializable]
