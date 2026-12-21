using System.Text.RegularExpressions;
using UnityEngine;
using UnityEngine.UI;

namespace UTNotifications;

public class ValidatedInputField : MonoBehaviour
{
	public string RequiredPattern;

	private Regex regex;

	private InputField inputField;

	private GameObject incorrect;

	public string text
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

	public bool IsValid()
	{
		throw null;
	}

	private void Awake()
	{
		throw null;
	}

	private void Start()
	{
		throw null;
	}

	private void OnValueChanged(string value)
	{
		throw null;
	}

	public ValidatedInputField()
	{
		throw null;
	}
}
