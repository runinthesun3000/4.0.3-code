using System;
using AnimationOrTween;
using UnityEngine;

// Token: 0x02000208 RID: 520
[AddComponentMenu("NGUI/Interaction/Button Play Animation")]
public class UIButtonPlayAnimation : MonoBehaviour
{
	// Token: 0x06000F31 RID: 3889 RVA: 0x000402A0 File Offset: 0x0003E4A0
	private void Start()
	{
		this.mStarted = true;
	}

	// Token: 0x06000F32 RID: 3890 RVA: 0x000402AC File Offset: 0x0003E4AC
	private void OnEnable()
	{
		if (this.mStarted && this.mHighlighted)
		{
			this.OnHover(UICamera.IsHighlighted(base.gameObject));
		}
	}

	// Token: 0x06000F33 RID: 3891 RVA: 0x000402D8 File Offset: 0x0003E4D8
	private void OnHover(bool isOver)
	{
		if (base.enabled)
		{
			if (this.trigger == Trigger.OnHover || (this.trigger == Trigger.OnHoverTrue && isOver) || (this.trigger == Trigger.OnHoverFalse && !isOver))
			{
				this.Play(isOver);
			}
			this.mHighlighted = isOver;
		}
	}

	// Token: 0x06000F34 RID: 3892 RVA: 0x00040330 File Offset: 0x0003E530
	private void OnPress(bool isPressed)
	{
		if (base.enabled && (this.trigger == Trigger.OnPress || (this.trigger == Trigger.OnPressTrue && isPressed) || (this.trigger == Trigger.OnPressFalse && !isPressed)))
		{
			this.Play(isPressed);
		}
	}

	// Token: 0x06000F35 RID: 3893 RVA: 0x00040380 File Offset: 0x0003E580
	private void OnClick()
	{
		if (base.enabled && this.trigger == Trigger.OnClick)
		{
			this.Play(true);
		}
	}

	// Token: 0x06000F36 RID: 3894 RVA: 0x000403A0 File Offset: 0x0003E5A0
	private void OnDoubleClick()
	{
		if (base.enabled && this.trigger == Trigger.OnDoubleClick)
		{
			this.Play(true);
		}
	}

	// Token: 0x06000F37 RID: 3895 RVA: 0x000403C4 File Offset: 0x0003E5C4
	private void OnSelect(bool isSelected)
	{
		if (base.enabled && (this.trigger == Trigger.OnSelect || (this.trigger == Trigger.OnSelectTrue && isSelected) || (this.trigger == Trigger.OnSelectFalse && !isSelected)))
		{
			this.Play(true);
		}
	}

	// Token: 0x06000F38 RID: 3896 RVA: 0x00040418 File Offset: 0x0003E618
	private void OnActivate(bool isActive)
	{
		if (base.enabled && (this.trigger == Trigger.OnActivate || (this.trigger == Trigger.OnActivateTrue && isActive) || (this.trigger == Trigger.OnActivateFalse && !isActive)))
		{
			this.Play(isActive);
		}
	}

	// Token: 0x06000F39 RID: 3897 RVA: 0x00040468 File Offset: 0x0003E668
	private void Play(bool forward)
	{
		if (this.target == null)
		{
			this.target = base.GetComponentInChildren<Animation>();
		}
		if (this.target != null)
		{
			if (this.clearSelection && UICamera.selectedObject == base.gameObject)
			{
				UICamera.selectedObject = null;
			}
			int num = (int)(-(int)this.playDirection);
			Direction direction = (Direction)((!forward) ? num : ((int)this.playDirection));
			ActiveAnimation activeAnimation = ActiveAnimation.Play(this.target, this.clipName, direction, this.ifDisabledOnPlay, this.disableWhenFinished);
			if (activeAnimation == null)
			{
				return;
			}
			if (this.resetOnPlay)
			{
				activeAnimation.Reset();
			}
			activeAnimation.onFinished = this.onFinished;
			if (this.eventReceiver != null && !string.IsNullOrEmpty(this.callWhenFinished))
			{
				activeAnimation.eventReceiver = this.eventReceiver;
				activeAnimation.callWhenFinished = this.callWhenFinished;
			}
			else
			{
				activeAnimation.eventReceiver = null;
			}
		}
	}

	// Token: 0x040008B6 RID: 2230
	public Animation target;

	// Token: 0x040008B7 RID: 2231
	public string clipName;

	// Token: 0x040008B8 RID: 2232
	public Trigger trigger;

	// Token: 0x040008B9 RID: 2233
	public Direction playDirection = Direction.Forward;

	// Token: 0x040008BA RID: 2234
	public bool resetOnPlay;

	// Token: 0x040008BB RID: 2235
	public bool clearSelection;

	// Token: 0x040008BC RID: 2236
	public EnableCondition ifDisabledOnPlay;

	// Token: 0x040008BD RID: 2237
	public DisableCondition disableWhenFinished;

	// Token: 0x040008BE RID: 2238
	public GameObject eventReceiver;

	// Token: 0x040008BF RID: 2239
	public string callWhenFinished;

	// Token: 0x040008C0 RID: 2240
	public ActiveAnimation.OnFinished onFinished;

	// Token: 0x040008C1 RID: 2241
	private bool mStarted;

	// Token: 0x040008C2 RID: 2242
	private bool mHighlighted;
}
