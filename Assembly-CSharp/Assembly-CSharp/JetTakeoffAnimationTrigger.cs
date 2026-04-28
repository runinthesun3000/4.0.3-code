using System;
using EB;
using EB.Sequence;
using UnityEngine;

// Token: 0x020000A5 RID: 165
public class JetTakeoffAnimationTrigger : MonoBehaviour
{
	// Token: 0x0600052A RID: 1322 RVA: 0x00020CF0 File Offset: 0x0001EEF0
	private void OnTriggerEnter(Collider col)
	{
		if (col.transform.root.tag == "Player" && !this._played)
		{
			float num = (float)CarStatsDisplayHelper.Instance.GetPIFromRecipe(Profile.Instance.Recipe);
			this._target = GameObject.Find(this._targetName);
			this._played = true;
			if (this._useDelay)
			{
				this._delay = Mathf.Clamp((1f - Mathf.Clamp01((Mathf.Clamp(num, this._minPI, this._maxPI) - this._minPI) / (this._maxPI - this._minPI))) * this._maxAnimDelay, 0f, this._maxAnimDelay) + 0.01f;
			}
			else if (this._target != null)
			{
				if (this._target.animation.GetClip(this._animationName) != null)
				{
					this._target.animation.Play(this._animationName);
					global::EB.Sequence.Component.Activate(base.gameObject, "OnJetTakeoff", typeof(SequenceEvent_GameEvent));
				}
				else
				{
					global::EB.Debug.LogWarning("Animation: " + this._animationName + " does not exist on object: " + this._targetName, new object[0]);
				}
			}
			else
			{
				global::EB.Debug.LogWarning("Can not find target: " + this._targetName + " to play animation: " + this._animationName, new object[0]);
			}
		}
	}

	// Token: 0x0600052B RID: 1323 RVA: 0x00020E74 File Offset: 0x0001F074
	private void Update()
	{
		if (this._delay > 0f)
		{
			this._delay -= global::UnityEngine.Time.deltaTime;
			if (this._delay <= 0f)
			{
				this._delay = 0f;
				if (this._target != null)
				{
					if (this._target.animation.GetClip(this._animationName) != null)
					{
						this._target.animation.Play(this._animationName);
						global::EB.Sequence.Component.Activate(base.gameObject, "OnJetTakeoff", typeof(SequenceEvent_GameEvent));
					}
					else
					{
						global::EB.Debug.LogWarning("Animation: " + this._animationName + " does not exist on object: " + this._targetName, new object[0]);
					}
				}
				else
				{
					global::EB.Debug.LogWarning("Can not find target: " + this._targetName + " to play animation: " + this._animationName, new object[0]);
				}
			}
		}
	}

	// Token: 0x040004BC RID: 1212
	public string _targetName;

	// Token: 0x040004BD RID: 1213
	public string _animationName;

	// Token: 0x040004BE RID: 1214
	public bool _useDelay;

	// Token: 0x040004BF RID: 1215
	public float _maxAnimDelay;

	// Token: 0x040004C0 RID: 1216
	public float _minPI;

	// Token: 0x040004C1 RID: 1217
	public float _maxPI;

	// Token: 0x040004C2 RID: 1218
	private bool _played;

	// Token: 0x040004C3 RID: 1219
	private GameObject _target;

	// Token: 0x040004C4 RID: 1220
	private float _delay;

	// Token: 0x040004C5 RID: 1221
	private float _timer;
}
