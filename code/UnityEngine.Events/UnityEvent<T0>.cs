// namespace: UnityEngine.Events
// kind: class
// source: dump.cs lines 276801-277052

public abstract class UnityEvent<T0> : UnityEventBase // TypeDefIndex: 4071
{
	// Fields
	private object[] m_InvokeArray; // 0x0

	// Methods

	[RequiredByNativeCodeAttribute] // RVA: 0xDBA6B8 Offset: 0xDBA6B8 VA: 0xDBA6B8
	// RVA: -1 Offset: -1
	public void .ctor() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x2523310 Offset: 0x2523310 VA: 0x2523310
	|-UnityEvent<BarChart.BarEventArgs>..ctor
	|-UnityEvent<CandleChart.CandleEventArgs>..ctor
	|-UnityEvent<GraphChartBase.GraphEventArgs>..ctor
	|-UnityEvent<PieChart.PieEventArgs>..ctor
	|-UnityEvent<RadarChart.RadarEventArgs>..ctor
	|-UnityEvent<CinemachineBrain>..ctor
	|-UnityEvent<ObiParticlePicker.ParticlePickEventArgs>..ctor
	|-UnityEvent<object>..ctor
	|-UnityEvent<string>..ctor
	|-UnityEvent<BaseEventData>..ctor
	|-UnityEvent<GameObject>..ctor
	|-UnityEvent<MessageEventArgs>..ctor
	|
	|-RVA: 0x2522450 Offset: 0x2522450 VA: 0x2522450
	|-UnityEvent<bool>..ctor
	|
	|-RVA: 0x2522940 Offset: 0x2522940 VA: 0x2522940
	|-UnityEvent<int>..ctor
	|
	|-RVA: 0x2522E28 Offset: 0x2522E28 VA: 0x2522E28
	|-UnityEvent<Int32Enum>..ctor
	|-UnityEvent<TouchScreenKeyboard.Status>..ctor
	|
	|-RVA: 0x25237C0 Offset: 0x25237C0 VA: 0x25237C0
	|-UnityEvent<float>..ctor
	|
	|-RVA: 0x2523CB0 Offset: 0x2523CB0 VA: 0x2523CB0
	|-UnityEvent<Color>..ctor
	|
	|-RVA: 0x25241C4 Offset: 0x25241C4 VA: 0x25241C4
	|-UnityEvent<Vector2>..ctor
	*/

	// RVA: -1 Offset: -1
	public void AddListener(UnityAction<T0> call) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x252332C Offset: 0x252332C VA: 0x252332C
	|-UnityEvent<BarChart.BarEventArgs>.AddListener
	|-UnityEvent<CandleChart.CandleEventArgs>.AddListener
	|-UnityEvent<GraphChartBase.GraphEventArgs>.AddListener
	|-UnityEvent<PieChart.PieEventArgs>.AddListener
	|-UnityEvent<RadarChart.RadarEventArgs>.AddListener
	|-UnityEvent<CinemachineBrain>.AddListener
	|-UnityEvent<ObiParticlePicker.ParticlePickEventArgs>.AddListener
	|-UnityEvent<object>.AddListener
	|-UnityEvent<string>.AddListener
	|-UnityEvent<MessageEventArgs>.AddListener
	|
	|-RVA: 0x252246C Offset: 0x252246C VA: 0x252246C
	|-UnityEvent<bool>.AddListener
	|
	|-RVA: 0x252295C Offset: 0x252295C VA: 0x252295C
	|-UnityEvent<int>.AddListener
	|
	|-RVA: 0x2522E44 Offset: 0x2522E44 VA: 0x2522E44
	|-UnityEvent<Int32Enum>.AddListener
	|
	|-RVA: 0x25237DC Offset: 0x25237DC VA: 0x25237DC
	|-UnityEvent<float>.AddListener
	|
	|-RVA: 0x2523CCC Offset: 0x2523CCC VA: 0x2523CCC
	|-UnityEvent<Color>.AddListener
	|
	|-RVA: 0x25241E0 Offset: 0x25241E0 VA: 0x25241E0
	|-UnityEvent<Vector2>.AddListener
	*/

