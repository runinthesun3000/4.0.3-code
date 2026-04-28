using System;
using EB;
using UnityEngine;

// Token: 0x020002A8 RID: 680
public class MyCarsTabButton : MonoBehaviour
{
	// Token: 0x06001375 RID: 4981 RVA: 0x0007BD74 File Offset: 0x00079F74
	private void Awake()
	{
		this._selected = Util.GetObjectExactMatch(base.gameObject, "selected");
		this._unselected = Util.GetObjectExactMatch(base.gameObject, "unselected");
	}

	// Token: 0x06001376 RID: 4982 RVA: 0x0007BDB0 File Offset: 0x00079FB0
	public void Disable()
	{
		this.Deselect();
		if (base.collider != null)
		{
			base.collider.enabled = false;
		}
		foreach (UIWidget uiwidget in base.GetComponentsInChildren<UIWidget>())
		{
			uiwidget.color = new Color(uiwidget.color.r, uiwidget.color.g, uiwidget.color.b, 0.15f);
		}
		this._enabled = false;
	}

	// Token: 0x06001377 RID: 4983 RVA: 0x0007BE44 File Offset: 0x0007A044
	public void Select()
	{
		if (this._enabled)
		{
			NGUITools.SetActive(this._selected, true);
			NGUITools.SetActive(this._unselected, false);
		}
	}

	// Token: 0x06001378 RID: 4984 RVA: 0x0007BE6C File Offset: 0x0007A06C
	public void Deselect()
	{
		if (this._enabled)
		{
			NGUITools.SetActive(this._selected, false);
			NGUITools.SetActive(this._unselected, true);
		}
	}

	// Token: 0x04001367 RID: 4967
	private GameObject _selected;

	// Token: 0x04001368 RID: 4968
	private GameObject _unselected;

	// Token: 0x04001369 RID: 4969
	private bool _enabled = true;
}
