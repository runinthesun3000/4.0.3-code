using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x0200022A RID: 554
[ExecuteInEditMode]
[AddComponentMenu("NGUI/Interaction/Table")]
public class UITable : MonoBehaviour
{
	// Token: 0x06001003 RID: 4099 RVA: 0x0004656C File Offset: 0x0004476C
	public static int SortByName(Transform a, Transform b)
	{
		return string.Compare(a.name, b.name);
	}

	// Token: 0x17000243 RID: 579
	// (get) Token: 0x06001004 RID: 4100 RVA: 0x00046580 File Offset: 0x00044780
	public List<Transform> children
	{
		get
		{
			if (this.mChildren.Count == 0)
			{
				Transform transform = base.transform;
				this.mChildren.Clear();
				for (int i = 0; i < transform.childCount; i++)
				{
					Transform child = transform.GetChild(i);
					if (child && child.gameObject && (!this.hideInactive || NGUITools.GetActive(child.gameObject)))
					{
						this.mChildren.Add(child);
					}
				}
				if (this.sorted)
				{
					this.mChildren.Sort(new Comparison<Transform>(UITable.SortByName));
				}
			}
			return this.mChildren;
		}
	}

	// Token: 0x06001005 RID: 4101 RVA: 0x00046638 File Offset: 0x00044838
	private void RepositionVariableSize(List<Transform> children)
	{
		float num = 0f;
		float num2 = 0f;
		int num3 = ((this.columns <= 0) ? 1 : (children.Count / this.columns + 1));
		int num4 = ((this.columns <= 0) ? children.Count : this.columns);
		Bounds[,] array = new Bounds[num3, num4];
		Bounds[] array2 = new Bounds[num4];
		Bounds[] array3 = new Bounds[num3];
		int num5 = 0;
		int num6 = 0;
		int i = 0;
		int count = children.Count;
		while (i < count)
		{
			Transform transform = children[i];
			Bounds bounds = NGUIMath.CalculateRelativeWidgetBounds(transform);
			Vector3 localScale = transform.localScale;
			bounds.min = Vector3.Scale(bounds.min, localScale);
			bounds.max = Vector3.Scale(bounds.max, localScale);
			array[num6, num5] = bounds;
			array2[num5].Encapsulate(bounds);
			array3[num6].Encapsulate(bounds);
			if (++num5 >= this.columns && this.columns > 0)
			{
				num5 = 0;
				num6++;
			}
			i++;
		}
		num5 = 0;
		num6 = 0;
		int j = 0;
		int count2 = children.Count;
		while (j < count2)
		{
			Transform transform2 = children[j];
			Bounds bounds2 = array[num6, num5];
			Bounds bounds3 = array2[num5];
			Bounds bounds4 = array3[num6];
			Vector3 localPosition = transform2.localPosition;
			localPosition.x = num + bounds2.extents.x - bounds2.center.x;
			localPosition.x += bounds2.min.x - bounds3.min.x + this.padding.x;
			if (this.direction == UITable.Direction.Down)
			{
				localPosition.y = -num2 - bounds2.extents.y - bounds2.center.y;
				localPosition.y += (bounds2.max.y - bounds2.min.y - bounds4.max.y + bounds4.min.y) * 0.5f - this.padding.y;
			}
			else
			{
				localPosition.y = num2 + bounds2.extents.y - bounds2.center.y;
				localPosition.y += (bounds2.max.y - bounds2.min.y - bounds4.max.y + bounds4.min.y) * 0.5f - this.padding.y;
			}
			num += bounds3.max.x - bounds3.min.x + this.padding.x * 2f;
			transform2.localPosition = localPosition;
			if (++num5 >= this.columns && this.columns > 0)
			{
				num5 = 0;
				num6++;
				num = 0f;
				num2 += bounds4.size.y + this.padding.y * 2f;
			}
			j++;
		}
	}

	// Token: 0x06001006 RID: 4102 RVA: 0x000469F0 File Offset: 0x00044BF0
	public void Reposition()
	{
		if (this.mStarted)
		{
			Transform transform = base.transform;
			this.mChildren.Clear();
			List<Transform> children = this.children;
			if (children.Count > 0)
			{
				this.RepositionVariableSize(children);
			}
			if (this.mDrag != null)
			{
				this.mDrag.UpdateScrollbars(true);
				this.mDrag.RestrictWithinBounds(true);
			}
			else if (this.mPanel != null)
			{
				this.mPanel.ConstrainTargetToBounds(transform, true);
			}
			if (this.onReposition != null)
			{
				this.onReposition();
			}
		}
		else
		{
			this.repositionNow = true;
		}
	}

	// Token: 0x06001007 RID: 4103 RVA: 0x00046AA4 File Offset: 0x00044CA4
	private void Start()
	{
		this.mStarted = true;
		if (this.keepWithinPanel)
		{
			this.mPanel = NGUITools.FindInParents<UIPanel>(base.gameObject);
			this.mDrag = NGUITools.FindInParents<UIDraggablePanel>(base.gameObject);
		}
		this.Reposition();
	}

	// Token: 0x06001008 RID: 4104 RVA: 0x00046AEC File Offset: 0x00044CEC
	private void LateUpdate()
	{
		if (this.repositionNow)
		{
			this.repositionNow = false;
			this.Reposition();
		}
	}

	// Token: 0x040009B6 RID: 2486
	public int columns;

	// Token: 0x040009B7 RID: 2487
	public UITable.Direction direction;

	// Token: 0x040009B8 RID: 2488
	public Vector2 padding = Vector2.zero;

	// Token: 0x040009B9 RID: 2489
	public bool sorted;

	// Token: 0x040009BA RID: 2490
	public bool hideInactive = true;

	// Token: 0x040009BB RID: 2491
	public bool repositionNow;

	// Token: 0x040009BC RID: 2492
	public bool keepWithinPanel;

	// Token: 0x040009BD RID: 2493
	public UITable.OnReposition onReposition;

	// Token: 0x040009BE RID: 2494
	private UIPanel mPanel;

	// Token: 0x040009BF RID: 2495
	private UIDraggablePanel mDrag;

	// Token: 0x040009C0 RID: 2496
	private bool mStarted;

	// Token: 0x040009C1 RID: 2497
	private List<Transform> mChildren = new List<Transform>();

	// Token: 0x0200022B RID: 555
	public enum Direction
	{
		// Token: 0x040009C3 RID: 2499
		Down,
		// Token: 0x040009C4 RID: 2500
		Up
	}

	// Token: 0x0200030C RID: 780
	// (Invoke) Token: 0x0600160E RID: 5646
	public delegate void OnReposition();
}
