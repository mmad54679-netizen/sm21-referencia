using System;
using System.Collections.Generic;
using UnityEngine;

public class DebugController : MonoBehaviour
{
	[Serializable]
	private sealed class _003C_003Ec
	{
		public static readonly _003C_003Ec _003C_003E9;

		public static Action<int> _003C_003E9__10_1;

		public static Action<int> _003C_003E9__10_2;

		public static Action _003C_003E9__10_3;

		public static Action _003C_003E9__10_4;

		static _003C_003Ec()
		{
			throw null;
		}

		public _003C_003Ec()
		{
			throw null;
		}

		internal void _003CAwake_003Eb__10_1(int x)
		{
			throw null;
		}

		internal void _003CAwake_003Eb__10_2(int x)
		{
			throw null;
		}

		internal void _003CAwake_003Eb__10_3()
		{
			throw null;
		}

		internal void _003CAwake_003Eb__10_4()
		{
			throw null;
		}
	}

	public static DebugController Instance;

	private bool showConsole;

	private bool showHelp;

	private string input;

	public static DebugCommand HELP;

	public static DebugCommand<int> ADD_CASH;

	public static DebugCommand GOAL_PLAYERS_TSV;

	public static DebugCommand<int> CONCERNS_DEBUG;

	public static DebugCommand CONCERNS_SNAPSHOT;

	public List<object> commandList;

	private Vector2 scroll;

	private void Awake()
	{
		throw null;
	}

	public static DebugController GetInstance()
	{
		throw null;
	}

	public void ToggleConsole()
	{
		throw null;
	}

	private void OnReturn()
	{
		throw null;
	}

	private void OnGUI()
	{
		throw null;
	}

	private void HandleInput()
	{
		throw null;
	}

	public DebugController()
	{
		throw null;
	}

	static DebugController()
	{
		throw null;
	}

	private void _003CAwake_003Eb__10_0()
	{
		throw null;
	}
}
