using System.Collections.Generic;

namespace ChartAndGraph;

internal interface IMixedSeriesProxy
{
	bool AddCategory(string category, BaseScrollableCategoryData data);

	bool HasCategory(string catgeory);

	void ClearCategory(string category);

	void AppendDatum(string category, MixedSeriesGenericValue value);

	void AppendDatum(string category, IList<MixedSeriesGenericValue> value);
}
