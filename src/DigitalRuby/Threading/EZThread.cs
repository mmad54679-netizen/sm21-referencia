using System;
using System.Collections.Generic;
using System.Threading;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace DigitalRuby.Threading;

public class EZThread : MonoBehaviour
{
	public class EZThreadRunner
	{
		private bool running;

		private Action action;

		private AutoResetEvent _003CSyncEvent_003Ek__BackingField;

		public AutoResetEvent SyncEvent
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

		private void ThreadFunction()
		{
			throw null;
		}

		private void ThreadFunctionSync()
		{
			throw null;
		}

		internal EZThreadRunner(Action action, bool synchronizeWithUpdate)
		{
			throw null;
		}

		public void Stop()
		{
			throw null;
		}

		private void _003C_002Ector_003Eb__4_0(object s)
		{
			throw null;
		}

		private void _003C_002Ector_003Eb__4_1(object s)
		{
			throw null;
		}
	}

	private sealed class _003C_003Ec__DisplayClass7_0
	{
		public Func<object> a;

		public Action<object> completion;

		public _003C_003Ec__DisplayClass7_0()
		{
			throw null;
		}

		internal void _003CInternalExecute_003Eb__0(object s)
		{
			throw null;
		}
	}

	private sealed class _003C_003Ec__DisplayClass7_1
	{
		public object result;

		public _003C_003Ec__DisplayClass7_0 CS_0024_003C_003E8__locals1;

		public _003C_003Ec__DisplayClass7_1()
		{
			throw null;
		}

		internal void _003CInternalExecute_003Eb__1()
		{
			throw null;
		}
	}

	private sealed class _003C_003Ec__DisplayClass16_0
	{
		public Action action;

		public _003C_003Ec__DisplayClass16_0()
		{
			throw null;
		}

		internal object _003CExecuteInBackground_003Eb__0()
		{
			throw null;
		}
	}

	private static GameObject singletonObject;

	private static EZThread singleton;

	private readonly List<KeyValuePair<Action, float>> mainThreadActions;

	private readonly Queue<KeyValuePair<object, Action<object>>> mainThreadCompletions;

	private readonly List<EZThreadRunner> threads;

	public EZThread Instance
	{
		get
		{
			throw null;
		}
	}

	private static void EnsureCreated()
	{
		throw null;
	}

	private static void InternalExecute(Func<object> a, Action<object> completion)
	{
		throw null;
	}

	private void RunMainThreadActions()
	{
		throw null;
	}

	private void NotifyThreads()
	{
		throw null;
	}

	private void Start()
	{
		throw null;
	}

	private void SceneManagerSceneUnloaded(Scene arg0)
	{
		throw null;
	}

	private void Update()
	{
		throw null;
	}

	private void OnDestroy()
	{
		throw null;
	}

	private void OnApplicationQuit()
	{
		throw null;
	}

	public void Reset()
	{
		throw null;
	}

	public static void ExecuteInBackground(Action action)
	{
		throw null;
	}

	public static void ExecuteInBackground(Func<object> action, Action<object> completion)
	{
		throw null;
	}

	public static void ExecuteOnMainThread(Action action)
	{
		throw null;
	}

	public static void ExecuteOnMainThread(Action action, float delaySeconds)
	{
		throw null;
	}

	public static EZThreadRunner BeginThread(Action action)
	{
		throw null;
	}

	public static EZThreadRunner BeginThread(Action action, bool synchronizeWithUpdate)
	{
		throw null;
	}

	public static void EndThread(EZThreadRunner thread)
	{
		throw null;
	}

	public EZThread()
	{
		throw null;
	}
}
