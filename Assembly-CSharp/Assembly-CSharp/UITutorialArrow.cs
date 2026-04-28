using System;
using EB;
using EB.Sequence;
using UnityEngine;

// Token: 0x020002F7 RID: 759
public class UITutorialArrow : MonoBehaviour
{
	// Token: 0x060016D4 RID: 5844 RVA: 0x0009CC58 File Offset: 0x0009AE58
	public void ShowArrow()
	{
		this.isArrowActive = true;
		this.DoShowArrow();
	}

	// Token: 0x060016D5 RID: 5845 RVA: 0x0009CC68 File Offset: 0x0009AE68
	public void DoShowArrow()
	{
		if (this.isArrowAllowed)
		{
			if (this.arrow == null)
			{
				this.arrow = base.gameObject.AddComponent<BigArrow>();
				this.arrow.arrowAssetPath = this.arrowAssetPath;
				this.arrow.SetArrowType(this.arrowType);
				this.arrow.transform.position = base.gameObject.transform.position;
				this.arrow.SetOffset(this.offset.x, this.offset.y, this.offset.z);
				this.arrow.SetAngle(this.angle);
				this.arrow.SetUIParent(base.gameObject);
				this.arrow.SetCallback(new global::EB.Action(this.OnClickedFromArrow));
			}
		}
		else
		{
			this.DoHideArrow();
		}
	}

	// Token: 0x060016D6 RID: 5846 RVA: 0x0009CD54 File Offset: 0x0009AF54
	public void OnClickedFromArrow()
	{
	}

	// Token: 0x060016D7 RID: 5847 RVA: 0x0009CD58 File Offset: 0x0009AF58
	public void Start()
	{
		TutorialManager.Instance.RegisterArrow(this.tutorialId, this);
	}

	// Token: 0x060016D8 RID: 5848 RVA: 0x0009CD6C File Offset: 0x0009AF6C
	public void HideArrow()
	{
		this.isArrowActive = false;
		this.DoHideArrow();
	}

	// Token: 0x060016D9 RID: 5849 RVA: 0x0009CD7C File Offset: 0x0009AF7C
	public void DoHideArrow()
	{
		global::UnityEngine.Object.Destroy(this.arrow);
	}

	// Token: 0x060016DA RID: 5850 RVA: 0x0009CD8C File Offset: 0x0009AF8C
	public void OnUILayerChange(bool state)
	{
		TutorialManager.Instance.RegisterArrow(this.tutorialId, this);
	}

	// Token: 0x060016DB RID: 5851 RVA: 0x0009CDA0 File Offset: 0x0009AFA0
	public void OnDestroy()
	{
		this.HideArrow();
		if (TutorialManager.Instance != null)
		{
			TutorialManager.Instance.UnRegisterArrow(this.tutorialId, this);
		}
	}

	// Token: 0x060016DC RID: 5852 RVA: 0x0009CDD4 File Offset: 0x0009AFD4
	public void OnPress(bool down)
	{
		if (down)
		{
			global::EB.Sequence.Component.Activate(base.gameObject, this.tutorialId, typeof(SequenceEvent_OnButtonPressed));
		}
	}

	// Token: 0x060016DD RID: 5853 RVA: 0x0009CDF8 File Offset: 0x0009AFF8
	public void OnClick()
	{
		global::EB.Sequence.Component.Activate(base.gameObject, this.tutorialId, typeof(SequenceEvent_OnButtonClick));
	}

	// Token: 0x0400175E RID: 5982
	public string tutorialId = string.Empty;

	// Token: 0x0400175F RID: 5983
	private BigArrow arrow;

	// Token: 0x04001760 RID: 5984
	public Vector3 offset = Vector3.zero;

	// Token: 0x04001761 RID: 5985
	public float angle;

	// Token: 0x04001762 RID: 5986
	public bool isArrowActive;

	// Token: 0x04001763 RID: 5987
	public bool isArrowAllowed = true;

	// Token: 0x04001764 RID: 5988
	public BigArrow.ArrowType arrowType = BigArrow.ArrowType.UI;

	// Token: 0x04001765 RID: 5989
	public string arrowAssetPath = "UI/BigArrow";
}
