using System.Collections.Generic;
using UnityEngine;

namespace ChartAndGraph;

public abstract class AxisBase : ChartSettingItemBase, ISerializationCallbackReceiver
{
	internal class TextData
	{
		public ChartDivisionInfo info;

		public float interp;

		public int fractionDigits;

		public TextData()
		{
			throw null;
		}
	}

	private sealed class _003C_003Ec__DisplayClass24_0
	{
		public double startValue;

		public double range;

		public double parentSize;

		public _003C_003Ec__DisplayClass24_0()
		{
			throw null;
		}

		internal double _003CDrawDivisions_003Eb__0(double x)
		{
			throw null;
		}
	}

	private bool SimpleView;

	private AxisFormat format;

	private AutoFloat depth;

	private ChartMainDivisionInfo mainDivisions;

	private ChartSubDivisionInfo subDivisions;

	private Dictionary<double, string> mFormats;

	private List<double> mTmpToRemove;

	public AxisFormat Format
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

	public AutoFloat Depth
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

	public ChartMainDivisionInfo MainDivisions
	{
		get
		{
			throw null;
		}
	}

	public ChartDivisionInfo SubDivisions
	{
		get
		{
			throw null;
		}
	}

	public void ClearFormats()
	{
		throw null;
	}

	public AxisBase()
	{
		throw null;
	}

	private void AddInnerItems()
	{
		throw null;
	}

	public void ValidateProperties()
	{
		throw null;
	}

	private void GetStartEnd(AnyChart parent, ChartOrientation orientation, float total, out float start, out float end)
	{
		throw null;
	}

	private void SetMeshUv(IChartMesh mesh, float length, float offset)
	{
		throw null;
	}

	private void DrawDivisions(double scrollOffset, AnyChart parent, Transform parentTransform, ChartDivisionInfo info, IChartMesh mesh, int group, ChartOrientation orientation, double gap, bool oppositeSide, double mainGap)
	{
		throw null;
	}

	private void GetDirectionVectors(AnyChart parent, ChartDivisionInfo info, ChartOrientation orientation, float scrollOffset, bool oppositeSide, out DoubleVector3 startPosition, out DoubleVector3 lengthDirection, out DoubleVector3 advanceDirection)
	{
		throw null;
	}

	internal void AddSubdivisionToChartMesh(double scrollOffset, AnyChart parent, Transform parentTransform, IChartMesh mesh, ChartOrientation orientation)
	{
		throw null;
	}

	private double? GetMainGap(AnyChart parent, double range)
	{
		throw null;
	}

	internal void AddMainDivisionToChartMesh(double scrollOffset, AnyChart parent, Transform parentTransform, IChartMesh mesh, ChartOrientation orientation)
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
}
