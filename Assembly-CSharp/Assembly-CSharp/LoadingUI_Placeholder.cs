using System;
using System.Collections;
using UnityEngine;

// Token: 0x02000290 RID: 656
public class LoadingUI_Placeholder : MonoBehaviour
{
	// Token: 0x0600121C RID: 4636 RVA: 0x0006FBDC File Offset: 0x0006DDDC
	private void Start()
	{
		base.transform.localScale = Vector3.one;
		this._startOrigPos = this._startTip.transform.localPosition;
		this._shiftOrigPos = this._shiftTip.transform.localPosition;
		this._driftOrigPos = this._driftTip.transform.localPosition;
		this._startTip.transform.localPosition = this._startOrigPos + new Vector3(-600f, 0f, 0f);
		this._shiftTip.transform.localPosition = this._shiftOrigPos + new Vector3(-600f, 0f, 0f);
		this._driftTip.transform.localPosition = this._driftOrigPos + new Vector3(-600f, 0f, 0f);
		if (RaceDB.GetRaceDB(Profile.Instance.CurrentRaceId).RaceType == RaceDB.RACE_TYPE.DRAG)
		{
			NGUITools.SetActive(this._driftTip, false);
		}
		this.ShowTips();
	}

	// Token: 0x0600121D RID: 4637 RVA: 0x0006FCF4 File Offset: 0x0006DEF4
	private void Update()
	{
		if (RaceManager.Instance.LocalPlayerController.TotalRaceTime > 0f && !this._destroying)
		{
			this._destroying = true;
			this.HideTips();
		}
	}

	// Token: 0x0600121E RID: 4638 RVA: 0x0006FD28 File Offset: 0x0006DF28
	private void ShowTips()
	{
		AnimatePosition.Do(this._startTip, EZAnimation.ANIM_MODE.To, this._startOrigPos, new EZAnimation.Interpolator(EZAnimation.sinusInOut), 0f, 0f, null, null);
		AnimatePosition.Do(this._shiftTip, EZAnimation.ANIM_MODE.To, this._shiftOrigPos, new EZAnimation.Interpolator(EZAnimation.sinusInOut), 0f, 0.5f, null, null);
		AnimatePosition.Do(this._driftTip, EZAnimation.ANIM_MODE.To, this._driftOrigPos, new EZAnimation.Interpolator(EZAnimation.sinusInOut), 0f, 1f, null, null);
	}

	// Token: 0x0600121F RID: 4639 RVA: 0x0006FDB8 File Offset: 0x0006DFB8
	private void HideTips()
	{
		AnimatePosition.Do(this._startTip, EZAnimation.ANIM_MODE.By, new Vector3(-600f, 0f, 0f), new EZAnimation.Interpolator(EZAnimation.sinusInOut), 0.5f, 0f, null, null);
		AnimatePosition.Do(this._shiftTip, EZAnimation.ANIM_MODE.By, new Vector3(-600f, 0f, 0f), new EZAnimation.Interpolator(EZAnimation.sinusInOut), 0.5f, 0f, null, null);
		AnimatePosition.Do(this._driftTip, EZAnimation.ANIM_MODE.By, new Vector3(-600f, 0f, 0f), new EZAnimation.Interpolator(EZAnimation.sinusInOut), 0.5f, 0f, null, null);
		base.StartCoroutine("WaitToDestroy");
	}

	// Token: 0x06001220 RID: 4640 RVA: 0x0006FE7C File Offset: 0x0006E07C
	private IEnumerator WaitToDestroy()
	{
		yield return new WaitForSeconds(0.5f);
		ScreenManager.Instance.ClearPersistentScreens();
		yield break;
	}

	// Token: 0x0400122F RID: 4655
	public GameObject _startTip;

	// Token: 0x04001230 RID: 4656
	public GameObject _shiftTip;

	// Token: 0x04001231 RID: 4657
	public GameObject _driftTip;

	// Token: 0x04001232 RID: 4658
	private bool _destroying;

	// Token: 0x04001233 RID: 4659
	private Vector3 _startOrigPos;

	// Token: 0x04001234 RID: 4660
	private Vector3 _shiftOrigPos;

	// Token: 0x04001235 RID: 4661
	private Vector3 _driftOrigPos;
}
