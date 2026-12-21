using System;
using UnityEngine;

namespace ChartAndGraph;

[Serializable]
public class ChartDivisionInfo : IInternalSettings
{
	public enum DivisionMessure
	{
		TotalDivisions,
		DataUnits
	}

	protected DivisionMessure messure;

	protected float unitsPerDivision;

	private int total;

	private Material material;

	private MaterialTiling materialTiling;

	private AutoFloat markBackLength;

	private AutoFloat markLength;

	private AutoFloat markDepth;

	private float markThickness;

	private MonoBehaviour textPrefab;

	private string textPrefix;

	private string textSuffix;

	private int fractionDigits;

	private int fontSize;

	private float fontSharpness;

	private float textDepth;

	private float textSeperation;

	private ChartDivisionAligment alignment;

	public int Total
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

	public Material Material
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

	public MaterialTiling MaterialTiling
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

	public AutoFloat MarkBackLength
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

	public AutoFloat MarkLength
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

	public AutoFloat MarkDepth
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

	public float MarkThickness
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

	public MonoBehaviour TextPrefab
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

	public string TextPrefix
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

	public string TextSuffix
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

	public int FractionDigits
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

	public int FontSize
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

	public float FontSharpness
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

	public float TextDepth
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

	public float TextSeperation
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

	public ChartDivisionAligment Alignment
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

	public void ValidateProperites()
	{
		throw null;
	}

	protected virtual float ValidateTotal(float total)
	{
		throw null;
	}

	protected virtual void RaiseOnChanged()
	{
		throw null;
	}

	public ChartDivisionInfo()
	{
		throw null;
	}
}
