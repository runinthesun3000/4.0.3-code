using System;
using UnityEngine;

// Token: 0x02000052 RID: 82
public class CameraShake : MonoBehaviour
{
	// Token: 0x0600026D RID: 621 RVA: 0x0000E94C File Offset: 0x0000CB4C
	private void Initialize(DragCameraController newDCC)
	{
		this._dcc = newDCC;
		if (this._dcc != null)
		{
			this._playerCar = this._dcc._playerCar;
			this._playerCarEngine = this._dcc._playerCarEngine;
		}
	}

	// Token: 0x0600026E RID: 622 RVA: 0x0000E994 File Offset: 0x0000CB94
	private void Update()
	{
		if (this._dcc != null && this._enabled)
		{
			this.timer += Time.deltaTime * 3.14159274f * this._damping;
			this._speedMultiplier = Mathf.Clamp01((this._playerCarEngine.Speed - this._minSpeedThreshold) / (this._maxSpeedThreshold - this._minSpeedThreshold));
			this._maxRandomRange = this._speedMultiplier;
			if (this.timer > 3.14159274f)
			{
				this.SetDamping();
				this.SetNewTargetPosition();
				this.SetNewTargetRotation();
				this.timer += -3.14159274f;
			}
			else
			{
				base.transform.localPosition = Vector3.Lerp(base.transform.localPosition, this._newTargetPosition, Time.deltaTime * this._damping);
				base.transform.localRotation = Quaternion.Lerp(base.transform.localRotation, Quaternion.Euler(this._newTargetRotation), Time.deltaTime * this._damping);
			}
		}
	}

	// Token: 0x0600026F RID: 623 RVA: 0x0000EAAC File Offset: 0x0000CCAC
	private void SetNewTargetPosition()
	{
		if (this._newTargetPosition.y > 0f)
		{
			this._newTargetPosition = global::UnityEngine.Random.insideUnitSphere * this._maxRandomRange * this._maxAmplitude;
			this._newTargetPosition = new Vector3(this._newTargetPosition.x * 0f, Mathf.Abs(this._newTargetPosition.y) * 1.25f, 0f);
		}
		else
		{
			this._newTargetPosition = global::UnityEngine.Random.insideUnitSphere * this._maxRandomRange * this._maxAmplitude;
			this._newTargetPosition = new Vector3(this._newTargetPosition.x * 0f, -Mathf.Abs(this._newTargetPosition.y) * 1.25f, 0f);
		}
	}

	// Token: 0x06000270 RID: 624 RVA: 0x0000EB84 File Offset: 0x0000CD84
	private void SetNewTargetRotation()
	{
		this._newTargetRotation = new Vector3(global::UnityEngine.Random.Range(-this._maxRandomRange * this._maxRotation, this._maxRandomRange * this._maxRotation), global::UnityEngine.Random.Range(-this._maxRandomRange * this._maxRotation, this._maxRandomRange * this._maxRotation) * 0f, 0f);
	}

	// Token: 0x06000271 RID: 625 RVA: 0x0000EBE8 File Offset: 0x0000CDE8
	private void SetDamping()
	{
		this._damping = Mathf.Lerp(this._minDamping, this._maxDamping, this._speedMultiplier) + global::UnityEngine.Random.Range(-2.5f, 2.5f);
	}

	// Token: 0x06000272 RID: 626 RVA: 0x0000EC18 File Offset: 0x0000CE18
	public void Enable(bool isEnabled)
	{
		this._enabled = isEnabled;
	}

	// Token: 0x040001CC RID: 460
	private DragCameraController _dcc;

	// Token: 0x040001CD RID: 461
	private GameObject _playerCar;

	// Token: 0x040001CE RID: 462
	public CarEngine _playerCarEngine;

	// Token: 0x040001CF RID: 463
	private float _maxAmplitude;

	// Token: 0x040001D0 RID: 464
	private float _maxRotation = 0.75f;

	// Token: 0x040001D1 RID: 465
	private float _minDamping = 7.5f;

	// Token: 0x040001D2 RID: 466
	private float _maxDamping = 12.5f;

	// Token: 0x040001D3 RID: 467
	private float _minSpeedThreshold = 10f;

	// Token: 0x040001D4 RID: 468
	private float _maxSpeedThreshold = 50f;

	// Token: 0x040001D5 RID: 469
	private float _damping = 0.5f;

	// Token: 0x040001D6 RID: 470
	private Vector3 _newTargetPosition = Vector3.zero;

	// Token: 0x040001D7 RID: 471
	private Vector3 _newTargetRotation = Vector3.zero;

	// Token: 0x040001D8 RID: 472
	private float timer;

	// Token: 0x040001D9 RID: 473
	private float _speedMultiplier;

	// Token: 0x040001DA RID: 474
	private float _maxRandomRange;

	// Token: 0x040001DB RID: 475
	private bool _enabled = true;
}
