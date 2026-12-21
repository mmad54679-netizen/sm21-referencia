using System;
using System.Collections.Generic;
using ChartAndGraph.DataSource;

namespace ChartAndGraph;

internal class ChartSparseDataSource : ChartDataSourceBase
{
	private struct KeyElement
	{
		private ChartDataRow _003CRow_003Ek__BackingField;

		private ChartDataColumn _003CColumn_003Ek__BackingField;

		public ChartDataRow Row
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

		public ChartDataColumn Column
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

		public KeyElement(ChartDataRow row, ChartDataColumn column)
		{
			throw null;
		}

		public bool IsIn(IDataItem item)
		{
			throw null;
		}

		public bool IsInRow(ChartDataRow row)
		{
			throw null;
		}

		public bool IsInColumn(ChartDataColumn column)
		{
			throw null;
		}

		public static bool operator ==(KeyElement a, KeyElement b)
		{
			throw null;
		}

		public static bool operator !=(KeyElement a, KeyElement b)
		{
			throw null;
		}

		public override bool Equals(object obj)
		{
			throw null;
		}

		public override int GetHashCode()
		{
			throw null;
		}
	}

	private Dictionary<KeyElement, double> mData;

	private Dictionary<ChartDataItemBase, int> mChartDataToIndex;

	private KeyValuePair<KeyElement, double>? mMaxValue;

	private KeyValuePair<KeyElement, double>? mMinValue;

	private bool mFireEvent;

	private bool mSuspendEvents;

	private double[,] mRawData;

	public ChartColumnCollection mColumns;

	public ChartRowCollection mRows;

	public bool SuspendEvents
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

	public override ChartColumnCollection Columns
	{
		get
		{
			throw null;
		}
	}

	public override ChartRowCollection Rows
	{
		get
		{
			throw null;
		}
	}

	public ChartSparseDataSource()
	{
		throw null;
	}

	private void MRows_NameChanged(string arg1, IDataItem arg2)
	{
		throw null;
	}

	private void MColumns_NameChanged(string arg1, IDataItem arg2)
	{
		throw null;
	}

	private void OrderChanged(object sender, EventArgs e)
	{
		throw null;
	}

	private void FindMinMaxValue()
	{
		throw null;
	}

	public void Clear()
	{
		throw null;
	}

	private void PrepareRawData()
	{
		throw null;
	}

	private bool HasZeroItems()
	{
		throw null;
	}

	internal double? getRawMaxValue()
	{
		throw null;
	}

	internal double? getRawMinValue()
	{
		throw null;
	}

	private void ItemRemoved(IDataItem item)
	{
		throw null;
	}

	private void Rows_ItemRemoved(ChartDataRow obj)
	{
		throw null;
	}

	private void Columns_ItemRemoved(ChartDataColumn obj)
	{
		throw null;
	}

	private void EnsureRawData()
	{
		throw null;
	}

	public override double[,] getRawData()
	{
		throw null;
	}

	private bool VerifyMinMaxValue(KeyElement element, double value)
	{
		throw null;
	}

	private void InnerSetValue(ChartDataColumn column, ChartDataRow row, double amount)
	{
		throw null;
	}

	private double InnerGetValue(ChartDataColumn column, ChartDataRow row)
	{
		throw null;
	}

	public double GetValue(string ColumnName, string RowName)
	{
		throw null;
	}

	public double GetValue(string ColumnName, int rowIndex)
	{
		throw null;
	}

	public double GetValue(int columnIndex, int rowIndex)
	{
		throw null;
	}

	public void AddLabel(string columnName, int rowIndex, string text)
	{
		throw null;
	}

	public void SetValue(string ColumnName, string RowName, double amount)
	{
		throw null;
	}

	public void SetValue(string ColumnName, int rowIndex, double amount)
	{
		throw null;
	}

	public void SetValue(int columnIndex, int rowIndex, double amount)
	{
		throw null;
	}
}
