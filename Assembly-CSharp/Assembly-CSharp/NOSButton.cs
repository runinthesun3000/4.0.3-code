using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x0200031E RID: 798
public class NOSButton : MonoBehaviour
{
	// Token: 0x060017F9 RID: 6137 RVA: 0x000A4904 File Offset: 0x000A2B04
	private void Awake()
	{
		NGUITools.SetActive(this.NOSSprite.gameObject, false);
		NGUITools.SetActive(this.DoubleNOSSprite.gameObject, false);
		NGUITools.SetActive(this.SuperNOSSprite.gameObject, false);
		if (this.NOSFillBar != null)
		{
			NGUITools.SetActive(this.NOSFillBar, false);
		}
		if (this.SuperNOSFillBar != null)
		{
			NGUITools.SetActive(this.SuperNOSFillBar, false);
		}
		if (this.SuperFlames != null)
		{
			foreach (GameObject gameObject in this.SuperFlames)
			{
				gameObject.renderer.material.SetColor("_Color", new Color(1f, 1f, 1f, 0f));
			}
		}
		if (this.SuperNOSFillBar != null && this.NOSFillBar != null)
		{
			if (RaceManager.Instance.LocalPlayerCarEngine.CarNOS.CanUseSuperNOS())
			{
				this._currentFillBar = this.SuperNOSFillBar;
			}
			else
			{
				this._currentFillBar = this.NOSFillBar;
			}
			NGUITools.SetActive(this._currentFillBar, true);
		}
		this.ShowProperNOSIcon();
	}

	// Token: 0x060017FA RID: 6138 RVA: 0x000A4A74 File Offset: 0x000A2C74
	private void ShowProperNOSIcon()
	{
		if (RaceManager.Instance.LocalPlayerCarEngine.CarNOS.CanUseSuperNOS() && !this.IsDoubleNOS)
		{
			NGUITools.SetActive(this.SuperNOSSprite.gameObject, true);
		}
		else if (RaceManager.Instance.LocalPlayerCarEngine.CarNOS.CanUseDoubleNOS() && !RaceManager.Instance.LocalPlayerCarEngine.CarNOS.CanUseSuperNOS())
		{
			NGUITools.SetActive(this.DoubleNOSSprite.gameObject, true);
		}
		else if (!this.IsDoubleNOS)
		{
			NGUITools.SetActive(this.NOSSprite.gameObject, true);
		}
	}

	// Token: 0x060017FB RID: 6139 RVA: 0x000A4B20 File Offset: 0x000A2D20
	public void ToggleNOSButton(bool enabled)
	{
		if (enabled)
		{
			if (RaceManager.Instance.LocalPlayerCarEngine.CarNOS.HasNOS() || RaceManager.Instance.LocalPlayerCarEngine.CarNOS.CanUseSuperNOS())
			{
				if (this.IsDoubleNOS && (!RaceManager.Instance.LocalPlayerCarEngine.CarNOS.CanUseDoubleNOS() || RaceManager.Instance.LocalPlayerCarEngine.CarNOS.CanUseSuperNOS()))
				{
					return;
				}
				NGUITools.SetActive(base.gameObject, true);
			}
		}
		else
		{
			NGUITools.SetActive(base.gameObject, false);
		}
	}

	// Token: 0x060017FC RID: 6140 RVA: 0x000A4BC0 File Offset: 0x000A2DC0
	public void ShowSuperFlames()
	{
		if (this.SuperFlames != null)
		{
			base.StartCoroutine("RunFlameAnimation");
		}
	}

	// Token: 0x060017FD RID: 6141 RVA: 0x000A4BDC File Offset: 0x000A2DDC
	public void SetFillBarAmount(float amount)
	{
		if (this._currentFillBar != null)
		{
			UIFilledSprite component = this._currentFillBar.GetComponent<UIFilledSprite>();
			if (!RaceManager.Instance.LocalPlayerCarEngine.CarNOS.CanUseSuperNOS())
			{
				component.fillAmount = 0.88f * (1f - amount);
			}
			else
			{
				component.fillAmount = 0.9f * (1f - amount);
			}
		}
	}

	// Token: 0x060017FE RID: 6142 RVA: 0x000A4C4C File Offset: 0x000A2E4C
	private IEnumerator RunFlameAnimation()
	{
		foreach (GameObject go in this.SuperFlames)
		{
			FadeRenderer.Do(go, new Color(1f, 1f, 1f, 0f), new Color(1f, 1f, 1f, 0.5f), 0.5f, 0.1f);
		}
		float flameSeconds = RaceManager.Instance.LocalPlayerCarEngine.CarNOS.GetTotalDuration();
		yield return new WaitForSeconds(flameSeconds);
		foreach (GameObject go2 in this.SuperFlames)
		{
			FadeRenderer.Do(go2, new Color(1f, 1f, 1f, 0.5f), new Color(1f, 1f, 1f, 0f), 0.5f, 0.1f);
		}
		yield break;
	}

	// Token: 0x040018B1 RID: 6321
	public UISprite NOSSprite;

	// Token: 0x040018B2 RID: 6322
	public UISprite DoubleNOSSprite;

	// Token: 0x040018B3 RID: 6323
	public UISprite SuperNOSSprite;

	// Token: 0x040018B4 RID: 6324
	public List<GameObject> SuperFlames = new List<GameObject>();

	// Token: 0x040018B5 RID: 6325
	public GameObject NOSFillBar;

	// Token: 0x040018B6 RID: 6326
	public GameObject SuperNOSFillBar;

	// Token: 0x040018B7 RID: 6327
	public bool IsDoubleNOS;

	// Token: 0x040018B8 RID: 6328
	private GameObject _currentFillBar;
}
