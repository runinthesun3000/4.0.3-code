using System;
using EB;
using EB.Sequence;
using UnityEngine;

// Token: 0x0200028C RID: 652
public class LegalUI : MonoBehaviour
{
	// Token: 0x060011F6 RID: 4598 RVA: 0x0006E5B4 File Offset: 0x0006C7B4
	private void Awake()
	{
		this._logoNbc = Util.GetObjectExactMatch(base.gameObject, "Texture_NBC");
		this._logoNbc.SetActive(false);
		this._logoKabam = Util.GetObjectExactMatch(base.gameObject, "Texture_Kabam");
		this._logoKabam.SetActive(false);
	}

	// Token: 0x060011F7 RID: 4599 RVA: 0x0006E608 File Offset: 0x0006C808
	private void Start()
	{
		if (Misc.IsRetina() && Misc.IsTablet())
		{
			UIRoot uiroot = NGUITools.FindInParents<UIRoot>(base.gameObject);
			float num = (float)uiroot.manualHeight / (float)Screen.height;
			this._logoNbc.transform.localScale = this._logoNbc.transform.localScale * num;
		}
	}

	// Token: 0x060011F8 RID: 4600 RVA: 0x0006E66C File Offset: 0x0006C86C
	private void Update()
	{
		if (Input.GetMouseButtonDown(0) || (Input.touchCount > 0 && Input.touches[0].phase == TouchPhase.Began) || FastGamepad.ActivateButtonPressed())
		{
			global::EB.Sequence.Component.Activate(base.gameObject, "OnTapToSkip", typeof(SequenceEvent_GameEvent));
		}
	}

	// Token: 0x060011F9 RID: 4601 RVA: 0x0006E6C8 File Offset: 0x0006C8C8
	private void FadeInLogo(int index)
	{
		if (index != 0)
		{
			if (index == 1)
			{
				this._logoKabam.SetActive(true);
				this._logoKabam.GetComponent<TweenColor>().Play(true);
			}
		}
		else
		{
			this._logoNbc.SetActive(true);
			this._logoNbc.GetComponent<TweenColor>().Play(true);
		}
	}

	// Token: 0x060011FA RID: 4602 RVA: 0x0006E730 File Offset: 0x0006C930
	private void FadeOutLogo(int index)
	{
		if (index != 0)
		{
			if (index == 1)
			{
				this._logoKabam.GetComponent<TweenColor>().Play(false);
			}
		}
		else
		{
			this._logoNbc.GetComponent<TweenColor>().Play(false);
		}
	}

	// Token: 0x060011FB RID: 4603 RVA: 0x0006E780 File Offset: 0x0006C980
	private void FadeOutLogoImmediate(int index)
	{
		if (index != 0)
		{
			if (index == 1)
			{
				this._logoKabam.SetActive(false);
				global::EB.Sequence.Component.Activate(base.gameObject, "OnLogoFadeOutComplete", typeof(SequenceEvent_GameEvent));
			}
		}
		else
		{
			this._logoNbc.SetActive(false);
			global::EB.Sequence.Component.Activate(base.gameObject, "OnLogoFadeOutComplete", typeof(SequenceEvent_GameEvent));
		}
	}

	// Token: 0x060011FC RID: 4604 RVA: 0x0006E7F8 File Offset: 0x0006C9F8
	private void OnFadeComplete(UITweener tweener)
	{
		if (Mathf.Approximately(tweener.GetComponent<UITexture>().color.a, 1f))
		{
			global::EB.Sequence.Component.Activate(base.gameObject, "OnLogoFadeInComplete", typeof(SequenceEvent_GameEvent));
		}
		else if (Mathf.Approximately(tweener.GetComponent<UITexture>().color.a, 0f))
		{
			tweener.gameObject.SetActive(false);
			global::EB.Sequence.Component.Activate(base.gameObject, "OnLogoFadeOutComplete", typeof(SequenceEvent_GameEvent));
		}
	}

	// Token: 0x040011F4 RID: 4596
	private int _currentLogoIndex = -1;

	// Token: 0x040011F5 RID: 4597
	private GameObject _logoNbc;

	// Token: 0x040011F6 RID: 4598
	private GameObject _logoKabam;
}
