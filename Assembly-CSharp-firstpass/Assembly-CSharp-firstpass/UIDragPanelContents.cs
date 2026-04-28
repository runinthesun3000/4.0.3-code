using System;
using UnityEngine;

// Token: 0x02000215 RID: 533
[ExecuteInEditMode]
[AddComponentMenu("NGUI/Interaction/Drag Panel Contents")]
public class UIDragPanelContents : MonoBehaviour
{
	// Token: 0x06000F76 RID: 3958 RVA: 0x00041D30 File Offset: 0x0003FF30
	private void Awake()
	{
		if (this.panel != null)
		{
			if (this.draggablePanel == null)
			{
				this.draggablePanel = this.panel.GetComponent<UIDraggablePanel>();
				if (this.draggablePanel == null)
				{
					this.draggablePanel = this.panel.gameObject.AddComponent<UIDraggablePanel>();
				}
			}
			this.panel = null;
		}
	}

	// Token: 0x06000F77 RID: 3959 RVA: 0x00041DA0 File Offset: 0x0003FFA0
	private void Start()
	{
		if (this.draggablePanel == null)
		{
			this.draggablePanel = NGUITools.FindInParents<UIDraggablePanel>(base.gameObject);
		}
	}

	// Token: 0x06000F78 RID: 3960 RVA: 0x00041DD0 File Offset: 0x0003FFD0
	private void OnPress(bool pressed)
	{
		if (base.enabled && NGUITools.GetActive(base.gameObject) && this.draggablePanel != null)
		{
			this.draggablePanel.Press(pressed);
		}
	}

	// Token: 0x06000F79 RID: 3961 RVA: 0x00041E18 File Offset: 0x00040018
	private void OnDrag(Vector2 delta)
	{
		if (base.enabled && NGUITools.GetActive(base.gameObject) && this.draggablePanel != null)
		{
			this.draggablePanel.Drag(delta);
		}
	}

	// Token: 0x06000F7A RID: 3962 RVA: 0x00041E60 File Offset: 0x00040060
	private void OnScroll(float delta)
	{
		if (base.enabled && NGUITools.GetActive(base.gameObject) && this.draggablePanel != null)
		{
			this.draggablePanel.Scroll(delta);
		}
	}

	// Token: 0x04000911 RID: 2321
	public UIDraggablePanel draggablePanel;

	// Token: 0x04000912 RID: 2322
	[SerializeField]
	[HideInInspector]
	private UIPanel panel;
}
