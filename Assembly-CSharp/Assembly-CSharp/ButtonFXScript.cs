using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x0200032C RID: 812
public class ButtonFXScript : MonoBehaviour
{
	// Token: 0x0600187D RID: 6269 RVA: 0x000A706C File Offset: 0x000A526C
	private void Awake()
	{
		if (this.glares == null || this.glares.Length == 0)
		{
			base.enabled = false;
			return;
		}
		List<GameObject> list = new List<GameObject>();
		foreach (GameObject gameObject in this.glares)
		{
			if (null != gameObject)
			{
				list.Add(gameObject);
			}
		}
		this._internalGlares = list.ToArray();
		if (this._internalGlares.Length == 0)
		{
			base.enabled = false;
			return;
		}
		this.EnableShaders(true);
	}

	// Token: 0x0600187E RID: 6270 RVA: 0x000A70FC File Offset: 0x000A52FC
	private void EnableShaders(bool bEnable)
	{
		foreach (GameObject gameObject in this._internalGlares)
		{
			gameObject.renderer.enabled = bEnable;
		}
	}

	// Token: 0x0600187F RID: 6271 RVA: 0x000A7134 File Offset: 0x000A5334
	private void Update()
	{
		if (!this.delayActive)
		{
			this.currentTimer += Time.deltaTime;
			foreach (GameObject gameObject in this._internalGlares)
			{
				gameObject.renderer.material.SetFloat(this.shaderSpeedName, this.currentTimer);
			}
			if (this.currentTimer >= 1f)
			{
				this.currentTimer = 0f;
				this.EnableShaders(false);
				this.delayActive = true;
			}
		}
		else
		{
			this.delayTimer += Time.deltaTime;
			if (this.delayTimer >= this.timeBetweenEffect)
			{
				this.EnableShaders(true);
				this.delayTimer = 0f;
				this.delayActive = false;
			}
		}
	}

	// Token: 0x04001936 RID: 6454
	public float timeBetweenEffect = 2f;

	// Token: 0x04001937 RID: 6455
	public float currentTimer;

	// Token: 0x04001938 RID: 6456
	public float delayTimer;

	// Token: 0x04001939 RID: 6457
	public GameObject[] glares;

	// Token: 0x0400193A RID: 6458
	public string shaderSpeedName = "_Speed0";

	// Token: 0x0400193B RID: 6459
	private bool delayActive;

	// Token: 0x0400193C RID: 6460
	private GameObject[] _internalGlares;
}
