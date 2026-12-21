using UnityEngine;
using UnityEngine.UI;

public class MoneyValueEditor : MonoBehaviour
{
	private enum ValueInputFields
	{
		Millions,
		Thousands,
		Hundreds,
		None
	}

	private sealed class _003C_003Ec__DisplayClass25_0
	{
		public int num;

		public MoneyValueEditor _003C_003E4__this;

		public _003C_003Ec__DisplayClass25_0()
		{
			throw null;
		}

		internal void _003CInit_003Eb__3()
		{
			throw null;
		}

		internal void _003CInit_003Eb__4()
		{
			throw null;
		}
	}

	private Color showInputField;

	private Color hideInputField;

	private ValueInputFields focusedInputField;

	private InputField millionsInput;

	private InputField thousandsInput;

	private InputField hundredsInput;

	private GameObject hundredMillions;

	private GameObject tensMillions;

	private GameObject millions;

	private GameObject hundredThousands;

	private GameObject tensThousands;

	private GameObject thousands;

	private GameObject hundreds;

	private GameObject tens;

	private GameObject ones;

	private GameObject[] wheels;

	private OnAmountChanged _003CCallback_003Ek__BackingField;

	private double totalValue;

	private int millionsVal;

	private double maxAmount;

	public OnAmountChanged Callback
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

	private void Update()
	{
		throw null;
	}

	public void Init()
	{
		throw null;
	}

	public void SetValue(double transferOffer, double clubBalance)
	{
		throw null;
	}

	public double GetNewValue()
	{
		throw null;
	}

	private void SetMillions(InputField input)
	{
		throw null;
	}

	private void IncMillions()
	{
		throw null;
	}

	private void DecMillions()
	{
		throw null;
	}

	private void UpdateMillions()
	{
		throw null;
	}

	private void SetThousands(InputField input)
	{
		throw null;
	}

	private void SetHundreds(InputField input)
	{
		throw null;
	}

	private void IncWheel(int index)
	{
		throw null;
	}

	private void DecWheel(int index)
	{
		throw null;
	}

	private void SetTextColour()
	{
		throw null;
	}

	private void UpdateValue()
	{
		throw null;
	}

	public MoneyValueEditor()
	{
		throw null;
	}

	private void _003CInit_003Eb__25_0(string _003Cp0_003E)
	{
		throw null;
	}

	private void _003CInit_003Eb__25_1(string _003Cp0_003E)
	{
		throw null;
	}

	private void _003CInit_003Eb__25_2(string _003Cp0_003E)
	{
		throw null;
	}
}
