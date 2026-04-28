using System;
using EB;
using UnityEngine;

// Token: 0x02000048 RID: 72
public class UVScroll : MonoBehaviour
{
	// Token: 0x06000236 RID: 566 RVA: 0x0000D9A4 File Offset: 0x0000BBA4
	private void Start()
	{
		if (base.renderer != null)
		{
			this._mat = base.renderer.material;
		}
		else
		{
			global::EB.Debug.Log("OBJECT HAS NO RENDERER!", new object[0]);
		}
		GameObject gameObject = GameObject.Find("LOCATOR_PLAYER");
		if (gameObject != null)
		{
			this._playerCar = gameObject.GetComponentInChildren<CarEngine>();
		}
	}

	// Token: 0x06000237 RID: 567 RVA: 0x0000DA0C File Offset: 0x0000BC0C
	private void Update()
	{
		if (this._mat != null && this._playerCar != null && !this._paused && this._playerCar.EngineOn)
		{
			this._mat.mainTextureOffset += new Vector2(this._animSpeedX * global::UnityEngine.Time.deltaTime, this._animSpeedY * global::UnityEngine.Time.deltaTime);
		}
	}

	// Token: 0x06000238 RID: 568 RVA: 0x0000DA8C File Offset: 0x0000BC8C
	public void TogglePause(bool paused)
	{
		this._paused = paused;
	}

	// Token: 0x06000239 RID: 569 RVA: 0x0000DA98 File Offset: 0x0000BC98
	public void SetSpeed(Vector2 newSpeed)
	{
		this._animSpeedX = newSpeed.x;
		this._animSpeedY = newSpeed.y;
	}

	// Token: 0x04000191 RID: 401
	public float _animSpeedX = 1f;

	// Token: 0x04000192 RID: 402
	public float _animSpeedY;

	// Token: 0x04000193 RID: 403
	private Material _mat;

	// Token: 0x04000194 RID: 404
	private CarEngine _playerCar;

	// Token: 0x04000195 RID: 405
	private bool _paused;
}
