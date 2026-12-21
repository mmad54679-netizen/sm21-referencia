using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace GooglePlayGames.OurUtils;

public class PlayGamesHelperObject : MonoBehaviour
{
	private sealed class _003C_003Ec__DisplayClass10_0
	{
		public IEnumerator action;

		public _003C_003Ec__DisplayClass10_0()
		{
			throw null;
		}

		internal void _003CRunCoroutine_003Eb__0()
		{
			throw null;
		}
	}

	private static PlayGamesHelperObject instance;

	private static bool sIsDummy;

	private static List<Action> sQueue;

	private List<Action> localQueue;

	private static bool sQueueEmpty;

	private static List<Action<bool>> sPauseCallbackList;

	private static List<Action<bool>> sFocusCallbackList;

	public static void CreateObject()
	{
		throw null;
	}

	public void Awake()
	{
		throw null;
	}

	public void OnDisable()
	{
		throw null;
	}

	public static void RunCoroutine(IEnumerator action)
	{
		throw null;
	}

	public static void RunOnGameThread(Action action)
	{
		throw null;
	}

	public void Update()
	{
		throw null;
	}

	public void OnApplicationFocus(bool focused)
	{
		throw null;
	}

	public void OnApplicationPause(bool paused)
	{
		throw null;
	}

	public static void AddFocusCallback(Action<bool> callback)
	{
		throw null;
	}

	public static bool RemoveFocusCallback(Action<bool> callback)
	{
		throw null;
	}

	public static void AddPauseCallback(Action<bool> callback)
	{
		throw null;
	}

	public static bool RemovePauseCallback(Action<bool> callback)
	{
		throw null;
	}

	public PlayGamesHelperObject()
	{
		throw null;
	}

	static PlayGamesHelperObject()
	{
		throw null;
	}
}
