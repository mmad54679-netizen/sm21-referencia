using System;
using ChartAndGraph;
using UnityEngine;

[Serializable]
public abstract class ItemLabelsBase : ChartSettingItemBase, ISerializationCallbackReceiver
{
	private MonoBehaviour textPrefab;

	private TextFormatting textFormat;

	private int fontSize;

	private float fontSharpness;

	private float seperation;

	private ChartOrientedSize location;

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

	public TextFormatting TextFormat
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

	public float Seperation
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

	public ChartOrientedSize Location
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

	public ItemLabelsBase()
	{
		throw null;
	}

	private void AddChildObjects()
	{
		throw null;
	}

	public virtual void ValidateProperties()
	{
		throw null;
	}

	void ISerializationCallbackReceiver.OnBeforeSerialize()
	{
		throw null;
	}

	void ISerializationCallbackReceiver.OnAfterDeserialize()
	{
		throw null;
	}
}
