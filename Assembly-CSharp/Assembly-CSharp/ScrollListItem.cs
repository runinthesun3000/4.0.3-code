using System;
using EB;
using UnityEngine;

// Token: 0x02000324 RID: 804
public class ScrollListItem : MonoBehaviour
{
	// Token: 0x170002D4 RID: 724
	// (get) Token: 0x06001829 RID: 6185 RVA: 0x000A56C0 File Offset: 0x000A38C0
	// (set) Token: 0x0600182A RID: 6186 RVA: 0x000A56C8 File Offset: 0x000A38C8
	public bool ShowTextureOnClick { get; set; }

	// Token: 0x170002D5 RID: 725
	// (get) Token: 0x0600182B RID: 6187 RVA: 0x000A56D4 File Offset: 0x000A38D4
	// (set) Token: 0x0600182C RID: 6188 RVA: 0x000A56DC File Offset: 0x000A38DC
	public ScrollListPanel ParentPanel
	{
		get
		{
			return this._parentPanel;
		}
		set
		{
			this._parentPanel = value;
		}
	}

	// Token: 0x0600182D RID: 6189 RVA: 0x000A56E8 File Offset: 0x000A38E8
	protected virtual void Awake()
	{
		this.ShowTextureOnClick = false;
		this._glow = Util.GetObjectExactMatch(base.gameObject, "Glow");
		if (this._glow != null)
		{
			NGUITools.SetActive(this._glow, false);
		}
	}

	// Token: 0x0600182E RID: 6190 RVA: 0x000A5730 File Offset: 0x000A3930
	private void OnClick()
	{
		this.OnScrollItemClicked();
	}

	// Token: 0x0600182F RID: 6191 RVA: 0x000A5738 File Offset: 0x000A3938
	public virtual void OnScrollItemClicked()
	{
		base.gameObject.transform.parent.BroadcastMessage("ToggleItemSelected", false, SendMessageOptions.DontRequireReceiver);
		this._parentPanel.OnNewItemSelected(this);
	}

	// Token: 0x06001830 RID: 6192 RVA: 0x000A5774 File Offset: 0x000A3974
	public virtual void ToggleItemSelected(bool selected)
	{
		if (this.ShowTextureOnClick && this._glow != null)
		{
			NGUITools.SetActive(this._glow, selected);
		}
	}

	// Token: 0x040018DD RID: 6365
	private ScrollListPanel _parentPanel;

	// Token: 0x040018DE RID: 6366
	protected GameObject _glow;

	// Token: 0x040018DF RID: 6367
	private bool _selected;
}
