using System;
using System.Text;

namespace ChartAndGraph;

[Serializable]
public class TextFormatting : IInternalSettings
{
	private string prefix;

	private string suffix;

	public string Suffix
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

	public string Prefix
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

	private event EventHandler OnDataUpdate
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

	private event EventHandler OnDataChanged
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

	event EventHandler IInternalSettings.InternalOnDataUpdate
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

	event EventHandler IInternalSettings.InternalOnDataChanged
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

	protected virtual void RaiseOnChanged()
	{
		throw null;
	}

	protected virtual void RaiseOnUpdate()
	{
		throw null;
	}

	private string FormatKeywords(string str, string category, string group)
	{
		throw null;
	}

	private void FormatKeywords(StringBuilder builder, string category, string group)
	{
		throw null;
	}

	private string ValidString(string str)
	{
		throw null;
	}

	public void Format(StringBuilder builder, string data, string category, string group)
	{
		throw null;
	}

	public string Format(string data, string category, string group)
	{
		throw null;
	}

	public TextFormatting()
	{
		throw null;
	}
}
