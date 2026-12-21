using System;

namespace ChartAndGraph.DataSource;

public interface IDataItem
{
	string Name { get; set; }

	event Action<string, IDataItem> NameChanged;

	void CancelNameChange();
}
