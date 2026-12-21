using UnityEngine;

namespace ChartAndGraph.Axis;

public interface IAxisGenerator
{
	Object This();

	GameObject GetGameObject();

	void FixLabels(AnyChart parent);

	void SetAxis(double scrollOffset, AnyChart parent, AxisBase axis, ChartOrientation axisOrientation, bool isSubDivisions);
}
