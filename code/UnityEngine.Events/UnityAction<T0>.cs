// namespace: UnityEngine.Events
// kind: class
// source: dump.cs lines 276663-276800

public sealed class UnityAction<T0> : MulticastDelegate // TypeDefIndex: 4070
{
	// Methods

	// RVA: -1 Offset: -1
	public void .ctor(object object, IntPtr method) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x251F680 Offset: 0x251F680 VA: 0x251F680
	|-UnityAction<BarChart.BarEventArgs>..ctor
	|-UnityAction<CandleChart.CandleEventArgs>..ctor
	|-UnityAction<GraphChartBase.GraphEventArgs>..ctor
	|-UnityAction<PieChart.PieEventArgs>..ctor
	|-UnityAction<RadarChart.RadarEventArgs>..ctor
	|-UnityAction<CinemachineBrain>..ctor
	|-UnityAction<ObiParticlePicker.ParticlePickEventArgs>..ctor
	|-UnityAction<List<IEventSystemHandler>>..ctor
	|-UnityAction<object>..ctor
	|-UnityAction<string>..ctor
	|-UnityAction<Component>..ctor
	|-UnityAction<MessageEventArgs>..ctor
	|-UnityAction<CommandBuffer>..ctor
	|-UnityAction<LayoutRebuilder>..ctor
	|
	|-RVA: 0x251ED44 Offset: 0x251ED44 VA: 0x251ED44
	|-UnityAction<bool>..ctor
	|
	|-RVA: 0x251F060 Offset: 0x251F060 VA: 0x251F060
	|-UnityAction<int>..ctor
	|
	|-RVA: 0x251F368 Offset: 0x251F368 VA: 0x251F368
	|-UnityAction<Int32Enum>..ctor
	|
	|-RVA: 0x251FA54 Offset: 0x251FA54 VA: 0x251FA54
	|-UnityAction<float>..ctor
	|
	|-RVA: 0x251FD5C Offset: 0x251FD5C VA: 0x251FD5C
	|-UnityAction<Color>..ctor
	|
	|-RVA: 0x25200B8 Offset: 0x25200B8 VA: 0x25200B8
	|-UnityAction<Scene>..ctor
	|
	|-RVA: 0x25203C8 Offset: 0x25203C8 VA: 0x25203C8
	|-UnityAction<Vector2>..ctor
	*/

	// RVA: -1 Offset: -1 Slot: 12
	public virtual void Invoke(T0 arg0) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x251ED54 Offset: 0x251ED54 VA: 0x251ED54
	|-UnityAction<bool>.Invoke
	|
	|-RVA: 0x251F070 Offset: 0x251F070 VA: 0x251F070
	|-UnityAction<int>.Invoke
	|
	|-RVA: 0x251F378 Offset: 0x251F378 VA: 0x251F378
	|-UnityAction<Int32Enum>.Invoke
	|
	|-RVA: 0x251F690 Offset: 0x251F690 VA: 0x251F690
	|-UnityAction<object>.Invoke
	|-UnityAction<string>.Invoke
	|-UnityAction<Component>.Invoke
	|
	|-RVA: 0x251FA64 Offset: 0x251FA64 VA: 0x251FA64
	|-UnityAction<float>.Invoke
	|
	|-RVA: 0x251FD6C Offset: 0x251FD6C VA: 0x251FD6C
	|-UnityAction<Color>.Invoke
	|
	|-RVA: 0x25200C8 Offset: 0x25200C8 VA: 0x25200C8
	|-UnityAction<Scene>.Invoke
	|
	|-RVA: 0x25203D8 Offset: 0x25203D8 VA: 0x25203D8
	|-UnityAction<Vector2>.Invoke
	*/

	// RVA: -1 Offset: -1 Slot: 13
	public virtual IAsyncResult BeginInvoke(T0 arg0, AsyncCallback callback, object object) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x251EFC4 Offset: 0x251EFC4 VA: 0x251EFC4
	|-UnityAction<bool>.BeginInvoke
	|
	|-RVA: 0x251F2D0 Offset: 0x251F2D0 VA: 0x251F2D0
	|-UnityAction<int>.BeginInvoke
	|
	|-RVA: 0x251F5E8 Offset: 0x251F5E8 VA: 0x251F5E8
	|-UnityAction<Int32Enum>.BeginInvoke
	|
	|-RVA: 0x251FA24 Offset: 0x251FA24 VA: 0x251FA24
	|-UnityAction<object>.BeginInvoke
	|
	|-RVA: 0x251FCC4 Offset: 0x251FCC4 VA: 0x251FCC4
	|-UnityAction<float>.BeginInvoke
	|
	|-RVA: 0x252001C Offset: 0x252001C VA: 0x252001C
	|-UnityAction<Color>.BeginInvoke
	|
	|-RVA: 0x2520330 Offset: 0x2520330 VA: 0x2520330
	|-UnityAction<Scene>.BeginInvoke
	|
	|-RVA: 0x252064C Offset: 0x252064C VA: 0x252064C
	|-UnityAction<Vector2>.BeginInvoke
	*/

	// RVA: -1 Offset: -1 Slot: 14
	public virtual void EndInvoke(IAsyncResult result) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x251F054 Offset: 0x251F054 VA: 0x251F054
	|-UnityAction<bool>.EndInvoke
	|
	|-RVA: 0x251F35C Offset: 0x251F35C VA: 0x251F35C
	|-UnityAction<int>.EndInvoke
	|
	|-RVA: 0x251F674 Offset: 0x251F674 VA: 0x251F674
	|-UnityAction<Int32Enum>.EndInvoke
	|
	|-RVA: 0x251FA48 Offset: 0x251FA48 VA: 0x251FA48
	|-UnityAction<object>.EndInvoke
	|
	|-RVA: 0x251FD50 Offset: 0x251FD50 VA: 0x251FD50
	|-UnityAction<float>.EndInvoke
	|
	|-RVA: 0x25200AC Offset: 0x25200AC VA: 0x25200AC
	|-UnityAction<Color>.EndInvoke
	|
	|-RVA: 0x25203BC Offset: 0x25203BC VA: 0x25203BC
	|-UnityAction<Scene>.EndInvoke
	|
	|-RVA: 0x25206D8 Offset: 0x25206D8 VA: 0x25206D8
	|-UnityAction<Vector2>.EndInvoke
	*/
}

// Namespace: UnityEngine.Events
[Serializable]
