using System;
using System.Collections.Generic;
using System.Text;
using UnityEngine;

namespace ChartAndGraph;

public class WorldSpaceGraphChart : GraphChartBase
{
	private sealed class _003C_003Ec__DisplayClass27_0
	{
		public string category;

		public _003C_003Ec__DisplayClass27_0()
		{
			throw null;
		}

		internal bool _003CGetCategoryDepth_003Eb__0(GraphData.CategoryData x)
		{
			throw null;
		}
	}

	[Serializable]
	private sealed class _003C_003Ec
	{
		public static readonly _003C_003Ec _003C_003E9;

		public static Func<DoubleVector3, Vector3> _003C_003E9__33_0;

		static _003C_003Ec()
		{
			throw null;
		}

		public _003C_003Ec()
		{
			throw null;
		}

		internal Vector3 _003CInternalGenerateChart_003Eb__33_0(DoubleVector3 x)
		{
			throw null;
		}
	}

	private StringBuilder mRealtimeStringBuilder;

	protected Dictionary<string, List<BillboardText>> m3DTexts;

	private float totalDepth;

	private GameObject mEmptyPointPrefab;

	private Camera textCamera;

	private float textIdleDistance;

	public Camera TextCamera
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

	public float TextIdleDistance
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

	protected override Camera TextCameraLink
	{
		get
		{
			throw null;
		}
	}

	protected override float TextIdleDistanceLink
	{
		get
		{
			throw null;
		}
	}

	protected override float TotalDepthLink
	{
		get
		{
			throw null;
		}
	}

	public override bool IsCanvas
	{
		get
		{
			throw null;
		}
	}

	public override bool SupportRealtimeGeneration
	{
		get
		{
			throw null;
		}
	}

	protected override void OnPropertyUpdated()
	{
		throw null;
	}

	private GameObject CreatePointObject(GraphData.CategoryData data)
	{
		throw null;
	}

	private FillPathGenerator CreateFillObject(GraphData.CategoryData data)
	{
		throw null;
	}

	private PathGenerator CreateLineObject(GraphData.CategoryData data)
	{
		throw null;
	}

	protected override void OnNonHoverted()
	{
		throw null;
	}

	protected override double GetCategoryDepth(string category)
	{
		throw null;
	}

	protected override void OnItemHoverted(object userData)
	{
		throw null;
	}

	private void AddBillboardText(string cat, BillboardText text)
	{
		throw null;
	}

	protected override void ClearChart()
	{
		throw null;
	}

	public override void ClearCache()
	{
		throw null;
	}

	public override void GenerateRealtime()
	{
		throw null;
	}

	public override void InternalGenerateChart()
	{
		throw null;
	}

	internal override void SetAsMixedSeries()
	{
		throw null;
	}

	public WorldSpaceGraphChart()
	{
		throw null;
	}
}
