using System;
using System.Collections.Generic;
using ChartAndGraph.Axis;
using UnityEngine;
using UnityEngine.Events;

namespace ChartAndGraph;

[Serializable]
public abstract class AnyChart : MonoBehaviour, IInternalUse, ISerializationCallbackReceiver
{
	public enum FitType
	{
		None,
		Aspect,
		Height,
		Width
	}

	public enum FitAlign
	{
		StartXCenterY,
		CenterXStartY,
		CenterXCenterY,
		StartXStartY
	}

	private Vector2 mLastSetSize;

	private bool mGenerating;

	private Dictionary<double, string> mHorizontalValueToStringMap;

	private Dictionary<double, string> mVerticalValueToStringMap;

	private Dictionary<DoubleVector3, KeyValuePair<string, string>> mVectorToValueMap;

	protected GameObject mFixPosition;

	public UnityEvent OnRedraw;

	private bool keepOrthoSize;

	private bool paperEffectText;

	private bool vRSpaceText;

	private float vRSpaceScale;

	private bool maintainLabelSize;

	private HashSet<object> mHovered;

	private bool _003CIsUnderCanvas_003Ek__BackingField;

	private bool _003CCanvasChanged_003Ek__BackingField;

	protected ItemLabels mItemLabels;

	protected VerticalAxis mVerticalAxis;

	protected HorizontalAxis mHorizontalAxis;

	protected CategoryLabels mCategoryLabels;

	protected GroupLabels mGroupLabels;

	protected GameObject VerticalMainDevisions;

	protected GameObject VerticalSubDevisions;

	protected GameObject HorizontalMainDevisions;

	protected GameObject HorizontalSubDevisions;

	private bool mGenerateOnNextUpdate;

	private bool mRealtimeOnNextUpdate;

	protected bool hideHierarchy;

	private List<IAxisGenerator> mAxis;

	private TextController mTextController;

	public Dictionary<DoubleVector3, KeyValuePair<string, string>> VectorValueToStringMap
	{
		get
		{
			throw null;
		}
	}

	public Dictionary<double, string> VerticalValueToStringMap
	{
		get
		{
			throw null;
		}
	}

	public Dictionary<double, string> HorizontalValueToStringMap
	{
		get
		{
			throw null;
		}
	}

	protected virtual Camera TextCameraLink
	{
		get
		{
			throw null;
		}
	}

	protected virtual float TextIdleDistanceLink
	{
		get
		{
			throw null;
		}
	}

	public bool KeepOrthoSize
	{
		get
		{
			throw null;
		}
		set
		{
			throw null;
		}
	}

	public bool PaperEffectText
	{
		get
		{
			throw null;
		}
		set
		{
			throw null;
		}
	}

	public bool VRSpaceText
	{
		get
		{
			throw null;
		}
		set
		{
			throw null;
		}
	}

	public float VRSpaceScale
	{
		get
		{
			throw null;
		}
		set
		{
			throw null;
		}
	}

	public bool MaintainLabelSize
	{
		get
		{
			throw null;
		}
		set
		{
			throw null;
		}
	}

	protected bool IsUnderCanvas
	{
		get
		{
			throw null;
		}
		private set
		{
			throw null;
		}
	}

	protected bool CanvasChanged
	{
		get
		{
			throw null;
		}
		private set
		{
			throw null;
		}
	}

	protected abstract float TotalDepthLink { get; }

	protected abstract float TotalHeightLink { get; }

	protected abstract float TotalWidthLink { get; }

	protected abstract IChartData DataLink { get; }

	public abstract bool IsCanvas { get; }

	public float TotalWidth
	{
		get
		{
			throw null;
		}
	}

	public float TotalHeight
	{
		get
		{
			throw null;
		}
	}

	public float TotalDepth
	{
		get
		{
			throw null;
		}
	}

	bool IInternalUse.HideHierarchy
	{
		get
		{
			throw null;
		}
	}

	protected bool Invalidating
	{
		get
		{
			throw null;
		}
	}

	protected TextController TextController
	{
		get
		{
			throw null;
		}
		private set
		{
			throw null;
		}
	}

	protected abstract LegenedData LegendInfo { get; }

	public abstract bool SupportRealtimeGeneration { get; }

	protected GameObject FixPosition
	{
		get
		{
			throw null;
		}
	}

	protected virtual ChartMagin MarginLink
	{
		get
		{
			throw null;
		}
	}

	protected virtual Vector3 CanvasFitOffset
	{
		get
		{
			throw null;
		}
	}

	protected virtual FitType FitAspectCanvas
	{
		get
		{
			throw null;
		}
	}

	protected virtual FitAlign FitAlignCanvas
	{
		get
		{
			throw null;
		}
	}

	ItemLabels IInternalUse.ItemLabels
	{
		get
		{
			throw null;
		}
		set
		{
			throw null;
		}
	}

	VerticalAxis IInternalUse.VerticalAxis
	{
		get
		{
			throw null;
		}
		set
		{
			throw null;
		}
	}

	HorizontalAxis IInternalUse.HorizontalAxis
	{
		get
		{
			throw null;
		}
		set
		{
			throw null;
		}
	}

	CategoryLabels IInternalUse.CategoryLabels
	{
		get
		{
			throw null;
		}
		set
		{
			throw null;
		}
	}

	GroupLabels IInternalUse.GroupLabels
	{
		get
		{
			throw null;
		}
		set
		{
			throw null;
		}
	}

