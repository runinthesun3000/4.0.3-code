using System;
using UnityEngine;

// Token: 0x020001E1 RID: 481
[AddComponentMenu("NGUI/Examples/Item Attachment Point")]
public class InvAttachmentPoint : MonoBehaviour
{
	// Token: 0x06000EA8 RID: 3752 RVA: 0x0003D6B8 File Offset: 0x0003B8B8
	public GameObject Attach(GameObject prefab)
	{
		if (this.mPrefab != prefab)
		{
			this.mPrefab = prefab;
			if (this.mChild != null)
			{
				global::UnityEngine.Object.Destroy(this.mChild);
			}
			if (this.mPrefab != null)
			{
				Transform transform = base.transform;
				this.mChild = global::UnityEngine.Object.Instantiate(this.mPrefab, transform.position, transform.rotation) as GameObject;
				Transform transform2 = this.mChild.transform;
				transform2.parent = transform;
				transform2.localPosition = Vector3.zero;
				transform2.localRotation = Quaternion.identity;
				transform2.localScale = Vector3.one;
			}
		}
		return this.mChild;
	}

	// Token: 0x0400080C RID: 2060
	public InvBaseItem.Slot slot;

	// Token: 0x0400080D RID: 2061
	private GameObject mPrefab;

	// Token: 0x0400080E RID: 2062
	private GameObject mChild;
}
