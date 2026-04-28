using System;
using EB.Sequence;
using UnityEngine;

// Token: 0x02000238 RID: 568
public class HeistStartBlock : MonoBehaviour
{
	// Token: 0x06000F22 RID: 3874 RVA: 0x00059E34 File Offset: 0x00058034
	private void OutOfGarage(GameObject carObj)
	{
		if (carObj.transform.root.tag == "Player")
		{
			EB.Sequence.Component.Activate(base.gameObject, "OutOfGarage", typeof(SequenceEvent_GameEvent));
		}
	}
}
