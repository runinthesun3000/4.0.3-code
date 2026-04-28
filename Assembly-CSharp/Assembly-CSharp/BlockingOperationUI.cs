using System;
using EB;
using UnityEngine;

// Token: 0x02000251 RID: 593
public class BlockingOperationUI : MonoBehaviour
{
	// Token: 0x06000FC0 RID: 4032 RVA: 0x0005EA50 File Offset: 0x0005CC50
	public void SetParameters(string title, string description, bool displayFader = true, bool displayInfo = true)
	{
		UIUtils.SetLabelContents(base.gameObject, "LabelTitle", title);
		UIUtils.SetLabelContents(base.gameObject, "LabelDesc", description);
		GameObject objectExactMatch = Util.GetObjectExactMatch(base.gameObject, "fader");
		if (objectExactMatch != null)
		{
			NGUITools.SetActive(objectExactMatch, displayFader);
		}
		if (!displayInfo)
		{
			GameObject objectExactMatch2 = Util.GetObjectExactMatch(base.gameObject, "bg");
			GameObject objectExactMatch3 = Util.GetObjectExactMatch(base.gameObject, "LabelDesc");
			GameObject objectExactMatch4 = Util.GetObjectExactMatch(base.gameObject, "LabelTitle");
			if (objectExactMatch2 != null)
			{
				NGUITools.SetActive(objectExactMatch2, displayInfo);
			}
			if (objectExactMatch3 != null)
			{
				NGUITools.SetActive(objectExactMatch3, displayInfo);
			}
			if (objectExactMatch4 != null)
			{
				objectExactMatch4.transform.localPosition = new Vector3(objectExactMatch4.transform.localPosition.x, 0f, objectExactMatch4.transform.localPosition.z);
			}
		}
	}
}
