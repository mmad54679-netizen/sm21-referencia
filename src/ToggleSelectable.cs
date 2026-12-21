using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class ToggleSelectable : Selectable
{
	private bool _isToggled;

	private ColorBlock _toggledColors;

	private SpriteState _toggledSpriteState;

	private AnimationTriggers _toggledAnimationTriggers;

	public bool isToggled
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

	public ColorBlock toggledColors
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

	public SpriteState toggledSpriteState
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

	public AnimationTriggers toggledAnimationTriggers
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

	protected override void DoStateTransition(SelectionState state, bool instant)
	{
		throw null;
	}

	private void StartColorTween(Color targetColor, bool instant)
	{
		throw null;
	}

	private void DoSpriteSwap(Sprite newSprite)
	{
		throw null;
	}

	private void TriggerAnimation(string triggername)
	{
		throw null;
	}

	public override void OnPointerDown(PointerEventData eventData)
	{
		throw null;
	}

	public override void OnPointerUp(PointerEventData eventData)
	{
		throw null;
	}

	public override void OnPointerEnter(PointerEventData eventData)
	{
		throw null;
	}

	public override void OnPointerExit(PointerEventData eventData)
	{
		throw null;
	}

	public override void OnSelect(BaseEventData eventData)
	{
		throw null;
	}

	public override void OnDeselect(BaseEventData eventData)
	{
		throw null;
	}

	public ToggleSelectable()
	{
		throw null;
	}
}
