using System;
using UnityEngine;

// Token: 0x02000201 RID: 513
[AddComponentMenu("NGUI/Interaction/Button Activate")]
public class UIButtonActivate : MonoBehaviour
{
	// Token: 0x06000F11 RID: 3857 RVA: 0x0003F958 File Offset: 0x0003DB58
	private void OnClick()
	{
		if (this.target != null)
		{
			NGUITools.SetActive(this.target, this.state);
		}
	}

	// Token: 0x04000892 RID: 2194
	public GameObject target;

	// Token: 0x04000893 RID: 2195
	public bool state = true;
}
