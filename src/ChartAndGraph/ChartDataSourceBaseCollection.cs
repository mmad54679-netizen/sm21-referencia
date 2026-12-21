using System;
using System.Collections;
using System.Collections.Generic;
using ChartAndGraph.DataSource;

namespace ChartAndGraph;

public abstract class ChartDataSourceBaseCollection<T> : ICollection<T>, IEnumerable<T>, IEnumerable where T : class, IDataItem
{
	private Dictionary<string, T> mNameToItem;

	private List<T> mItems;

	protected abstract string ItemTypeName { get; }

	public T Item
	{
		get
		{
			throw null;
		}
	}

	public T Item
	{
		get
		{
			throw null;
		}
	}

	public int Count
	{
		get
		{
			throw null;
		}
	}

	public bool IsReadOnly
	{
		get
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

	public event EventHandler OrderChanged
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

	public event Action<T> ItemRemoved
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

	public void Add(T item)
	{
		throw null;
	}

	public bool TryGetIndexByName(string name, out int result)
	{
		throw null;
	}

	public void Insert(int index, T item)
	{
		throw null;
	}

	private void NameChangedHandler(string prevName, IDataItem item)
	{
		throw null;
	}

	public void Clear()
	{
		throw null;
	}

	public bool Contains(T item)
	{
		throw null;
	}

	public void CopyTo(T[] array, int arrayIndex)
	{
		throw null;
	}

	public bool Remove(T item)
	{
		throw null;
	}

	public IEnumerator<T> GetEnumerator()
	{
		throw null;
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		throw null;
	}

	protected ChartDataSourceBaseCollection()
	{
		throw null;
	}
}
