using System;
using UnityEngine;

// Token: 0x020001EF RID: 495
[AddComponentMenu("NGUI/Examples/Drag & Drop Item")]
public class DragDropItem : MonoBehaviour
{
	// Token: 0x06000ED3 RID: 3795 RVA: 0x0003E48C File Offset: 0x0003C68C
	private void UpdateTable()
	{
		UITable uitable = NGUITools.FindInParents<UITable>(base.gameObject);
		if (uitable != null)
		{
			uitable.repositionNow = true;
		}
	}

	// Token: 0x06000ED4 RID: 3796 RVA: 0x0003E4B8 File Offset: 0x0003C6B8
	private void Drop()
	{
		Collider collider = UICamera.lastHit.collider;
		DragDropContainer dragDropContainer = ((!(collider != null)) ? null : collider.gameObject.GetComponent<DragDropContainer>());
		if (dragDropContainer != null)
		{
			this.mTrans.parent = dragDropContainer.transform;
			Vector3 localPosition = this.mTrans.localPosition;
			localPosition.z = 0f;
			this.mTrans.localPosition = localPosition;
		}
		else
		{
			this.mTrans.parent = this.mParent;
		}
		this.UpdateTable();
		base.BroadcastMessage("CheckParent", SendMessageOptions.DontRequireReceiver);
	}

	// Token: 0x06000ED5 RID: 3797 RVA: 0x0003E558 File Offset: 0x0003C758
	private void Awake()
	{
		this.mTrans = base.transform;
	}

	// Token: 0x06000ED6 RID: 3798 RVA: 0x0003E568 File Offset: 0x0003C768
	private void OnDrag(Vector2 delta)
	{
		if (base.enabled && UICamera.currentTouchID > -2)
		{
			if (!this.mIsDragging)
			{
				this.mIsDragging = true;
				this.mParent = this.mTrans.parent;
				this.mTrans.parent = DragDropRoot.root;
				Vector3 localPosition = this.mTrans.localPosition;
				localPosition.z = 0f;
				this.mTrans.localPosition = localPosition;
				this.mTrans.BroadcastMessage("CheckParent", SendMessageOptions.DontRequireReceiver);
			}
			else
			{
				this.mTrans.localPosition += delta;
			}
		}
	}

	// Token: 0x06000ED7 RID: 3799 RVA: 0x0003E618 File Offset: 0x0003C818
	private void OnPress(bool isPressed)
	{
		if (base.enabled)
		{
			this.mIsDragging = false;
			Collider collider = base.collider;
			if (collider != null)
			{
				collider.enabled = !isPressed;
			}
			if (!isPressed)
			{
				this.Drop();
			}
		}
	}

	// Token: 0x04000855 RID: 2133
	public GameObject prefab;

	// Token: 0x04000856 RID: 2134
	private Transform mTrans;

	// Token: 0x04000857 RID: 2135
	private bool mIsDragging;

	// Token: 0x04000858 RID: 2136
	private Transform mParent;
}
