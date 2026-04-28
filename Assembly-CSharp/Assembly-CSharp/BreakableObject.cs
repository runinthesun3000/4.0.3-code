using System;
using System.Collections;
using EB;
using UnityEngine;

// Token: 0x02000041 RID: 65
public class BreakableObject : MonoBehaviour
{
	// Token: 0x0600021C RID: 540 RVA: 0x0000CFB4 File Offset: 0x0000B1B4
	private void Start()
	{
		if (base.collider == null)
		{
			global::EB.Debug.LogWarning(base.gameObject.name + " is missing a collider. You should probably add one!", new object[0]);
		}
		else
		{
			base.collider.isTrigger = true;
		}
	}

	// Token: 0x0600021D RID: 541 RVA: 0x0000D004 File Offset: 0x0000B204
	private void Update()
	{
		if (Input.GetKeyDown(KeyCode.B))
		{
			this.Break();
		}
	}

	// Token: 0x0600021E RID: 542 RVA: 0x0000D018 File Offset: 0x0000B218
	private void Break()
	{
		this._hasBroken = true;
		base.collider.enabled = false;
		foreach (BreakableObject.BreakableObjectPiece breakableObjectPiece in this._objects)
		{
			if (breakableObjectPiece._gameObject.renderer != null)
			{
				breakableObjectPiece._gameObject.renderer.enabled = breakableObjectPiece._rendererOn;
			}
			if (breakableObjectPiece._usesRigidbody)
			{
				breakableObjectPiece._gameObject.AddComponent<Rigidbody>();
				if (breakableObjectPiece._usesGravity)
				{
					breakableObjectPiece._gameObject.rigidbody.useGravity = true;
				}
				if (breakableObjectPiece._mass != 0f)
				{
					breakableObjectPiece._gameObject.rigidbody.mass = breakableObjectPiece._mass;
				}
				if (breakableObjectPiece._randomSpeed)
				{
					breakableObjectPiece._gameObject.rigidbody.velocity = new Vector3(global::UnityEngine.Random.Range(breakableObjectPiece._minRandomSpeed.x, breakableObjectPiece._maxRandomSpeed.x), global::UnityEngine.Random.Range(breakableObjectPiece._minRandomSpeed.y, breakableObjectPiece._maxRandomSpeed.y), global::UnityEngine.Random.Range(breakableObjectPiece._minRandomSpeed.z, breakableObjectPiece._maxRandomSpeed.z));
				}
				else
				{
					breakableObjectPiece._gameObject.rigidbody.velocity = breakableObjectPiece._setSpeed;
				}
				if (breakableObjectPiece._randomTorque)
				{
					breakableObjectPiece._gameObject.rigidbody.angularVelocity = new Vector3(global::UnityEngine.Random.Range(breakableObjectPiece._minRandomTorque.x, breakableObjectPiece._maxRandomTorque.x), global::UnityEngine.Random.Range(breakableObjectPiece._minRandomTorque.y, breakableObjectPiece._maxRandomTorque.y), global::UnityEngine.Random.Range(breakableObjectPiece._minRandomTorque.z, breakableObjectPiece._maxRandomTorque.z));
				}
				else
				{
					breakableObjectPiece._gameObject.rigidbody.angularVelocity = breakableObjectPiece._setTorque;
				}
			}
			if (breakableObjectPiece._particleSystem != null)
			{
				breakableObjectPiece._particleSystem.Play();
			}
		}
	}

	// Token: 0x0600021F RID: 543 RVA: 0x0000D210 File Offset: 0x0000B410
	private IEnumerator WaitToDestroy()
	{
		yield return new WaitForSeconds(1f);
		foreach (BreakableObject.BreakableObjectPiece bop in this._objects)
		{
			NGUITools.SetActive(bop._gameObject, false);
		}
		yield break;
	}

	// Token: 0x06000220 RID: 544 RVA: 0x0000D22C File Offset: 0x0000B42C
	private void OnTriggerEnter(Collider col)
	{
		if ((col.tag == "Player" || col.tag == "AI") && !this._hasBroken)
		{
			this.Break();
		}
	}

	// Token: 0x04000155 RID: 341
	public BreakableObject.BreakableObjectPiece[] _objects;

	// Token: 0x04000156 RID: 342
	private bool _hasBroken;

	// Token: 0x02000042 RID: 66
	[global::System.Serializable]
	public class BreakableObjectPiece
	{
		// Token: 0x04000157 RID: 343
		public GameObject _gameObject;

		// Token: 0x04000158 RID: 344
		public bool _rendererOn;

		// Token: 0x04000159 RID: 345
		public bool _usesRigidbody;

		// Token: 0x0400015A RID: 346
		public bool _usesGravity;

		// Token: 0x0400015B RID: 347
		public float _mass;

		// Token: 0x0400015C RID: 348
		public bool _randomSpeed;

		// Token: 0x0400015D RID: 349
		public Vector3 _minRandomSpeed;

		// Token: 0x0400015E RID: 350
		public Vector3 _maxRandomSpeed;

		// Token: 0x0400015F RID: 351
		public Vector3 _setSpeed;

		// Token: 0x04000160 RID: 352
		public bool _randomTorque;

		// Token: 0x04000161 RID: 353
		public Vector3 _minRandomTorque;

		// Token: 0x04000162 RID: 354
		public Vector3 _maxRandomTorque;

		// Token: 0x04000163 RID: 355
		public Vector3 _setTorque;

		// Token: 0x04000164 RID: 356
		public ParticleSystem _particleSystem;
	}
}
