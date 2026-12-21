using System;
using ChartAndGraph.Common;

namespace ChartAndGraph.DataSource;

internal abstract class ChartDataSourceBase
{
	public class DataValueChangedEventArgs : EventArgs
	{
		private ChartItemIndex _003CItemIndex_003Ek__BackingField;

		private double _003COldValue_003Ek__BackingField;

		private double _003CNewValue_003Ek__BackingField;

		private bool _003CMinMaxChanged_003Ek__BackingField;

		public ChartItemIndex ItemIndex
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

		public double OldValue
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

		public double NewValue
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

		public bool MinMaxChanged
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

		public DataValueChangedEventArgs(int group, int category, double oldValue, double newValue, bool minMaxChanged)
		{
			throw null;
		}
	}

	public abstract ChartColumnCollection Columns { get; }

	public abstract ChartRowCollection Rows { get; }

	public event EventHandler DataStructureChanged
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

	public event EventHandler<DataValueChangedEventArgs> DataValueChanged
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

	protected void OnDataStructureChanged()
	{
		throw null;
	}

	protected void OnDataValueChanged(DataValueChangedEventArgs data)
	{
		throw null;
	}

	public abstract double[,] getRawData();

	protected ChartDataSourceBase()
	{
		throw null;
	}
}
