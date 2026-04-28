using System;
using UnityEngine;

// Token: 0x02000211 RID: 529
[AddComponentMenu("NGUI/Interaction/Checkbox Controlled Object")]
public class UICheckboxControlledObject : MonoBehaviour
{
	// Token: 0x06000F68 RID: 3944 RVA: 0x00041540 File Offset: 0x0003F740
	private void OnEnable()
	{
		UICheckbox component = base.GetComponent<UICheckbox>();
		if (component != null)
		{
			this.OnActivate(component.isChecked);
		}
	}

	// Token: 0x06000F69 RID: 3945 RVA: 0x0004156C File Offset: 0x0003F76C
	private void OnActivate(bool isActive)
	{
		if (this.target != null)
		{
			NGUITools.SetActive(this.target, (!this.inverse) ? isActive : (!isActive));
			UIPanel uipanel = NGUITools.FindInParents<UIPanel>(this.target);
			if (uipanel != null)
			{
				uipanel.Refresh();
			}
		}
	}

	// Token: 0x040008FC RID: 2300
	public GameObject target;

	// Token: 0x040008FD RID: 2301
	public bool inverse;
}
