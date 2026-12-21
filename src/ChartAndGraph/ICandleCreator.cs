using System.Collections.Generic;
using UnityEngine;

namespace ChartAndGraph;

internal interface ICandleCreator
{
	void Generate(CandleChart parent, Rect viewRect, IList<CandleChartData.CandleValue> value, CandleChartData.CandleSettings settings);
}
