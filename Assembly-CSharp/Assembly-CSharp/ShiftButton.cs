using System;
using System.Collections;
using EB.Sequence;
using UnityEngine;

// Token: 0x020001AE RID: 430
public class ShiftButton : MonoBehaviour
{
	// Token: 0x06000A64 RID: 2660 RVA: 0x00040EF0 File Offset: 0x0003F0F0
	private void OnDrag(Vector2 delta)
	{
		if (!this.isAnimating && this._canShift)
		{
			this._totalDelta += delta.y;
		}
	}

	// Token: 0x06000A65 RID: 2661 RVA: 0x00040F28 File Offset: 0x0003F128
	private void OnPress(bool pressed)
	{
		if (!pressed)
		{
			this._canShift = true;
		}
	}

	// Token: 0x06000A66 RID: 2662 RVA: 0x00040F38 File Offset: 0x0003F138
	private void Update()
	{
		if (this.ViewTarget != null)
		{
			if (this._totalDelta != 0f && !this.isAnimating)
			{
				float num = Mathf.Clamp(this._totalDelta, -1f * Mathf.Abs(this.maxDeflection), Mathf.Abs(this.maxDeflection));
				this.ViewTarget.transform.localPosition = new Vector3(0f, 1.5f * num, 0f);
			}
			if (this._totalDelta > this.shiftThreshold || FastGamepad.Instance.ShiftUpPressed())
			{
				this.DoShiftUp();
			}
			else if (this._totalDelta < -1f * this.shiftThreshold || FastGamepad.Instance.ShiftDownPressed())
			{
				this.DoShiftDown();
			}
		}
	}

	// Token: 0x06000A67 RID: 2663 RVA: 0x00041018 File Offset: 0x0003F218
	private void ShiftUpClicked()
	{
	}

	// Token: 0x06000A68 RID: 2664 RVA: 0x0004101C File Offset: 0x0003F21C
	private void ShiftDownClicked()
	{
	}

	// Token: 0x06000A69 RID: 2665 RVA: 0x00041020 File Offset: 0x0003F220
	private void DoShiftUp()
	{
		EB.Sequence.Component.Activate(base.gameObject, "OnShiftUpTouched", typeof(SequenceEvent_GameEvent));
		this.ControllerTarget.SendMessage("OnShiftUpTouched");
		base.StartCoroutine(this.animate(true, false));
		this._totalDelta = 0f;
		this._canShift = false;
	}

	// Token: 0x06000A6A RID: 2666 RVA: 0x00041078 File Offset: 0x0003F278
	private void DoShiftDown()
	{
		this.ControllerTarget.SendMessage("OnShiftDownTouched");
		base.StartCoroutine(this.animate(false, true));
		this._totalDelta = 0f;
		this._canShift = false;
	}

	// Token: 0x06000A6B RID: 2667 RVA: 0x000410AC File Offset: 0x0003F2AC
	private IEnumerator animate(bool shiftUp, bool shiftDown)
	{
		while (this.isAnimating)
		{
			yield return 1;
		}
		this.isAnimating = true;
		if (shiftUp)
		{
			AnimatePosition.Do(this.ViewTarget, EZAnimation.ANIM_MODE.FromTo, this.ViewTarget.transform.localPosition, new Vector3(0f, this.shiftAnimationRange, 0f), new EZAnimation.Interpolator(EZAnimation.linear), this.shiftAnimationDuration, this.releaseDelay, null, null);
			yield return new WaitForSeconds(this.shiftAnimationDuration);
		}
		else if (shiftDown)
		{
			AnimatePosition.Do(this.ViewTarget, EZAnimation.ANIM_MODE.FromTo, this.ViewTarget.transform.localPosition, new Vector3(0f, -this.shiftAnimationRange, 0f), new EZAnimation.Interpolator(EZAnimation.linear), this.shiftAnimationDuration, this.releaseDelay, null, null);
			yield return new WaitForSeconds(this.shiftAnimationDuration);
		}
		AnimatePosition.Do(this.ViewTarget, EZAnimation.ANIM_MODE.FromTo, this.ViewTarget.transform.localPosition, Vector3.zero, new EZAnimation.Interpolator(EZAnimation.linear), this.releaseDuration, this.releaseDelay, null, null);
		yield return new WaitForSeconds(this.releaseDuration);
		this.isAnimating = false;
		this._canShift = true;
		yield break;
	}

	// Token: 0x04000A5C RID: 2652
	public GameObject ControllerTarget;

	// Token: 0x04000A5D RID: 2653
	public GameObject ViewTarget;

	// Token: 0x04000A5E RID: 2654
	public GameObject ShiftIcon;

	// Token: 0x04000A5F RID: 2655
	public float shiftThreshold = 25f;

	// Token: 0x04000A60 RID: 2656
	public float releaseDuration = 0.25f;

	// Token: 0x04000A61 RID: 2657
	public float releaseDelay;

	// Token: 0x04000A62 RID: 2658
	public float maxDeflection = 25f;

	// Token: 0x04000A63 RID: 2659
	public float shiftAnimationRange = 32f;

	// Token: 0x04000A64 RID: 2660
	public float shiftAnimationDuration = 0.1f;

	// Token: 0x04000A65 RID: 2661
	private bool _isPressed;

	// Token: 0x04000A66 RID: 2662
	private float _totalDelta;

	// Token: 0x04000A67 RID: 2663
	private bool _canShift = true;

	// Token: 0x04000A68 RID: 2664
	private bool isAnimating;
}
