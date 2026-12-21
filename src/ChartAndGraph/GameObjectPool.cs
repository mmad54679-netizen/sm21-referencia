using System.Collections.Generic;
using UnityEngine;

namespace ChartAndGraph;

internal class GameObjectPool<T> where T : MonoBehaviour
{
	private List<T> mPool;

	public void RecycleObject(T obj)
	{
		throw null;
	}

	public T TakeObject()
	{
		throw null;
	}

	public void DestoryAll()
	{
		throw null;
	}

	public void DeactivateObjects()
	{
		throw null;
	}

	public GameObjectPool()
	{
		throw null;
	}
}
