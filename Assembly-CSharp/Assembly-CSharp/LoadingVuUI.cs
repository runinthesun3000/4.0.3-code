using System;
using System.Collections;
using UnityEngine;

// Token: 0x02000291 RID: 657
public class LoadingVuUI : PopupScript
{
	// Token: 0x06001222 RID: 4642 RVA: 0x0006FE98 File Offset: 0x0006E098
	private void Start()
	{
	}

	// Token: 0x06001223 RID: 4643 RVA: 0x0006FE9C File Offset: 0x0006E09C
	private IEnumerator UpdateLoadingAnimation()
	{
		int frame = 0;
		for (;;)
		{
			frame++;
			if (this._loadingProgress.invert)
			{
				this.fill -= Time.deltaTime * 2f;
			}
			else
			{
				this.fill += Time.deltaTime * 2f;
			}
			if (this.fill < 0f)
			{
				this.fill = 0f;
				this._loadingProgress.invert = false;
			}
			else if (this.fill > 1f)
			{
				this.fill = 1f;
				this._loadingProgress.invert = true;
			}
			this._loadingProgress.fillAmount = this.fill;
			if (frame > 40)
			{
				this.OnClose();
			}
			yield return null;
		}
		yield break;
	}

	// Token: 0x06001224 RID: 4644 RVA: 0x0006FEB8 File Offset: 0x0006E0B8
	protected override void OnClose()
	{
		base.OnClose();
		base.StopAllCoroutines();
	}

	// Token: 0x04001236 RID: 4662
	public UIFilledSprite _loadingProgress;

	// Token: 0x04001237 RID: 4663
	public GameObject _loadingInfoHolder;

	// Token: 0x04001238 RID: 4664
	private float fill;
}