	TextController IInternalUse.InternalTextController
	{
		get
		{
			throw null;
		}
	}

	LegenedData IInternalUse.InternalLegendInfo
	{
		get
		{
			throw null;
		}
	}

	Camera IInternalUse.InternalTextCamera
	{
		get
		{
			throw null;
		}
	}

	float IInternalUse.InternalTextIdleDistance
	{
		get
		{
			throw null;
		}
	}

	float IInternalUse.InternalTotalDepth
	{
		get
		{
			throw null;
		}
	}

	float IInternalUse.InternalTotalWidth
	{
		get
		{
			throw null;
		}
	}

	float IInternalUse.InternalTotalHeight
	{
		get
		{
			throw null;
		}
	}

	protected abstract bool SupportsCategoryLabels { get; }

	protected abstract bool SupportsItemLabels { get; }

	protected abstract bool SupportsGroupLables { get; }

	bool IInternalUse.InternalSupportsCategoryLables
	{
		get
		{
			throw null;
		}
	}

	bool IInternalUse.InternalSupportsGroupLabels
	{
		get
		{
			throw null;
		}
	}

	bool IInternalUse.InternalSupportsItemLabels
	{
		get
		{
			throw null;
		}
	}

	private event Action ChartGenerated
	{
		add
		{
			throw null;
		}
		remove
		{
			throw null;
		}
	}

	event Action IInternalUse.Generated
	{
		add
		{
			throw null;
		}
		remove
		{
			throw null;
		}
	}

	private void AxisChanged(object sender, EventArgs e)
	{
		throw null;
	}

	protected virtual void OnPropertyUpdated()
	{
		throw null;
	}

	private void Labels_OnDataChanged(object sender, EventArgs e)
	{
		throw null;
	}

	private void Labels_OnDataUpdate(object sender, EventArgs e)
	{
		throw null;
	}

	protected virtual void OnLabelSettingChanged()
	{
		throw null;
	}

	protected virtual double GetScrollOffset(int axis)
	{
		throw null;
	}

	protected void FixAxisLabels()
	{
		throw null;
	}

	protected virtual void OnAxisValuesChanged()
	{
		throw null;
	}

	protected virtual void OnLabelSettingsSet()
	{
		throw null;
	}

	protected virtual void Start()
	{
		throw null;
	}

	private void DoCanvas(bool start)
	{
		throw null;
	}

	private void CreateTextController()
	{
		throw null;
	}

	protected void EnsureTextController()
	{
		throw null;
	}

	protected virtual void InvalidateRealtime()
	{
		throw null;
	}

	protected virtual void Invalidate()
	{
		throw null;
	}

	protected virtual void Update()
	{
		throw null;
	}

	protected virtual void LateUpdate()
	{
		throw null;
	}

	protected virtual void OnValidate()
	{
		throw null;
	}

	protected abstract bool HasValues(AxisBase axis);

	protected abstract double MaxValue(AxisBase axis);

	protected abstract double MinValue(AxisBase axis);

	protected virtual void OnEnable()
	{
		throw null;
	}

	protected virtual void OnDisable()
	{
		throw null;
	}

	protected void InvokeOnRedraw()
	{
		throw null;
	}

	public virtual void GenerateRealtime()
	{
		throw null;
	}

	public void GenerateChart()
	{
		throw null;
	}

	public virtual void InternalGenerateChart()
	{
		throw null;
	}

	protected virtual void ClearChart()
	{
		throw null;
	}

	private void FitCanvas()
	{
		throw null;
	}

	protected virtual void OnNonHoverted()
	{
		throw null;
	}

	protected virtual void OnItemLeave(object userData, string type)
	{
		throw null;
	}

	protected virtual void OnItemSelected(object userData)
	{
		throw null;
	}

	protected virtual void OnItemHoverted(object userData)
	{
		throw null;
	}

	protected internal virtual IAxisGenerator InternalUpdateAxis(ref GameObject axisObject, AxisBase axisBase, ChartOrientation axisOrientation, bool isSubDiv, bool forceRecreate, double scrollOffset)
	{
		throw null;
	}

	protected virtual void ValidateProperties()
	{
		throw null;
	}

	protected void GenerateAxis(bool force)
	{
		throw null;
	}

	protected void RaiseChartGenerated()
	{
		throw null;
	}

	void IInternalUse.InternalItemSelected(object userData)
	{
		throw null;
	}

	void IInternalUse.InternalItemLeave(object userData)
	{
		throw null;
	}

	void IInternalUse.InternalItemHovered(object userData)
	{
		throw null;
	}

	void IInternalUse.CallOnValidate()
	{
		throw null;
	}

	bool IInternalUse.InternalHasValues(AxisBase axis)
	{
		throw null;
	}

	double IInternalUse.InternalMaxValue(AxisBase axis)
	{
		throw null;
	}

	double IInternalUse.InternalMinValue(AxisBase axis)
	{
		throw null;
	}

	void ISerializationCallbackReceiver.OnBeforeSerialize()
	{
		throw null;
	}

	void ISerializationCallbackReceiver.OnAfterDeserialize()
	{
		throw null;
	}

	protected virtual void OnBeforeSerializeEvent()
	{
		throw null;
	}

	protected virtual void OnAfterDeserializeEvent()
	{
		throw null;
	}

	protected AnyChart()
	{
		throw null;
	}
}
