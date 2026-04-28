using System;
using System.Collections.Generic;
using EB;
using UnityEngine;

// Token: 0x02000300 RID: 768
[ExecuteInEditMode]
public class AlignUIElements : MonoBehaviour
{
	// Token: 0x06001762 RID: 5986 RVA: 0x000A097C File Offset: 0x0009EB7C
	private void Awake()
	{
		this.Reposition();
	}

	// Token: 0x06001763 RID: 5987 RVA: 0x000A0984 File Offset: 0x0009EB84
	private void Update()
	{
		if (!Application.isPlaying)
		{
			this.Reposition();
		}
		else
		{
			bool flag = false;
			foreach (AlignUIElements.AlignedObject alignedObject in this.alignedObjects)
			{
				if (alignedObject.widget != null && alignedObject.widget.HasChanged())
				{
					flag = true;
				}
			}
			if (flag)
			{
				this.Reposition();
			}
		}
	}

	// Token: 0x06001764 RID: 5988 RVA: 0x000A0A2C File Offset: 0x0009EC2C
	private float GetPixelSize(AlignUIElements.AlignedObject obj, AlignUIElements.Direction dir)
	{
		float num;
		if (obj.widget is UILabel)
		{
			UILabel uilabel = obj.widget as UILabel;
			Vector2 labelTextSize = UIUtils.GetLabelTextSize(uilabel, true);
			num = ((dir != AlignUIElements.Direction.Horizontal) ? labelTextSize.y : labelTextSize.x);
		}
		else
		{
			Bounds bounds = NGUIMath.CalculateRelativeWidgetBounds(obj.container.transform, obj.widget.transform);
			float num2 = ((dir != AlignUIElements.Direction.Horizontal) ? bounds.min.y : bounds.min.x);
			float num3 = ((dir != AlignUIElements.Direction.Horizontal) ? bounds.max.y : bounds.max.x);
			num = Mathf.Abs(num3 - num2);
		}
		return num;
	}

	// Token: 0x06001765 RID: 5989 RVA: 0x000A0B04 File Offset: 0x0009ED04
	public void Reposition()
	{
		if (this.alignedObjects == null)
		{
			return;
		}
		float num = 0f;
		foreach (AlignUIElements.AlignedObject alignedObject in this.alignedObjects)
		{
			if (alignedObject != null && alignedObject.widget != null && alignedObject.container != null && alignedObject.container.activeInHierarchy)
			{
				float pixelSize = this.GetPixelSize(alignedObject, this.alignmentDirection);
				num += pixelSize;
				num += ((!alignedObject.overrideOffset) ? this.defaultOffset : alignedObject.customOffset);
			}
		}
		float num2 = 1f;
		switch (this.alignment)
		{
		case AlignUIElements.Alignment.Decreasing:
			num2 = 1f;
			break;
		case AlignUIElements.Alignment.Centered:
			num2 = 0.5f;
			break;
		case AlignUIElements.Alignment.Increasing:
			num2 = 0f;
			break;
		default:
			global::EB.Debug.LogError("Unhandled Alignment!", new object[0]);
			break;
		}
		float num3 = ((this.alignmentDirection != AlignUIElements.Direction.Horizontal) ? (num * num2) : (-num * num2));
		foreach (AlignUIElements.AlignedObject alignedObject2 in this.alignedObjects)
		{
			if (alignedObject2 != null && alignedObject2.widget != null && alignedObject2.container != null && alignedObject2.container.activeInHierarchy)
			{
				Vector3 localPosition = alignedObject2.container.transform.localPosition;
				if (this.alignmentDirection == AlignUIElements.Direction.Horizontal)
				{
					localPosition.x = num3;
				}
				else
				{
					localPosition.y = num3;
				}
				alignedObject2.container.transform.localPosition = localPosition;
				float pixelSize2 = this.GetPixelSize(alignedObject2, this.alignmentDirection);
				num3 += ((this.alignmentDirection != AlignUIElements.Direction.Horizontal) ? (-pixelSize2) : pixelSize2);
				float num4 = ((!alignedObject2.overrideOffset) ? this.defaultOffset : alignedObject2.customOffset);
				num3 += ((this.alignmentDirection != AlignUIElements.Direction.Horizontal) ? (-num4) : num4);
			}
		}
	}

	// Token: 0x040017CD RID: 6093
	public AlignUIElements.Direction alignmentDirection;

	// Token: 0x040017CE RID: 6094
	public AlignUIElements.Alignment alignment = AlignUIElements.Alignment.Centered;

	// Token: 0x040017CF RID: 6095
	public List<AlignUIElements.AlignedObject> alignedObjects;

	// Token: 0x040017D0 RID: 6096
	public float defaultOffset;

	// Token: 0x02000301 RID: 769
	public enum Direction
	{
		// Token: 0x040017D2 RID: 6098
		Vertical,
		// Token: 0x040017D3 RID: 6099
		Horizontal
	}

	// Token: 0x02000302 RID: 770
	public enum Alignment
	{
		// Token: 0x040017D5 RID: 6101
		Decreasing,
		// Token: 0x040017D6 RID: 6102
		Centered,
		// Token: 0x040017D7 RID: 6103
		Increasing
	}

	// Token: 0x02000303 RID: 771
	[global::System.Serializable]
	public class AlignedObject
	{
		// Token: 0x040017D8 RID: 6104
		public GameObject container;

		// Token: 0x040017D9 RID: 6105
		public UIWidget widget;

		// Token: 0x040017DA RID: 6106
		public bool overrideOffset;

		// Token: 0x040017DB RID: 6107
		public float customOffset;
	}
}
