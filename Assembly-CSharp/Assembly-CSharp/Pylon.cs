using System;
using System.Collections;
using UnityEngine;

// Token: 0x0200003A RID: 58
public class Pylon : MonoBehaviour
{
	// Token: 0x060001D9 RID: 473 RVA: 0x00008C94 File Offset: 0x00006E94
	private void Start()
	{
		if (Pylon._pylonAudioEvent == null)
		{
			Pylon._pylonAudioEvent = (global::UnityEngine.Object.Instantiate(Resources.Load("Audio/AudioEvent_PHX_TrafficCone")) as GameObject).GetComponent<AudioEvent>();
		}
		base.transform.position = new Vector3(base.transform.position.x, 0.01f, base.transform.position.z);
		base.collider.isTrigger = true;
		base.rigidbody.isKinematic = true;
		base.rigidbody.useGravity = false;
	}

	// Token: 0x060001DA RID: 474 RVA: 0x00008D30 File Offset: 0x00006F30
	private void OnTriggerEnter(Collider col)
	{
		if (col.gameObject.tag == "Player")
		{
			base.rigidbody.isKinematic = false;
			base.rigidbody.useGravity = true;
			base.rigidbody.velocity = new Vector3(0f, 10f, 0f);
			base.rigidbody.AddExplosionForce(100f, col.transform.position, 0f);
			base.rigidbody.AddTorque(new Vector3((float)global::UnityEngine.Random.Range(-100, 100), (float)global::UnityEngine.Random.Range(-100, 100), (float)global::UnityEngine.Random.Range(-100, 100)));
			AudioBridge.Play(Pylon._pylonAudioEvent);
			base.StartCoroutine("WaitToDestroy");
		}
	}

	// Token: 0x060001DB RID: 475 RVA: 0x00008DF4 File Offset: 0x00006FF4
	private IEnumerator WaitToDestroy()
	{
		yield return new WaitForSeconds(0.25f);
		while (base.transform.position.y > 0f)
		{
			yield return new WaitForSeconds(0.1f);
		}
		global::UnityEngine.Object.Destroy(base.gameObject);
		yield break;
	}

	// Token: 0x040000E7 RID: 231
	public static AudioEvent _pylonAudioEvent;

	// Token: 0x040000E8 RID: 232
	private Vector3 origPosition;

	// Token: 0x040000E9 RID: 233
	private Vector3 origRotation;
}
