using System;
using UnityEngine.Events;

[Serializable]
public class StringChangeEvent : UnityEvent<string, int>
{
	public StringChangeEvent()
	{
		throw null;
	}
}
