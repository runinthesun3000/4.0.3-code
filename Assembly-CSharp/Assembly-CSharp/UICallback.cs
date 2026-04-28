using System;
using UnityEngine;

// Token: 0x0200032E RID: 814
[RequireComponent(typeof(Collider))]
[AddComponentMenu("NGUI/UICallback")]
public class UICallback : MonoBehaviour
{
	// Token: 0x06001887 RID: 6279 RVA: 0x000A7438 File Offset: 0x000A5638
	private void OnClick()
	{
		if (this.Target != null)
		{
			this.Target.SendMessage(this.Method, base.gameObject, SendMessageOptions.RequireReceiver);
		}
		else
		{
			base.gameObject.SendMessage(this.Method, base.gameObject, SendMessageOptions.RequireReceiver);
		}
	}

	// Token: 0x0400193F RID: 6463
	public MonoBehaviour Target;

	// Token: 0x04001940 RID: 6464
	public string Method;
}
