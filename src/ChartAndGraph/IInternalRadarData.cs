using System;

namespace ChartAndGraph;

internal interface IInternalRadarData
{
	ChartSparseDataSource InternalDataSource { get; }

	event EventHandler InternalDataChanged;

	double GetMinValue();

	double GetMaxValue();

	RadarChartData.CategoryData getCategoryData(int i);
}
