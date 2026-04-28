using System;
using System.Collections;
using EB;
using UnityEngine;

// Token: 0x020002B2 RID: 690
public class StreakCircle : MonoBehaviour
{
	// Token: 0x060013BD RID: 5053 RVA: 0x0007DFF4 File Offset: 0x0007C1F4
	public void Init(StreakCircle.State state, Color col, bool showGlow)
	{
		GameObject objectExactMatch = Util.GetObjectExactMatch(base.gameObject, "arrow");
		if (objectExactMatch != null)
		{
			NGUITools.SetActive(objectExactMatch, state == StreakCircle.State.Loss);
		}
		GameObject objectExactMatch2 = Util.GetObjectExactMatch(base.gameObject, "flag_lost");
		if (objectExactMatch2 != null)
		{
			NGUITools.SetActive(objectExactMatch2, state == StreakCircle.State.Loss);
		}
		GameObject objectExactMatch3 = Util.GetObjectExactMatch(base.gameObject, "flag_won");
		if (objectExactMatch3 != null)
		{
			NGUITools.SetActive(objectExactMatch3, state == StreakCircle.State.Win);
		}
		GameObject objectExactMatch4 = Util.GetObjectExactMatch(base.gameObject, "Glows");
		if (objectExactMatch4 != null)
		{
			NGUITools.SetActive(objectExactMatch4, showGlow);
		}
		GameObject objectExactMatch5 = Util.GetObjectExactMatch(base.gameObject, "front");
		if (objectExactMatch5 != null)
		{
			UIUtils.SetWidgetColor(objectExactMatch5, col);
		}
		foreach (UISprite uisprite in this._radarCircles)
		{
			if (uisprite != null)
			{
				float alpha = uisprite.alpha;
				uisprite.color = col;
				uisprite.alpha = alpha;
			}
		}
		this.initialScale = new float[this._radarCircles.Length];
		for (int j = 0; j < this._radarCircles.Length; j++)
		{
			if (this._radarCircles[j] != null)
			{
				this.initialScale[j] = this._radarCircles[j].transform.localScale.x;
				this._radarCircles[j].transform.localScale = new Vector3(0f, 0f, 1f);
			}
		}
		this.ShowPersonalBest(false, col);
		if (showGlow)
		{
			base.StartCoroutine("UpdateOuterPulse");
			base.StartCoroutine("UpdateInnerPulse");
		}
	}

	// Token: 0x060013BE RID: 5054 RVA: 0x0007E1C8 File Offset: 0x0007C3C8
	public void ShowPersonalBest(bool show, Color col)
	{
		GameObject objectExactMatch = Util.GetObjectExactMatch(base.gameObject, "best");
		if (objectExactMatch != null)
		{
			NGUITools.SetActive(objectExactMatch, show);
			if (show)
			{
				GameObject objectExactMatch2 = Util.GetObjectExactMatch(base.gameObject, "front");
				UIUtils.SetWidgetColor(objectExactMatch2, col);
				GameObject objectExactMatch3 = Util.GetObjectExactMatch(objectExactMatch, "back");
				UIUtils.SetWidgetColor(objectExactMatch3, col);
			}
		}
	}

	// Token: 0x060013BF RID: 5055 RVA: 0x0007E22C File Offset: 0x0007C42C
	private void UpdatePulse(ref float timer, UISprite pulseSprite, float initialScale)
	{
		timer += global::UnityEngine.Time.fixedDeltaTime;
		float num = timer % this._pulseTime;
		timer %= this._pulseTime + this._pulseDelay;
		if (pulseSprite != null)
		{
			if (timer / this._pulseTime > 1f)
			{
				pulseSprite.transform.localScale = new Vector3(0f, 0f, 1f);
			}
			else
			{
				pulseSprite.color = new Color(pulseSprite.color.r, pulseSprite.color.g, pulseSprite.color.b, 1f - num);
				float num2 = initialScale * num;
				pulseSprite.transform.localScale = new Vector3(num2, num2, 1f);
			}
		}
	}

	// Token: 0x060013C0 RID: 5056 RVA: 0x0007E2FC File Offset: 0x0007C4FC
	private IEnumerator UpdateOuterPulse()
	{
		yield return new WaitForSeconds(this._pulseDelay);
		if (this._radarCircles.Length <= 1 || !(this._radarCircles[1] != null))
		{
			yield break;
		}
		for (;;)
		{
			this.UpdatePulse(ref this._timer1, this._radarCircles[1], this.initialScale[1]);
			yield return new WaitForFixedUpdate();
		}
	}

	// Token: 0x060013C1 RID: 5057 RVA: 0x0007E318 File Offset: 0x0007C518
	private IEnumerator UpdateInnerPulse()
	{
		if (this._radarCircles.Length <= 0 || !(this._radarCircles[0] != null))
		{
			yield break;
		}
		for (;;)
		{
			this.UpdatePulse(ref this._timer0, this._radarCircles[0], this.initialScale[0]);
			yield return new WaitForFixedUpdate();
		}
	}

	// Token: 0x040013A2 RID: 5026
	public UISprite[] _radarCircles;

	// Token: 0x040013A3 RID: 5027
	public float _pulseTime = 2f;

	// Token: 0x040013A4 RID: 5028
	public float _pulseDelay = 0.25f;

	// Token: 0x040013A5 RID: 5029
	private float _timer0;

	// Token: 0x040013A6 RID: 5030
	private float _timer1;

	// Token: 0x040013A7 RID: 5031
	private float[] initialScale;

	// Token: 0x020002B3 RID: 691
	public enum State
	{
		// Token: 0x040013A9 RID: 5033
		Win,
		// Token: 0x040013AA RID: 5034
		Loss,
		// Token: 0x040013AB RID: 5035
		Neutral
	}
}
