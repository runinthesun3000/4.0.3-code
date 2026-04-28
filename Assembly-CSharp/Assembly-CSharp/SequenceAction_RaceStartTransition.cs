using System;
using System.Collections;
using EB.Sequence;
using EB.Sequence.Runtime;
using UnityEngine;

// Token: 0x020000E8 RID: 232
[MenuItem(Path = "Actions/Race Start Transition")]
public class SequenceAction_RaceStartTransition : EB.Sequence.Runtime.Action
{
	// Token: 0x06000615 RID: 1557 RVA: 0x00025970 File Offset: 0x00023B70
	[Entry]
	public void StartTransition()
	{
		foreach (GameObject gameObject in GameObject.FindGameObjectsWithTag("TrackProxy"))
		{
			if (gameObject.transform.root.name.ToLower().Contains("start") || gameObject.transform.root.name.ToLower().Contains("interior"))
			{
				this._startTrackProxies.Add(gameObject);
			}
			else
			{
				this._nonStartTrackProxies.Add(gameObject);
			}
		}
		this.Activate();
		this._findDC = true;
	}

	// Token: 0x06000616 RID: 1558 RVA: 0x00025A18 File Offset: 0x00023C18
	[Entry]
	public void FlickerEnvironment()
	{
		this._flickering = true;
	}

	// Token: 0x06000617 RID: 1559 RVA: 0x00025A24 File Offset: 0x00023C24
	[Entry]
	public void Finish()
	{
		this.InstantFinish();
	}

	// Token: 0x06000618 RID: 1560 RVA: 0x00025A2C File Offset: 0x00023C2C
	public void InstantFinish()
	{
		this._beginDestruction = false;
		this.ShowEnvironment(true);
		foreach (GameObject gameObject in GameObject.FindGameObjectsWithTag("TrackProxy"))
		{
			global::UnityEngine.Object.Destroy(gameObject);
		}
		this._flickering = false;
		this._fading = false;
		this._finished = true;
		this.Finished.Invoke();
	}

	// Token: 0x06000619 RID: 1561 RVA: 0x00025A90 File Offset: 0x00023C90
	private void ScaleUpTrackProxy()
	{
		foreach (GameObject gameObject in GameObject.FindGameObjectsWithTag("TrackPiece"))
		{
			Transform transform = gameObject.transform.FindChild("3dRoadProxy_buildings");
			if (transform != null)
			{
				AnimateScale.Do(transform.gameObject, EZAnimation.ANIM_MODE.To, Vector3.one, new EZAnimation.Interpolator(EZAnimation.sinusOut), 0.4f, global::UnityEngine.Random.Range(0f, 0.1f), null, null);
			}
		}
	}

	// Token: 0x0600061A RID: 1562 RVA: 0x00025B14 File Offset: 0x00023D14
	private void ShowEnvironment(bool show)
	{
		if (this._directorCamera != null)
		{
			if (show)
			{
				this._directorCamera.cullingMask |= this._layerMaskToggled;
			}
			else
			{
				this._directorCamera.cullingMask &= ~this._layerMaskToggled;
			}
		}
	}

	// Token: 0x0600061B RID: 1563 RVA: 0x00025B70 File Offset: 0x00023D70
	private void SetupCamera()
	{
		GameObject gameObject = GameObject.Find("DC");
		if (gameObject != null)
		{
			this._directorCamera = gameObject.camera;
			this._layerMaskToggled = (1 << LayerMask.NameToLayer("environment")) | (1 << LayerMask.NameToLayer("props")) | (1 << LayerMask.NameToLayer("fx")) | (1 << LayerMask.NameToLayer("light_blooms")) | (1 << LayerMask.NameToLayer("road_decal"));
			this.ShowEnvironment(false);
			this.ScaleUpTrackProxy();
			this._findDC = false;
		}
	}