	// RVA: -1 Offset: -1
	public void RemoveListener(UnityAction<T0> call) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x2523378 Offset: 0x2523378 VA: 0x2523378
	|-UnityEvent<CinemachineBrain>.RemoveListener
	|-UnityEvent<ObiParticlePicker.ParticlePickEventArgs>.RemoveListener
	|-UnityEvent<object>.RemoveListener
	|-UnityEvent<MessageEventArgs>.RemoveListener
	|
	|-RVA: 0x25224B8 Offset: 0x25224B8 VA: 0x25224B8
	|-UnityEvent<bool>.RemoveListener
	|
	|-RVA: 0x25229A8 Offset: 0x25229A8 VA: 0x25229A8
	|-UnityEvent<int>.RemoveListener
	|
	|-RVA: 0x2522E90 Offset: 0x2522E90 VA: 0x2522E90
	|-UnityEvent<Int32Enum>.RemoveListener
	|
	|-RVA: 0x2523828 Offset: 0x2523828 VA: 0x2523828
	|-UnityEvent<float>.RemoveListener
	|
	|-RVA: 0x2523D18 Offset: 0x2523D18 VA: 0x2523D18
	|-UnityEvent<Color>.RemoveListener
	|
	|-RVA: 0x252422C Offset: 0x252422C VA: 0x252422C
	|-UnityEvent<Vector2>.RemoveListener
	*/

	// RVA: -1 Offset: -1 Slot: 6
	protected override MethodInfo FindMethod_Impl(string name, object targetObj) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x25233C0 Offset: 0x25233C0 VA: 0x25233C0
	|-UnityEvent<BarChart.BarEventArgs>.FindMethod_Impl
	|-UnityEvent<CandleChart.CandleEventArgs>.FindMethod_Impl
	|-UnityEvent<GraphChartBase.GraphEventArgs>.FindMethod_Impl
	|-UnityEvent<PieChart.PieEventArgs>.FindMethod_Impl
	|-UnityEvent<RadarChart.RadarEventArgs>.FindMethod_Impl
	|-UnityEvent<CinemachineBrain>.FindMethod_Impl
	|-UnityEvent<ObiParticlePicker.ParticlePickEventArgs>.FindMethod_Impl
	|-UnityEvent<object>.FindMethod_Impl
	|-UnityEvent<string>.FindMethod_Impl
	|-UnityEvent<BaseEventData>.FindMethod_Impl
	|-UnityEvent<GameObject>.FindMethod_Impl
	|-UnityEvent<MessageEventArgs>.FindMethod_Impl
	|
	|-RVA: 0x2522500 Offset: 0x2522500 VA: 0x2522500
	|-UnityEvent<bool>.FindMethod_Impl
	|
	|-RVA: 0x25229F0 Offset: 0x25229F0 VA: 0x25229F0
	|-UnityEvent<int>.FindMethod_Impl
	|
	|-RVA: 0x2522ED8 Offset: 0x2522ED8 VA: 0x2522ED8
	|-UnityEvent<Int32Enum>.FindMethod_Impl
	|-UnityEvent<TouchScreenKeyboard.Status>.FindMethod_Impl
	|
	|-RVA: 0x2523870 Offset: 0x2523870 VA: 0x2523870
	|-UnityEvent<float>.FindMethod_Impl
	|
	|-RVA: 0x2523D60 Offset: 0x2523D60 VA: 0x2523D60
	|-UnityEvent<Color>.FindMethod_Impl
	|
	|-RVA: 0x2524274 Offset: 0x2524274 VA: 0x2524274
	|-UnityEvent<Vector2>.FindMethod_Impl
	*/

