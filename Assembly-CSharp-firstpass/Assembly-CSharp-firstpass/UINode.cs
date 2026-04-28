using System;
using UnityEngine;

// Token: 0x02000240 RID: 576
public class UINode
{
	// Token: 0x060010CB RID: 4299 RVA: 0x0004B200 File Offset: 0x00049400
	public UINode(Transform t)
	{
		this.trans = t;
	}

	// Token: 0x1700025E RID: 606
	// (get) Token: 0x060010CC RID: 4300 RVA: 0x0004B220 File Offset: 0x00049420
	// (set) Token: 0x060010CD RID: 4301 RVA: 0x0004B24C File Offset: 0x0004944C
	public int visibleFlag
	{
		get
		{
			return (!(this.widget != null)) ? this.mVisibleFlag : this.widget.visibleFlag;
		}
		set
		{
			if (this.widget != null)
			{
				this.widget.visibleFlag = value;
			}
			else
			{
				this.mVisibleFlag = value;
			}
		}
	}

	// Token: 0x060010CE RID: 4302 RVA: 0x0004B278 File Offset: 0x00049478
	public bool HasChanged()
	{
		if (this.widget != null && this.widget.finalAlpha != this.mLastAlpha)
		{
			this.mLastAlpha = this.widget.finalAlpha;
			this.trans.hasChanged = false;
			return true;
		}
		if (this.trans.hasChanged)
		{
			this.trans.hasChanged = false;
			return true;
		}
		return false;
	}

	// Token: 0x04000A45 RID: 2629
	private int mVisibleFlag = -1;

	// Token: 0x04000A46 RID: 2630
	public Transform trans;

	// Token: 0x04000A47 RID: 2631
	public UIWidget widget;

	// Token: 0x04000A48 RID: 2632
	private float mLastAlpha;

	// Token: 0x04000A49 RID: 2633
	public int changeFlag = -1;
}
