using System;
using System.Collections;
using EB;
using UnityEngine;

// Token: 0x02000304 RID: 772
[RequireComponent(typeof(TweenColor))]
public class AnimateGlow : MonoBehaviour
{
	// Token: 0x06001768 RID: 5992 RVA: 0x000A0DCC File Offset: 0x0009EFCC
	private void Start()
	{
		this.sprite = Util.FindComponent<UISlicedSprite>(base.gameObject);
		this.sprite.color = new Color(this.sprite.color.r, this.sprite.color.g, this.sprite.color.b, 0f);
		this.origPos = base.transform.localPosition;
		this.PositionToMove = new Vector3(this.origPos.x + this._distanceToTravel, this.origPos.y, this.origPos.z);
		this.Tweencolor = Util.FindComponent<TweenColor>(base.gameObject);
		this.Tweencolor.enabled = false;
		base.StartCoroutine(this.AnimateButton());
	}

	// Token: 0x06001769 RID: 5993 RVA: 0x000A0EA8 File Offset: 0x0009F0A8
	private IEnumerator AnimateButton()
	{
		for (;;)
		{
			this.PositionToMove = new Vector3(this.origPos.x + this._distanceToTravel, this.origPos.y, this.origPos.z);
			this.Tweencolor.duration = this.FadeDuration;
			if (this.origPos != base.transform.localPosition)
			{
				yield return new WaitForSeconds(this.FadeDuration);
				this.Tweencolor.Play(false);
				yield return new WaitForSeconds(1f);
				base.transform.localPosition = this.origPos;
			}
			else if (this.origPos == base.transform.localPosition)
			{
				yield return new WaitForSeconds(this.CycleTime);
				if (!this.Tweencolor.enabled)
				{
					this.Tweencolor.enabled = true;
				}
				this.Tweencolor.Play(true);
				AnimatePosition.Do(base.gameObject, EZAnimation.ANIM_MODE.FromTo, this.PositionToMove, new EZAnimation.Interpolator(EZAnimation.sinusInOut), this.GlowSpeed, 0f, null, null);
			}
			yield return null;
		}
		yield break;
	}

	// Token: 0x040017DC RID: 6108
	public float _distanceToTravel;

	// Token: 0x040017DD RID: 6109
	private Vector3 origPos;

	// Token: 0x040017DE RID: 6110
	private TweenColor Tweencolor;

	// Token: 0x040017DF RID: 6111
	private Vector3 PositionToMove;

	// Token: 0x040017E0 RID: 6112
	public float CycleTime = 10f;

	// Token: 0x040017E1 RID: 6113
	public float GlowSpeed = 0.5f;

	// Token: 0x040017E2 RID: 6114
	public float FadeDuration = 0.5f;

	// Token: 0x040017E3 RID: 6115
	private UISlicedSprite sprite;
}
