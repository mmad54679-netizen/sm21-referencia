using UnityEngine;

public class DontDestroySingleton<T> : MonoBehaviour where T : DontDestroySingleton<T>
{
	private static T instance;

	public static T Instance
	{
		get
		{
			throw null;
		}
	}

	private void Awake()
	{
		throw null;
	}

	public DontDestroySingleton()
	{
		throw null;
	}

	static DontDestroySingleton()
	{
		throw null;
	}
}
