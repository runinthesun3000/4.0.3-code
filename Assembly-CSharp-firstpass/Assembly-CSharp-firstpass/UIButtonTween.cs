using System;
using AnimationOrTween;
using EB;
using UnityEngine;

// Token: 0x0200020D RID: 525
[AddComponentMenu("NGUI/Interaction/Button Tween")]
public class UIButtonTween : MonoBehaviour
{
	// Token: 0x06000F4D RID: 3917 RVA: 0x00040A58 File Offset: 0x0003EC58
	private void Start()
	{
		this.mStarted = true;
		if (this.tweenTarget == null)
		{
			this.tweenTarget = base.gameObject;
		}
	}

	// Token: 0x06000F4E RID: 3918 RVA: 0x00040A8C File Offset: 0x0003EC8C
	private void OnEnable()
	{
		if (this.mStarted && this.mHighlighted)
		{
			this.OnHover(UICamera.IsHighlighted(base.gameObject));
		}
	}

	// Token: 0x06000F4F RID: 3919 RVA: 0x00040AB8 File Offset: 0x0003ECB8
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

	// Token: 0x06000F50 RID: 3920 RVA: 0x00040B10 File Offset: 0x0003ED10
	private void OnPress(bool isPressed)
	{
		if (base.enabled && (this.trigger == Trigger.OnPress || (this.trigger == Trigger.OnPressTrue && isPressed) || (this.trigger == Trigger.OnPressFalse && !isPressed)))
		{
			this.Play(isPressed);
		}
	}

	// Token: 0x06000F51 RID: 3921 RVA: 0x00040B60 File Offset: 0x0003ED60
	private void OnClick()
	{
		if (base.enabled && this.trigger == Trigger.OnClick)
		{
			this.Play(true);
		}
	}

	// Token: 0x06000F52 RID: 3922 RVA: 0x00040B80 File Offset: 0x0003ED80
	private void OnDoubleClick()
	{
		if (base.enabled && this.trigger == Trigger.OnDoubleClick)
		{
			this.Play(true);
		}
	}

	// Token: 0x06000F53 RID: 3923 RVA: 0x00040BA4 File Offset: 0x0003EDA4
	private void OnSelect(bool isSelected)
	{
		if (base.enabled && (this.trigger == Trigger.OnSelect || (this.trigger == Trigger.OnSelectTrue && isSelected) || (this.trigger == Trigger.OnSelectFalse && !isSelected)))
		{
			this.Play(true);
		}
	}

	// Token: 0x06000F54 RID: 3924 RVA: 0x00040BF8 File Offset: 0x0003EDF8
	private void OnActivate(bool isActive)
	{
		if (base.enabled && (this.trigger == Trigger.OnActivate || (this.trigger == Trigger.OnActivateTrue && isActive) || (this.trigger == Trigger.OnActivateFalse && !isActive)))
		{
			this.Play(isActive);
		}
	}

	// Token: 0x06000F55 RID: 3925 RVA: 0x00040C48 File Offset: 0x0003EE48
	private void Update()
	{
		if (this.disableWhenFinished != DisableCondition.DoNotDisable && this.mTweens != null)
		{
			bool flag = true;
			bool flag2 = true;
			int i = 0;
			int num = this.mTweens.Length;
			while (i < num)
			{
				UITweener uitweener = this.mTweens[i];
				if (uitweener.enabled)
				{
					flag = false;
					break;
				}
				if (uitweener.direction != (Direction)this.disableWhenFinished)
				{
					flag2 = false;
				}
				i++;
			}
			if (flag)
			{
				if (flag2)
				{
					NGUITools.SetActive(this.tweenTarget, false);
				}
				this.mTweens = null;
			}
		}
	}

	// Token: 0x06000F56 RID: 3926 RVA: 0x00040CDC File Offset: 0x0003EEDC
	public void Play(bool forward)
	{
		GameObject gameObject = ((!(this.tweenTarget == null)) ? this.tweenTarget : base.gameObject);
		if (!NGUITools.GetActive(gameObject))
		{
			if (this.ifDisabledOnPlay != EnableCondition.EnableThenPlay)
			{
				return;
			}
			NGUITools.SetActive(gameObject, true);
		}
		this.mTweens = ((!this.includeChildren) ? gameObject.GetComponents<UITweener>() : gameObject.GetComponentsInChildren<UITweener>());
		if (this.mTweens.Length == 0)
		{
			if (this.disableWhenFinished != DisableCondition.DoNotDisable)
			{
				NGUITools.SetActive(this.tweenTarget, false);
			}
		}
		else
		{
			bool flag = false;
			if (this.playDirection == Direction.Reverse)
			{
				forward = !forward;
			}
			int i = 0;
			int num = this.mTweens.Length;
			while (i < num)
			{
				UITweener uitweener = this.mTweens[i];
				if (uitweener.tweenGroup == this.tweenGroup)
				{
					if (!flag && !NGUITools.GetActive(gameObject))
					{
						flag = true;
						NGUITools.SetActive(gameObject, true);
					}
					if (this.playDirection == Direction.Toggle)
					{
						uitweener.Toggle();
					}
					else
					{
						uitweener.Play(forward);
					}
					if (this.resetOnPlay)
					{
						uitweener.Reset();
					}
					uitweener.onFinished = this.onFinished;
					if (this.eventReceiver != null && !string.IsNullOrEmpty(this.callWhenFinished))
					{
						uitweener.eventReceiver = this.eventReceiver;
						uitweener.callWhenFinished = this.callWhenFinished;
					}
				}
				i++;
			}
		}
	}

	// Token: 0x040008DB RID: 2267
	public GameObject tweenTarget;

	// Token: 0x040008DC RID: 2268
	public int tweenGroup;

	// Token: 0x040008DD RID: 2269
	public Trigger trigger;

	// Token: 0x040008DE RID: 2270
	public Direction playDirection = Direction.Forward;

	// Token: 0x040008DF RID: 2271
	public bool resetOnPlay;

	// Token: 0x040008E0 RID: 2272
	public EnableCondition ifDisabledOnPlay;

	// Token: 0x040008E1 RID: 2273
	public DisableCondition disableWhenFinished;

	// Token: 0x040008E2 RID: 2274
	public bool includeChildren;

	// Token: 0x040008E3 RID: 2275
	public GameObject eventReceiver;

	// Token: 0x040008E4 RID: 2276
	public string callWhenFinished;

	// Token: 0x040008E5 RID: 2277
	public global::EB.Action<UITweener> onFinished;

	// Token: 0x040008E6 RID: 2278
	private UITweener[] mTweens;

	// Token: 0x040008E7 RID: 2279
	private bool mStarted;

	// Token: 0x040008E8 RID: 2280
	private bool mHighlighted;
}
