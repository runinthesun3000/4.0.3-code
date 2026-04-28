using System;
using UnityEngine;

// Token: 0x0200003B RID: 59
public class SendNameMessageUp : MonoBehaviour
{
	// Token: 0x060001DD RID: 477 RVA: 0x00008E18 File Offset: 0x00007018
	private void OnTriggerEnter(Collider col)
	{
		if (col.tag == "Player")
		{
			base.transform.root.gameObject.SendMessage(base.gameObject.name);
		}
		else if (col.gameObject.tag == "AI")
		{
			base.transform.root.gameObject.SendMessage(base.gameObject.name + "AI");
		}
	}

	// Token: 0x060001DE RID: 478 RVA: 0x00008EA4 File Offset: 0x000070A4
	private void OnCollisionEnter(Collision col)
	{
		if (col.gameObject.tag == "Player")
		{
			base.transform.root.gameObject.SendMessage(base.gameObject.name);
		}
		else if (col.gameObject.tag == "AI")
		{
			base.transform.root.gameObject.SendMessage(base.gameObject.name + "AI");
		}
	}
}
