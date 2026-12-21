using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class Console : UIBehaviour, IUpdateSelectedHandler, IEventSystemHandler
{
	private sealed class _003C_003Ec__DisplayClass63_0
	{
		public string[] args;

		public Func<string, bool> _003C_003E9__2;

		public Func<string, bool> _003C_003E9__3;

		public _003C_003Ec__DisplayClass63_0()
		{
			throw null;
		}

		internal bool _003CProcessCommand_003Eb__0(ConsoleCommand c)
		{
			throw null;
		}

		internal bool _003CProcessCommand_003Eb__2(string s)
		{
			throw null;
		}

		internal bool _003CProcessCommand_003Eb__1(ConsoleCommand c)
		{
			throw null;
		}

		internal bool _003CProcessCommand_003Eb__3(string s)
		{
			throw null;
		}
	}

	private sealed class _003C_003Ec__DisplayClass66_0
	{
		public ConsoleCommand cmd;

		public _003C_003Ec__DisplayClass66_0()
		{
			throw null;
		}

		internal bool _003CRegisterCommand_003Eb__0(ConsoleCommand c)
		{
			throw null;
		}
	}

	[Serializable]
	private sealed class _003C_003Ec
	{
		public static readonly _003C_003Ec _003C_003E9;

		public static Func<ConsoleCommand, string> _003C_003E9__66_1;

		static _003C_003Ec()
		{
			throw null;
		}

		public _003C_003Ec()
		{
			throw null;
		}

		internal string _003CRegisterCommand_003Eb__66_1(ConsoleCommand c)
		{
			throw null;
		}
	}

	private sealed class _003C_003Ec__DisplayClass68_0
	{
		public string cmd;

		public _003C_003Ec__DisplayClass68_0()
		{
			throw null;
		}

		internal bool _003CUnregisterCommandByName_003Eb__0(ConsoleCommand c)
		{
			throw null;
		}
	}

	protected Image _cursor;

	protected Text _consoleText;

	protected bool _singleton;

	private float _blinkRate;

	private bool _useEscapeChar;

	private char _escapeChar;

	private bool _allowInput;

	private bool _isPasswordLine;

	private bool _usePasswordChar;

	private char _passwordChar;

	protected string _text;

	protected float _blinkStartTime;

	protected int _index;

	protected bool _shouldUpdate;

	private static Console _instance;

	protected Event _event;

	protected TextGenerator _textGenerator;

	protected Queue<ReadCallback> _readCallbackQueue;

	protected Queue<ReadlineCallback> _readlineCallbackQueue;

	protected List<ConsoleCommand> _commands;

	public static Console instance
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

	public bool allowInput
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

	public bool isPasswordLine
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

	public bool usePasswordChar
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

	public char passwordChar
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

	public char escapeChar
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

	public bool useEscapeChar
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

	public float blinkRate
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

	protected override void Awake()
	{
		throw null;
	}

	protected override void Start()
	{
		throw null;
	}

	protected virtual void OnEable()
	{
		throw null;
	}

	protected override void OnDisable()
	{
		throw null;
	}

	protected virtual void LateUpdate()
	{
		throw null;
	}

	protected virtual string GetInputLine()
	{
		throw null;
	}

	protected virtual string GetLastLine()
	{
		throw null;
	}

	public void OnUpdateSelected(BaseEventData eventData)
	{
		throw null;
	}

	protected virtual void UpdateTextgen()
	{
		throw null;
	}

	protected virtual void UpdateCursor()
	{
		throw null;
	}

	protected virtual void UpdateSize()
	{
		throw null;
	}

	public virtual void Write(string output)
	{
		throw null;
	}

	public virtual void Write(string output, Color color)
	{
		throw null;
	}

	public virtual void WriteLine(string output)
	{
		throw null;
	}

	public virtual void WriteLine(string output, Color color)
	{
		throw null;
	}

	public virtual void SetTextColor(Color color)
	{
		throw null;
	}

	public virtual void SetBackgroundColor(Color color)
	{
		throw null;
	}

	public virtual void Read(ReadCallback d)
	{
		throw null;
	}

	public virtual void ReadLine(ReadlineCallback d)
	{
		throw null;
	}

	public virtual void ProcessCommand(string cmd)
	{
		throw null;
	}

	public virtual void ClearConsole()
	{
		throw null;
	}

	protected virtual void ClearConsole(string[] args)
	{
		throw null;
	}

	public bool RegisterCommand(ConsoleCommand cmd)
	{
		throw null;
	}

	public bool UnRegisterCommand(ConsoleCommand cmd)
	{
		throw null;
	}

	public bool UnregisterCommandByName(string cmd)
	{
		throw null;
	}

	public void DisplayCommands()
	{
		throw null;
	}

	protected virtual void DisplayCommands(string[] arags)
	{
		throw null;
	}

	protected virtual void InitalizeCommands()
	{
		throw null;
	}

	public Console()
	{
		throw null;
	}
}
