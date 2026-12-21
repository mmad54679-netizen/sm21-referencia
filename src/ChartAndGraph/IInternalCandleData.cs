using System;
using System.Collections.Generic;

namespace ChartAndGraph;

internal interface IInternalCandleData
{
	int TotalCategories { get; }

	IEnumerable<CandleChartData.CategoryData> Categories { get; }

	event EventHandler InternalDataChanged;

	event Action<int, string> InternalRealTimeDataChanged;

	double GetMinValue(int axis, bool dataValue);

	double GetMaxValue(int axis, bool dataValue);

	void OnBeforeSerialize();

	void OnAfterDeserialize();
}
