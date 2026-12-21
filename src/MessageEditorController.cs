using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Newtonsoft.Json;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

public class MessageEditorController : MonoBehaviour
{
	private sealed class _003C_003Ec__DisplayClass5_0
	{
		public MessageEditorController _003C_003E4__this;

		public Dropdown dropDownMenu;

		public _003C_003Ec__DisplayClass5_0()
		{
			throw null;
		}

		internal void _003COpenSearchPanel_003Eb__0(int _003Cp0_003E)
		{
			throw null;
		}

		internal void _003COpenSearchPanel_003Eb__1()
		{
			throw null;
		}
	}

	private sealed class _003C_003Ec__DisplayClass6_0
	{
		public MessageEditorController _003C_003E4__this;

		public GameObject editorPanel;

		public DisplayTemplate displayTemplate;

		public MessageTemplate template;

		public _003C_003Ec__DisplayClass6_0()
		{
			throw null;
		}

		internal void _003COpenEditorPanel_003Eb__0()
		{
			throw null;
		}

		internal void _003COpenEditorPanel_003Eb__1()
		{
			throw null;
		}

		internal void _003COpenEditorPanel_003Eb__2()
		{
			throw null;
		}

		internal void _003COpenEditorPanel_003Eb__3()
		{
			throw null;
		}

		internal void _003COpenEditorPanel_003Eb__4()
		{
			throw null;
		}
	}

	private sealed class _003C_003Ec__DisplayClass10_0
	{
		public MessageEditorController _003C_003E4__this;

		public GameObject titlePanel;

		public _003C_003Ec__DisplayClass10_0()
		{
			throw null;
		}

		internal void _003CSetupBasicInfoTab_003Eb__0()
		{
			throw null;
		}
	}

	private sealed class _003C_003Ec__DisplayClass11_0
	{
		public MessageEditorController _003C_003E4__this;

		public GameObject optionsPanel;

		public Toggle toggle;

		public UnityAction<bool> _003C_003E9__0;

		public UnityAction<bool> _003C_003E9__1;

		public _003C_003Ec__DisplayClass11_0()
		{
			throw null;
		}

		internal void _003CSetUpStringPanel_003Eb__0(bool _003Cp0_003E)
		{
			throw null;
		}

		internal void _003CSetUpStringPanel_003Eb__1(bool _003Cp0_003E)
		{
			throw null;
		}
	}

	private sealed class _003C_003Ec__DisplayClass15_0
	{
		public MessageEditorController _003C_003E4__this;

		public GameObject responses;

		public Toggle toggle;

		public _003C_003Ec__DisplayClass15_0()
		{
			throw null;
		}

		internal void _003CSetupResponsesTab_003Eb__0(bool _003Cp0_003E)
		{
			throw null;
		}
	}

	private sealed class _003C_003Ec__DisplayClass20_0
	{
		public GameObject infoPanel;

		public _003C_003Ec__DisplayClass20_0()
		{
			throw null;
		}

		internal void _003CSetUpInformationPanel_003Eb__0()
		{
			throw null;
		}
	}

	private static class _003C_003Eo__22
	{
		public static CallSite<Func<CallSite, object, string, object>> _003C_003Ep__0;

		public static CallSite<Func<CallSite, object, int, MessageTemplate, object>> _003C_003Ep__1;

		public static CallSite<Func<CallSite, Type, object, Formatting, object>> _003C_003Ep__2;

		public static CallSite<Func<CallSite, object, string>> _003C_003Ep__3;
	}

	private sealed class _003C_003Ec__DisplayClass25_0
	{
		public MessageEditorController _003C_003E4__this;

		public DisplayTemplate template;

		public _003C_003Ec__DisplayClass25_0()
		{
			throw null;
		}

		internal void _003CSetUpMessageHeader_003Eb__0()
		{
			throw null;
		}
	}

	private string searchKey;

	private int activeTitleIndex;

	private int activeTextIndex;

	private void Start()
	{
		throw null;
	}

	private void Update()
	{
		throw null;
	}

	private void OpenSearchPanel()
	{
		throw null;
	}

	private void OpenEditorPanel(string templateID)
	{
		throw null;
	}

	private void SwitchTab(GameObject editorPanel, int tabIndex = 0, DisplayTemplate template = null)
	{
		throw null;
	}

	private void ActivateDeactivateTab(GameObject tab, bool on = false)
	{
		throw null;
	}

	private void ResetTabs(GameObject editorPanel)
	{
		throw null;
	}

	private void SetupBasicInfoTab(GameObject editorPanel, MessageTemplate template, DisplayTemplate displayTemplate)
	{
		throw null;
	}

	private void SetUpStringPanel(GameObject optionsPanel, List<TextStringDictionary> stringDictionary, int activeStringIndex)
	{
		throw null;
	}

	public void DeselectToggles(GameObject optionsPanel)
	{
		throw null;
	}

	private int SetToggleIndex(GameObject optionsPanel, string panelName)
	{
		throw null;
	}

	private void SetUpStringOptions(GameObject optionPanel, List<string> strings)
	{
		throw null;
	}

	private void SetupResponsesTab(GameObject editorPanel, MessageTemplate template, DisplayTemplate displayTemplate)
	{
		throw null;
	}

	private void SetUpTemplateTypes(GameObject editorPanel, MessageTemplate template)
	{
		throw null;
	}

	private void SetUpResponsePanel(GameObject panel, bool toggleIsOn)
	{
		throw null;
	}

	private DisplayTemplate SetUpTemplateDisplay(MessageTemplate template)
	{
		throw null;
	}

	public void SaveTemplate(MessageTemplate template)
	{
		throw null;
	}

	public void SetUpInformationPanel(GameObject infoPanel)
	{
		throw null;
	}

	public static void SetupMessageTemplateList()
	{
		throw null;
	}

	public void SaveMessageIntoJSON(MessageTemplate template)
	{
		throw null;
	}

	private void PreviewTemplate(DisplayTemplate template)
	{
		throw null;
	}

	private GameObject EnablePreviewScreen(MessageSubType screenType, GameObject MessageContainer)
	{
		throw null;
	}

	private void SetUpMessageHeader(DisplayTemplate template, GameObject headerPanel)
	{
		throw null;
	}

	public MessageEditorController()
	{
		throw null;
	}
}
