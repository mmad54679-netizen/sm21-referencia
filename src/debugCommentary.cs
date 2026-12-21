using System.Collections.Generic;
using UnityEngine;

public class debugCommentary : MonoBehaviour
{
	public class cCommEdit
	{
		public string name;

		public string[] flagButtons;

		public cEditCommentary[] stringArray;

		public cCommEdit(string name, string[] flagButtons, cEditCommentary[] stringArray)
		{
			throw null;
		}
	}

	public GameObject toggle;

	public int actionIdx;

	public int textIdx;

	private cCommentary commentary;

	private int gCommStringIdx;

	private List<GameObject> toggles;

	public bool copyFlags;

	public cCommEdit[] commEdits;

	private static string[] gCommflagButtonsSave;

	private static string[] gCommflagButtonsGoal;

	private static string[] gCommflagButtonsShot;

	public static string[] gCommflagButtonsMiss;

	private static string[] gCommflagButtonsPass;

	private static string[] gCommflagButtonsFoul;

	private void Start()
	{
		throw null;
	}

	public void setAction(int idx)
	{
		throw null;
	}

	public void setString()
	{
		throw null;
	}

	public void makeToggleArray(string[] names, List<GameObject> lst)
	{
		throw null;
	}

	public void setToggleFlags(int flags, int mask, List<GameObject> lst)
	{
		throw null;
	}

	private GameObject makeToggle(string name, Vector3 pos)
	{
		throw null;
	}

	public void HandleToggleEvent(bool tf)
	{
		throw null;
	}

	public void nextAction()
	{
		throw null;
	}

	public void prevAction()
	{
		throw null;
	}

	public void nextString()
	{
		throw null;
	}

	public void prevString()
	{
		throw null;
	}

	public void saveComm()
	{
		throw null;
	}

	public void makeComm()
	{
		throw null;
	}

	public debugCommentary()
	{
		throw null;
	}

	static debugCommentary()
	{
		throw null;
	}

	private void _003CmakeToggle_003Eb__11_0(bool tf)
	{
		throw null;
	}
}
