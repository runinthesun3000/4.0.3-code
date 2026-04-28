using System;
using UnityEngine;

// Token: 0x02000210 RID: 528
[AddComponentMenu("NGUI/Interaction/Checkbox Controlled Component")]
public class UICheckboxControlledComponent : MonoBehaviour
{
	// Token: 0x06000F64 RID: 3940 RVA: 0x0004148C File Offset: 0x0003F68C
	private void Start()
	{
		UICheckbox component = base.GetComponent<UICheckbox>();
		if (component != null)
		{
			this.mUsingDelegates = true;
			UICheckbox uicheckbox = component;
			uicheckbox.onStateChange = (UICheckbox.OnStateChange)Delegate.Combine(uicheckbox.onStateChange, new UICheckbox.OnStateChange(this.OnActivateDelegate));
		}
	}

	// Token: 0x06000F65 RID: 3941 RVA: 0x000414D8 File Offset: 0x0003F6D8
	private void OnActivateDelegate(bool isActive)
	{
		if (base.enabled && this.target != null)
		{
			this.target.enabled = ((!this.inverse) ? isActive : (!isActive));
		}
	}

	// Token: 0x06000F66 RID: 3942 RVA: 0x00041524 File Offset: 0x0003F724
	private void OnActivate(bool isActive)
	{
		if (!this.mUsingDelegates)
		{
			this.OnActivateDelegate(isActive);
		}
	}

	// Token: 0x040008F9 RID: 2297
	public MonoBehaviour target;

	// Token: 0x040008FA RID: 2298
	public bool inverse;

	// Token: 0x040008FB RID: 2299
	private bool mUsingDelegates;
}