	// Token: 0x0600061C RID: 1564 RVA: 0x00025C0C File Offset: 0x00023E0C
	public override bool Update()
	{
		if (this._findDC)
		{
			this.SetupCamera();
		}
		else
		{
			if (this._finished)
			{
				this.InstantFinish();
				return false;
			}
			if (this._flickering)
			{
				if (this._flickerCount < this._numFlickers)
				{
					if (this._flickerTime == 0f)
					{
						this._flickerTime = global::UnityEngine.Random.Range(this._minTimeBetweenFlickers, this._maxTimeBetweenFlickers);
					}
					this._timer += Time.deltaTime;
					if (this._timer > this._flickerTime)
					{
						this.ShowEnvironment(this._renderersAreOn);
						this._renderersAreOn = !this._renderersAreOn;
						this._flickerTime = 0f;
						this._timer = 0f;
						this._flickerCount++;
					}
				}
				else
				{
					this._timer = 0f;
					this._flickering = false;
					this._fading = true;
				}
			}
			if (this._fading)
			{
				if (this._timer < this._fadeTime)
				{
					this._timer += Time.deltaTime;
					foreach (object obj in this._startTrackProxies)
					{
						GameObject gameObject = (GameObject)obj;
						float num = 1f - this._timer / this._fadeTime;
						if (gameObject.renderer != null)
						{
							if (gameObject.renderer.material.HasProperty("_TintColor"))
							{
								gameObject.renderer.material.SetColor("_TintColor", new Color(num, num, num, 1f));
							}
						}
						else if (gameObject.GetComponent<MeshRenderer>() != null && gameObject.GetComponent<MeshRenderer>().material.HasProperty("_TintColor"))
						{
							gameObject.GetComponent<MeshRenderer>().material.SetColor("_TintColor", new Color(num, num, num, 1f));
						}
					}
				}
				else
				{
					foreach (object obj2 in this._startTrackProxies)
					{
						GameObject gameObject2 = (GameObject)obj2;
						global::UnityEngine.Object.Destroy(gameObject2);
					}
					this._fading = false;
					this._timer = 0f;
					this._beginDestruction = true;
				}
			}
			if (this._beginDestruction)
			{
				if (this.count < this._nonStartTrackProxies.Count)
				{
					global::UnityEngine.Object.Destroy((GameObject)this._nonStartTrackProxies[this.count]);
				}
				this.count++;
				if (this.count == this._nonStartTrackProxies.Count)
				{
					this._finished = true;
				}
			}
		}
		return true;
	}

	// Token: 0x0400058D RID: 1421
	private Camera _directorCamera;

	// Token: 0x0400058E RID: 1422
	private int _layerMaskToggled;

	// Token: 0x0400058F RID: 1423
	private int _flickerCount;

	// Token: 0x04000590 RID: 1424
	private int _numFlickers = 10;

	// Token: 0x04000591 RID: 1425
	private float _flickerTime;

	// Token: 0x04000592 RID: 1426
	private float _minTimeBetweenFlickers = 0.05f;

	// Token: 0x04000593 RID: 1427
	private float _maxTimeBetweenFlickers = 0.05f;

	// Token: 0x04000594 RID: 1428
	private bool _renderersAreOn;

	// Token: 0x04000595 RID: 1429
	private bool _flickering;

	// Token: 0x04000596 RID: 1430
	private Color _startColor = new Color(1f, 1f, 1f, 1f);

	// Token: 0x04000597 RID: 1431
	private Color _endColor = new Color(1f, 1f, 1f, 0f);

	// Token: 0x04000598 RID: 1432
	private float _fadeTime = 0.5f;

	// Token: 0x04000599 RID: 1433
	private bool _fading;

	// Token: 0x0400059A RID: 1434
	private bool _beginDestruction;

	// Token: 0x0400059B RID: 1435
	private ArrayList _nonStartTrackProxies = new ArrayList();

	// Token: 0x0400059C RID: 1436
	private ArrayList _startTrackProxies = new ArrayList();

	// Token: 0x0400059D RID: 1437
	private int count;

	// Token: 0x0400059E RID: 1438
	private float _timer;

	// Token: 0x0400059F RID: 1439
	private bool _finished;

	// Token: 0x040005A0 RID: 1440
	private bool _findDC;

	// Token: 0x040005A1 RID: 1441
	[Trigger]
	public Trigger Finished = new Trigger();
}
