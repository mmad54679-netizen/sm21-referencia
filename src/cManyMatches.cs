using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class cManyMatches
{
	private enum mm
	{
		SKILL,
		FORMATIONS,
		ATTACKINGSTYLE,
		COUNTERATTACK,
		MENBEHINDBALL,
		WIDTH,
		MENTALITY,
		PASSINGSTYLE,
		PLAYOFFSIDE,
		PRESSING,
		TACKLINGSTYLE,
		TEMPO,
		TIGHTMARKING,
		USEPLAYMAKER,
		USETARGETMAN,
		ATTFORWARDS,
		ATTMIDFIELD,
		ATTWINGERS,
		BACKLINE,
		CREATIVITY
	}

	public class cUseAttr
	{
		public int step;

		public int defaultAttr;

		public int length;

		public bool[] use;

		public cUseAttr(int length, int defaultAttr, bool[] useFlags = null)
		{
			throw null;
		}
	}

	public class cDebugInfo
	{
		public int[] goals;

		public int[] shot;

		public int[] shotot;

		public int[] shotBlocked;

		public int[] yellows;

		public int[] reds;

		public int[] injuries;

		public int[] ownGoals;

		public int[] pens;

		public int[] pensOT;

		public int[] corners;

		public int[] shootout;

		public cDebugInfo()
		{
			throw null;
		}
	}

	public class cDebugStats
	{
		public int played;

		public cDebugStats()
		{
			throw null;
		}
	}

	private sealed class _003C_003Ec__DisplayClass63_0
	{
		public Action methodToRun;

		public _003C_003Ec__DisplayClass63_0()
		{
			throw null;
		}

		internal void _003CEditableButton_003Eb__0()
		{
			throw null;
		}
	}

	public bool running;

	public string filePath;

	public string summaryFilePath;

	public bool started;

	public int HOME;

	public int AWAY;

	public int currentBatchIdx;

	public int matchCount;

	public List<cManyMatchesBatch> batches;

	public byte[] attackingStyles;

	private mmForm[] formations;

	public Transform debugScrollArea;

	public Transform debugVarsArea;

	private int oldHomeAway;

	private string titleStr;

	private string statStr;

	private bool dodgedFirstMatch;

	private float numberOfMatchesPow;

	private cUseAttr[] homeAttrs;

	private cUseAttr[] awayAttrs;

	private cUseAttr[] attrs;

	public List<int[]> testAttrPlayers;

	public GameObject manyMatchesObj;

	public bool visible;

	private int numElements;

	private bool generatedSettings;

	private GameObject debugSliderRow;

	private GameObject debugBoolRow;

	private GameObject debugDividerRow;

	private GameObject debugPrintRow;

	private GameObject debugPrintMultiline;

	private GameObject debugDropdownRow;

	private GameObject debugButtonRow;

	private Dictionary<int, Toggle> toggles;

	private Dictionary<int, Dropdown> dropdowns;

	public Dictionary<int, Slider> sliders;

	private Dictionary<int, Text> vars;

	public int edatHomeAway;

	private string[] edatTitles;

	private string[][] edatNames;

	private int[] debugThrows;

	private int[] debugCatches;

	private int[] debugSaves;

	private int[] debugPost;

	private int[] debugCepts;

	private int[] debugFouls;

	private int[] debugOffsides;

	private float[][] debugForm;

	private float debugDeadball;

	public cDebugInfo debugInfo;

	public cDebugStats debugStats;

	public bool Running
	{
		get
		{
			throw null;
		}
	}

	public cInstructions Instructions(int homeAway)
	{
		throw null;
	}

	public void updateGUI()
	{
		throw null;
	}

	public void matchEnd()
	{
		throw null;
	}

	public void nextMatch()
	{
		throw null;
	}

	public bool iterate()
	{
		throw null;
	}

	public void initBatch(int homeAway = 0)
	{
		throw null;
	}

	public void stepThroughAttributes(int homeAway = 0, int idx = -1)
	{
		throw null;
	}

	private int findFlag(bool[] flags)
	{
		throw null;
	}

	private int countFlags(bool[] arr)
	{
		throw null;
	}

	public bool stepAttr(int homeAway, int idx)
	{
		throw null;
	}

	public void setAttr(int homeAway, int idx)
	{
		throw null;
	}

	public int getSkillsIdx(int teamIdx, int teamPos)
	{
		throw null;
	}

	public string genBatchTitleString()
	{
		throw null;
	}

	public string getFormStr(int formation)
	{
		throw null;
	}

	public void showManyMatches()
	{
		throw null;
	}

	private void WatchVar(string varName, string var)
	{
		throw null;
	}

	private void WatchVarMultiline(string varName, string var)
	{
		throw null;
	}

	private Toggle EditableBool(string varName, ref bool varUsed)
	{
		throw null;
	}

	private Toggle EditableArrayElement(string varName, ref bool varUsed, bool newArray)
	{
		throw null;
	}

	private Dropdown EditableDropdown(string varName, string[] dropdownOptions, ref int valueUpdated)
	{
		throw null;
	}

	private void EditableTitle(string text)
	{
		throw null;
	}

	private Button EditableButton(string buttonText, Action methodToRun)
	{
		throw null;
	}

	public Slider EditableSlider(string varName, ref float varUsed, float minVal, float maxVal)
	{
		throw null;
	}

	public void UpdateRuntimeVars()
	{
		throw null;
	}

	public void updateDebugStats()
	{
		throw null;
	}

	public void resetDebugStats()
	{
		throw null;
	}

	public string debugHomeAwayStr(string label, int[] info)
	{
		throw null;
	}

	public string debugHomeAwayStrRatio(string label, int[] info0, int[] info1)
	{
		throw null;
	}

	public string saveDebugStats()
	{
		throw null;
	}

	public cManyMatches()
	{
		throw null;
	}

	private void _003CUpdateRuntimeVars_003Eb__65_0()
	{
		throw null;
	}
}
