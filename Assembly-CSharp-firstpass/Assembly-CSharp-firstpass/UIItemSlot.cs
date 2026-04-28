using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x020001DE RID: 478
public abstract class UIItemSlot : MonoBehaviour
{
	// Token: 0x17000220 RID: 544
	// (get) Token: 0x06000E97 RID: 3735
	protected abstract InvGameItem observedItem { get; }

	// Token: 0x06000E98 RID: 3736
	protected abstract InvGameItem Replace(InvGameItem item);

	// Token: 0x06000E99 RID: 3737 RVA: 0x0003CFBC File Offset: 0x0003B1BC
	private void OnTooltip(bool show)
	{
		InvGameItem invGameItem = ((!show) ? null : this.mItem);
		if (invGameItem != null)
		{
			InvBaseItem baseItem = invGameItem.baseItem;
			if (baseItem != null)
			{
				string text = string.Concat(new string[]
				{
					"[",
					NGUITools.EncodeColor(invGameItem.color),
					"]",
					invGameItem.name,
					"[-]\n"
				});
				string text2 = text;
				text = string.Concat(new object[] { text2, "[AFAFAF]Level ", invGameItem.itemLevel, " ", baseItem.slot });
				List<InvStat> list = invGameItem.CalculateStats();
				int i = 0;
				int count = list.Count;
				while (i < count)
				{
					InvStat invStat = list[i];
					if (invStat.amount != 0)
					{
						if (invStat.amount < 0)
						{
							text = text + "\n[FF0000]" + invStat.amount;
						}
						else
						{
							text = text + "\n[00FF00]+" + invStat.amount;
						}
						if (invStat.modifier == InvStat.Modifier.Percent)
						{
							text += "%";
						}
						text = text + " " + invStat.id;
						text += "[-]";
					}
					i++;
				}
				if (!string.IsNullOrEmpty(baseItem.description))
				{
					text = text + "\n[FF9900]" + baseItem.description;
				}
				UITooltip.ShowText(text);
				return;
			}
		}
		UITooltip.ShowText(null);
	}

	// Token: 0x06000E9A RID: 3738 RVA: 0x0003D15C File Offset: 0x0003B35C
	private void OnClick()
	{
		if (UIItemSlot.mDraggedItem != null)
		{
			this.OnDrop(null);
		}
		else if (this.mItem != null)
		{
			UIItemSlot.mDraggedItem = this.Replace(null);
			if (UIItemSlot.mDraggedItem != null)
			{
				NGUITools.PlaySound(this.grabSound);
			}
			this.UpdateCursor();
		}
	}

	// Token: 0x06000E9B RID: 3739 RVA: 0x0003D1B4 File Offset: 0x0003B3B4
	private void OnDrag(Vector2 delta)
	{
		if (UIItemSlot.mDraggedItem == null && this.mItem != null)
		{
			UICamera.currentTouch.clickNotification = UICamera.ClickNotification.BasedOnDelta;
			UIItemSlot.mDraggedItem = this.Replace(null);
			NGUITools.PlaySound(this.grabSound);
			this.UpdateCursor();
		}
	}

	// Token: 0x06000E9C RID: 3740 RVA: 0x0003D200 File Offset: 0x0003B400
	private void OnDrop(GameObject go)
	{
		InvGameItem invGameItem = this.Replace(UIItemSlot.mDraggedItem);
		if (UIItemSlot.mDraggedItem == invGameItem)
		{
			NGUITools.PlaySound(this.errorSound);
		}
		else if (invGameItem != null)
		{
			NGUITools.PlaySound(this.grabSound);
		}
		else
		{
			NGUITools.PlaySound(this.placeSound);
		}
		UIItemSlot.mDraggedItem = invGameItem;
		this.UpdateCursor();
	}

	// Token: 0x06000E9D RID: 3741 RVA: 0x0003D264 File Offset: 0x0003B464
	private void UpdateCursor()
	{
		if (UIItemSlot.mDraggedItem != null && UIItemSlot.mDraggedItem.baseItem != null)
		{
			UICursor.Set(UIItemSlot.mDraggedItem.baseItem.iconAtlas, UIItemSlot.mDraggedItem.baseItem.iconName);
		}
		else
		{
			UICursor.Clear();
		}
	}

	// Token: 0x06000E9E RID: 3742 RVA: 0x0003D2B8 File Offset: 0x0003B4B8
	private void Update()
	{
		InvGameItem observedItem = this.observedItem;
		if (this.mItem != observedItem)
		{
			this.mItem = observedItem;
			InvBaseItem invBaseItem = ((observedItem == null) ? null : observedItem.baseItem);
			if (this.label != null)
			{
				string text = ((observedItem == null) ? null : observedItem.name);
				if (string.IsNullOrEmpty(this.mText))
				{
					this.mText = this.label.text;
				}
				this.label.text = ((text == null) ? this.mText : text);
			}
			if (this.icon != null)
			{
				if (invBaseItem == null || invBaseItem.iconAtlas == null)
				{
					this.icon.enabled = false;
				}
				else
				{
					this.icon.atlas = invBaseItem.iconAtlas;
					this.icon.spriteName = invBaseItem.iconName;
					this.icon.enabled = true;
					this.icon.MakePixelPerfect();
				}
			}
			if (this.background != null)
			{
				this.background.color = ((observedItem == null) ? Color.white : observedItem.color);
			}
		}
	}

	// Token: 0x040007F9 RID: 2041
	public UISprite icon;

	// Token: 0x040007FA RID: 2042
	public UIWidget background;

	// Token: 0x040007FB RID: 2043
	public UILabel label;

	// Token: 0x040007FC RID: 2044
	public AudioClip grabSound;

	// Token: 0x040007FD RID: 2045
	public AudioClip placeSound;

	// Token: 0x040007FE RID: 2046
	public AudioClip errorSound;

	// Token: 0x040007FF RID: 2047
	private InvGameItem mItem;

	// Token: 0x04000800 RID: 2048
	private string mText = string.Empty;

	// Token: 0x04000801 RID: 2049
	private static InvGameItem mDraggedItem;
}
