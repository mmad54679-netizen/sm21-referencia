using System;
using System.Collections.Generic;
using System.Text;
using UnityEngine;

namespace ChartAndGraph;

public class GraphChart : GraphChartBase, ICanvas
{
	private class CategoryObject
	{
		public CanvasChartMesh mItemLabels;

		public CanvasLines mLines;

		public CanvasLines mDots;

		public CanvasLines mFill;

		public Dictionary<int, string> mCahced;

		public CategoryObject()
		{
			throw null;
		}
	}

	private sealed class _003C_003Ec__DisplayClass40_0
	{
		public string catName;

		public GraphChart _003C_003E4__this;

		public _003C_003Ec__DisplayClass40_0()
		{
			throw null;
		}

		internal void _003CInternalGenerateChart_003Eb__4(int idx, int t, object d, Vector2 pos)
		{
			throw null;
		}

		internal void _003CInternalGenerateChart_003Eb__5(int idx, int t, object d, Vector2 pos)
		{
			throw null;
		}

		internal void _003CInternalGenerateChart_003Eb__6()
		{
			throw null;
		}

		internal void _003CInternalGenerateChart_003Eb__0(int idx, int t, object d, Vector2 pos)
		{
			throw null;
		}

		internal void _003CInternalGenerateChart_003Eb__1(int idx, int t, object d, Vector2 pos)
		{
			throw null;
		}

		internal void _003CInternalGenerateChart_003Eb__2()
		{
			throw null;
		}
	}

	[Serializable]
	private sealed class _003C_003Ec
	{
		public static readonly _003C_003Ec _003C_003E9;

		public static Func<DoubleVector3, Vector4> _003C_003E9__40_3;

		static _003C_003Ec()
		{
			throw null;
		}

		public _003C_003Ec()
		{
			throw null;
		}

		internal Vector4 _003CInternalGenerateChart_003Eb__40_3(DoubleVector3 x)
		{
			throw null;
		}
	}

	private HashSet<string> mOccupiedCateogies;

	private Dictionary<string, CategoryObject> mCategoryObjects;

	private List<DoubleVector3> mTmpData;

	private List<DoubleVector4> mClipped;

	private List<Vector4> mTransformed;

	private List<int> mTmpToRemove;

	private bool SupressRealtimeGeneration;

	private StringBuilder mRealtimeStringBuilder;

	public GraphEvent LineClicked;

	public GraphEvent LineHovered;

	private bool fitToContainer;

	private ChartMagin fitMargin;

	private bool enableBetaOptimization;

	public bool FitToContainer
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

	public ChartMagin FitMargin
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

	private bool EnableBetaOptimization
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

	protected override ChartMagin MarginLink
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

	protected override FitType FitAspectCanvas
	{
		get
		{
			throw null;
		}
	}

	protected void OnLineSelected(object userData)
	{
		throw null;
	}

	protected void OnLineHovered(object userData)
	{
		throw null;
	}

	private CanvasLines CreateDataObject(GraphData.CategoryData data, GameObject rectMask)
	{
		throw null;
	}

	protected override void Update()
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

	protected override double GetCategoryDepth(string category)
	{
		throw null;
	}

	private double AddRadius(double radius, double mag, double min, double max)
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

	private void Dots_Leave(string category)
	{
		throw null;
	}

	private void Lines_Leave(string category)
	{
		throw null;
	}

	private void Dots_Click(string category, int idx, Vector2 pos)
	{
		throw null;
	}

	private void Lines_Clicked(string category, int idx, Vector2 pos)
	{
		throw null;
	}

	private void Lines_Hover(string category, int idx, Vector2 pos)
	{
		throw null;
	}

	private void Dots_Hover(string category, int idx, Vector2 pos)
	{
		throw null;
	}

	protected override void OnItemHoverted(object userData)
	{
		throw null;
	}

	protected override void OnItemSelected(object userData)
	{
		throw null;
	}

	private void AddOccupiedCategory(string cat, string type)
	{
		throw null;
	}

	protected override void OnItemLeave(object userData, string type)
	{
		throw null;
	}

	internal override void SetAsMixedSeries()
	{
		throw null;
	}

	public GraphChart()
	{
		throw null;
	}

	private bool _003COnItemLeave_003Eb__50_0(string x)
	{
		throw null;
	}
}
