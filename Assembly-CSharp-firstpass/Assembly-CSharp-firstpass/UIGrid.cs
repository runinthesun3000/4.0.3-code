using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x0200021B RID: 539
[ExecuteInEditMode]
[AddComponentMenu("NGUI/Interaction/Grid")]
public class UIGrid : MonoBehaviour
{
	// Token: 0x06000FA9 RID: 4009 RVA: 0x00043824 File Offset: 0x00041A24
	private void Start()
	{
		this.mStarted = true;
		this.Reposition();
	}

	// Token: 0x06000FAA RID: 4010 RVA: 0x00043834 File Offset: 0x00041A34
	private void Update()
	{
		if (this.repositionNow)
		{
			this.repositionNow = false;
			this.Reposition();
		}
	}

	// Token: 0x06000FAB RID: 4011 RVA: 0x00043850 File Offset: 0x00041A50
	public static int SortByName(Transform a, Transform b)
	{
		return string.Compare(a.name, b.name);
	}

	// Token: 0x06000FAC RID: 4012 RVA: 0x00043864 File Offset: 0x00041A64
	public void Reposition()
	{
		if (!this.mStarted)
		{
			this.repositionNow = true;
			return;
		}
		Transform transform = base.transform;
		int num = 0;
		int num2 = 0;
		if (this.sorted)
		{
			List<Transform> list = new List<Transform>();
			for (int i = 0; i < transform.childCount; i++)
			{
				Transform child = transform.GetChild(i);
				if (child && (!this.hideInactive || NGUITools.GetActive(child.gameObject)))
				{
					list.Add(child);
				}
			}
			list.Sort(new Comparison<Transform>(UIGrid.SortByName));
			int j = 0;
			int count = list.Count;
			while (j < count)
			{
				Transform transform2 = list[j];
				if (NGUITools.GetActive(transform2.gameObject) || !this.hideInactive)
				{
					float z = transform2.localPosition.z;
					transform2.localPosition = ((this.arrangement != UIGrid.Arrangement.Horizontal) ? new Vector3(this.cellWidth * (float)num2, -this.cellHeight * (float)num, z) : new Vector3(this.cellWidth * (float)num, -this.cellHeight * (float)num2, z));
					if (++num >= this.maxPerLine && this.maxPerLine > 0)
					{
						num = 0;
						num2++;
					}
				}
				j++;
			}
		}
		else
		{
			for (int k = 0; k < transform.childCount; k++)
			{
				int num3 = ((!this.reverseOrder) ? k : (transform.childCount - k - 1));
				Transform child2 = transform.GetChild(num3);
				if (NGUITools.GetActive(child2.gameObject) || !this.hideInactive)
				{
					float z2 = child2.localPosition.z;
					child2.localPosition = ((this.arrangement != UIGrid.Arrangement.Horizontal) ? new Vector3(this.cellWidth * (float)num2, -this.cellHeight * (float)num, z2) : new Vector3(this.cellWidth * (float)num, -this.cellHeight * (float)num2, z2));
					if (++num >= this.maxPerLine && this.maxPerLine > 0)
					{
						num = 0;
						num2++;
					}
				}
			}
		}
		UIDraggablePanel uidraggablePanel = NGUITools.FindInParents<UIDraggablePanel>(base.gameObject);
		if (uidraggablePanel != null)
		{
			uidraggablePanel.UpdateScrollbars(true);
		}
	}

	// Token: 0x0400094F RID: 2383
	public UIGrid.Arrangement arrangement;

	// Token: 0x04000950 RID: 2384
	public int maxPerLine;

	// Token: 0x04000951 RID: 2385
	public float cellWidth = 200f;

	// Token: 0x04000952 RID: 2386
	public float cellHeight = 200f;

	// Token: 0x04000953 RID: 2387
	public bool repositionNow;

	// Token: 0x04000954 RID: 2388
	public bool sorted;

	// Token: 0x04000955 RID: 2389
	public bool hideInactive = true;

	// Token: 0x04000956 RID: 2390
	public bool reverseOrder;

	// Token: 0x04000957 RID: 2391
	private bool mStarted;

	// Token: 0x0200021C RID: 540
	public enum Arrangement
	{
		// Token: 0x04000959 RID: 2393
		Horizontal,
		// Token: 0x0400095A RID: 2394
		Vertical
	}
}