	// RVA: -1 Offset: -1 Slot: 7
	internal override BaseInvokableCall GetDelegate(object target, MethodInfo theFunction) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x25234BC Offset: 0x25234BC VA: 0x25234BC
	|-UnityEvent<BarChart.BarEventArgs>.GetDelegate
	|-UnityEvent<CandleChart.CandleEventArgs>.GetDelegate
	|-UnityEvent<GraphChartBase.GraphEventArgs>.GetDelegate
	|-UnityEvent<PieChart.PieEventArgs>.GetDelegate
	|-UnityEvent<RadarChart.RadarEventArgs>.GetDelegate
	|-UnityEvent<CinemachineBrain>.GetDelegate
	|-UnityEvent<ObiParticlePicker.ParticlePickEventArgs>.GetDelegate
	|-UnityEvent<object>.GetDelegate
	|-UnityEvent<string>.GetDelegate
	|-UnityEvent<BaseEventData>.GetDelegate
	|-UnityEvent<GameObject>.GetDelegate
	|-UnityEvent<MessageEventArgs>.GetDelegate
	|
	|-RVA: 0x25225FC Offset: 0x25225FC VA: 0x25225FC
	|-UnityEvent<bool>.GetDelegate
	|
	|-RVA: 0x2522AEC Offset: 0x2522AEC VA: 0x2522AEC
	|-UnityEvent<int>.GetDelegate
	|
	|-RVA: 0x2522FD4 Offset: 0x2522FD4 VA: 0x2522FD4
	|-UnityEvent<Int32Enum>.GetDelegate
	|-UnityEvent<TouchScreenKeyboard.Status>.GetDelegate
	|
	|-RVA: 0x252396C Offset: 0x252396C VA: 0x252396C
	|-UnityEvent<float>.GetDelegate
	|
	|-RVA: 0x2523E5C Offset: 0x2523E5C VA: 0x2523E5C
	|-UnityEvent<Color>.GetDelegate
	|
	|-RVA: 0x2524370 Offset: 0x2524370 VA: 0x2524370
	|-UnityEvent<Vector2>.GetDelegate
	*/

	// RVA: -1 Offset: -1
	private static BaseInvokableCall GetDelegate(UnityAction<T0> action) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x2522670 Offset: 0x2522670 VA: 0x2522670
	|-UnityEvent<bool>.GetDelegate
	|
	|-RVA: 0x2522B60 Offset: 0x2522B60 VA: 0x2522B60
	|-UnityEvent<int>.GetDelegate
	|
	|-RVA: 0x2523048 Offset: 0x2523048 VA: 0x2523048
	|-UnityEvent<Int32Enum>.GetDelegate
	|
	|-RVA: 0x2523530 Offset: 0x2523530 VA: 0x2523530
	|-UnityEvent<object>.GetDelegate
	|
	|-RVA: 0x25239E0 Offset: 0x25239E0 VA: 0x25239E0
	|-UnityEvent<float>.GetDelegate
	|
	|-RVA: 0x2523ED0 Offset: 0x2523ED0 VA: 0x2523ED0
	|-UnityEvent<Color>.GetDelegate
	|
	|-RVA: 0x25243E4 Offset: 0x25243E4 VA: 0x25243E4
	|-UnityEvent<Vector2>.GetDelegate
	*/

	// RVA: -1 Offset: -1
	public void Invoke(T0 arg0) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x25235E8 Offset: 0x25235E8 VA: 0x25235E8
	|-UnityEvent<BarChart.BarEventArgs>.Invoke
	|-UnityEvent<CandleChart.CandleEventArgs>.Invoke
	|-UnityEvent<GraphChartBase.GraphEventArgs>.Invoke
	|-UnityEvent<PieChart.PieEventArgs>.Invoke
	|-UnityEvent<RadarChart.RadarEventArgs>.Invoke
	|-UnityEvent<CinemachineBrain>.Invoke
	|-UnityEvent<ObiParticlePicker.ParticlePickEventArgs>.Invoke
	|-UnityEvent<object>.Invoke
	|-UnityEvent<string>.Invoke
	|-UnityEvent<BaseEventData>.Invoke
	|-UnityEvent<GameObject>.Invoke
	|-UnityEvent<MessageEventArgs>.Invoke
	|
	|-RVA: 0x2522728 Offset: 0x2522728 VA: 0x2522728
	|-UnityEvent<bool>.Invoke
	|
	|-RVA: 0x2522C18 Offset: 0x2522C18 VA: 0x2522C18
	|-UnityEvent<int>.Invoke
	|
	|-RVA: 0x2523100 Offset: 0x2523100 VA: 0x2523100
	|-UnityEvent<Int32Enum>.Invoke
	|-UnityEvent<TouchScreenKeyboard.Status>.Invoke
	|
	|-RVA: 0x2523A98 Offset: 0x2523A98 VA: 0x2523A98
	|-UnityEvent<float>.Invoke
	|
	|-RVA: 0x2523F88 Offset: 0x2523F88 VA: 0x2523F88
	|-UnityEvent<Color>.Invoke
	|
	|-RVA: 0x252449C Offset: 0x252449C VA: 0x252449C
	|-UnityEvent<Vector2>.Invoke
	*/
}

// Namespace: UnityEngine.Events
