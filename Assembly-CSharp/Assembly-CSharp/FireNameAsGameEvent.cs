using System;
using EB.Sequence;
using UnityEngine;

// Token: 0x020001B1 RID: 433
public class FireNameAsGameEvent : MonoBehaviour
{
	// Token: 0x06000A72 RID: 2674 RVA: 0x000411FC File Offset: 0x0003F3FC
	private void OnTriggerEnter(Collider col)
	{
		if (col.tag == "Player" || col.tag == "FlipCar")
		{
			EB.Sequence.Component.Activate(base.gameObject, base.gameObject.name, typeof(SequenceEvent_GameEvent));
		}
	}
}
