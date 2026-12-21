using System;

namespace ChartAndGraph.DataSource;

internal abstract class ChartDataItemBase : IDataItem
{
	private string mName;

	private string mPrevName;

	private object _003CUserData_003Ek__BackingField;

	private ChartDynamicMaterial _003CMaterial_003Ek__BackingField;

	public string Name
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

	public object UserData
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

	public ChartDynamicMaterial Material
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

	public event Action<string, IDataItem> NameChanged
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

	public ChartDataItemBase(string name)
	{
		throw null;
	}

	public void CancelNameChange()
	{
		throw null;
	}
}
