using System;
using UnityEngine;

// Token: 0x020001B2 RID: 434
public class SendOnCollisionMessage : MonoBehaviour
{
	// Token: 0x06000A74 RID: 2676 RVA: 0x00041268 File Offset: 0x0003F468
	private void OnTriggerEnter(Collider collider)
	{
		this.SendCollisionMessage(collider.gameObject);
	}

	// Token: 0x06000A75 RID: 2677 RVA: 0x00041278 File Offset: 0x0003F478
	private void OnCollisionEnter(Collision collision)
	{
		this.SendCollisionMessage(collision.gameObject);
	}

	// Token: 0x06000A76 RID: 2678 RVA: 0x00041288 File Offset: 0x0003F488
	private void SendCollisionMessage(GameObject gameObj)
	{
		if (this._receiver == null || this._methodName.Equals(string.Empty))
		{
			return;
		}
		this._receiver.SendMessage(this._methodName, gameObj);
	}

	// Token: 0x04000A6C RID: 2668
	public GameObject _receiver;

	// Token: 0x04000A6D RID: 2669
	public string _methodName = string.Empty;
}
