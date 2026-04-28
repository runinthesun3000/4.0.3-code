using System;
using UnityEngine;

// Token: 0x0200004E RID: 78
public class Faux3D : MonoBehaviour
{
	// Token: 0x06000256 RID: 598 RVA: 0x0000E148 File Offset: 0x0000C348
	private void Awake()
	{
		this._audioEmitter = base.gameObject.AddComponent<AudioEmitter>();
		this._audioEmitter.m_PlayMode = AudioEmitter.PlayMode.Stack;
		this._audioEmitter.m_AudioEvent = this._sound;
		this._audioEmitter.m_PlayAtStart = true;
	}

	// Token: 0x06000257 RID: 599 RVA: 0x0000E190 File Offset: 0x0000C390
	private void Update()
	{
		if (this._audioListenerObject != null)
		{
			float num = Vector3.Distance(this._audioListenerObject.transform.position, base.transform.position);
			float num2 = 1f - (Mathf.Clamp(num, this._rmin, this._rmax) - this._rmin) / (this._rmax - this._rmin);
			num2 = num2 * (this._vmax - this._vmin) + this._vmin;
			this._audioEmitter.SetVolumeScalar(num2);
		}
		else
		{
			this.AcquireAudioListener();
		}
	}

	// Token: 0x06000258 RID: 600 RVA: 0x0000E22C File Offset: 0x0000C42C
	private void AcquireAudioListener()
	{
		GameObject gameObject = GameObject.FindGameObjectWithTag(this._audioListenerTag);
		if (gameObject != null)
		{
			this._audioListenerObject = gameObject;
		}
	}

	// Token: 0x040001B7 RID: 439
	public AudioEvent _sound;

	// Token: 0x040001B8 RID: 440
	public float _rmin;

	// Token: 0x040001B9 RID: 441
	public float _rmax = 100f;

	// Token: 0x040001BA RID: 442
	public float _vmin;

	// Token: 0x040001BB RID: 443
	public float _vmax = 1f;

	// Token: 0x040001BC RID: 444
	public string _audioListenerTag = "DirectorCamera";

	// Token: 0x040001BD RID: 445
	private AudioEmitter _audioEmitter;

	// Token: 0x040001BE RID: 446
	private GameObject _audioListenerObject;
}
