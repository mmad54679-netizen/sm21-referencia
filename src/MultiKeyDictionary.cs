using System.Collections.Generic;

public class MultiKeyDictionary<T1, T2, T3> : Dictionary<T1, Dictionary<T2, T3>>
{
	public new Dictionary<T2, T3> Item
	{
		get
		{
			throw null;
		}
	}

	public bool ContainsKey(T1 key1, T2 key2)
	{
		throw null;
	}

	public MultiKeyDictionary()
	{
		throw null;
	}
}
