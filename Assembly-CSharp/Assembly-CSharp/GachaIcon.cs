using System;
using System.Collections;
using System.Collections.Generic;
using EB;
using UnityEngine;

// Token: 0x0200026F RID: 623
public class GachaIcon : MonoBehaviour
{
	// Token: 0x060010E8 RID: 4328 RVA: 0x00066C64 File Offset: 0x00064E64
	public void DisplayIcons(string group, List<GachaIcon.Icon> icons, GachaIcon.Type type)
	{
		this.displayIcons = icons;
		this.resetAnimations = true;
		Coroutines.NextFrame(SafeAction.Wrap(this, delegate
		{
			this.resetAnimations = false;
			int stillLoading = icons.Count;
			this.ReleaseTextures();
			Coroutines.NextFrame(SafeAction.Wrap(this, delegate
			{
				this.textures = new Dictionary<string, Texture2D>();
				for (int i = 0; i < icons.Count; i++)
				{
					string path = icons[i].iconPath;
					if (this.textures.ContainsKey(path))
					{
						stillLoading--;
						if (stillLoading < 1)
						{
							NGUITools.SetActive(this.textureAnimContainer, true);
							this.StartCoroutine(this.AnimateIcons(type));
						}
					}
					else
					{
						this.textures[path] = null;
						TexturePoolManager.Instance.LoadTexture(path, this, SafeAction.Wrap<Texture2D>(this, delegate(Texture2D t)
						{
							stillLoading--;
							this.textures[path] = t;
							if (stillLoading < 1)
							{
								NGUITools.SetActive(this.textureAnimContainer, true);
								this.StartCoroutine(this.AnimateIcons(type));
							}
						}));
					}
				}
			}));
		}));
	}

	// Token: 0x060010E9 RID: 4329 RVA: 0x00066CB8 File Offset: 0x00064EB8
	public void SetIconTint(Color c)
	{
		this.icon.color = c;
	}

	// Token: 0x060010EA RID: 4330 RVA: 0x00066CC8 File Offset: 0x00064EC8
	public void SetNameColors(Color car, Color other)
	{
		this.carNameColor = car;
		this.otherNameColor = other;
	}

	// Token: 0x060010EB RID: 4331 RVA: 0x00066CD8 File Offset: 0x00064ED8
	private void Awake()
	{
		GameObject objectExactMatch = Util.GetObjectExactMatch(base.gameObject, "Texture");
		this.icon = Util.FindComponent<UITexture>(objectExactMatch);
		GameObject objectExactMatch2 = Util.GetObjectExactMatch(base.gameObject, "TextureCar");
		this.carIcon = Util.FindComponent<UITexture>(objectExactMatch2);
		this.carOnlyElements = new List<GameObject>();
		this.carOnlyElements.Add(Util.GetObjectExactMatch(base.gameObject, "0 - Underlay"));
		this.carOnlyElements.Add(Util.GetObjectExactMatch(base.gameObject, "2 - Overlay"));
		this.textureAnimContainer = Util.GetObjectExactMatch(base.gameObject, "TextureAnim");
		this.iconAnim = Util.FindComponent<Animation>(this.textureAnimContainer);
		this.audioEmitter = Util.FindComponent<AudioEmitter>(base.gameObject);
		this.carNameLabel = Util.GetObjectExactMatch(base.gameObject, "GachaCarNameLabel").GetComponent<UILabel>();
		this.otherLabel = Util.GetObjectExactMatch(base.gameObject, "GachaOtherNameLabel").GetComponent<UILabel>();
		this.carNameLabel.text = string.Empty;
		this.carNameLabel.alpha = 0f;
		this.otherLabel.text = string.Empty;
		this.otherLabel.alpha = 0f;
		NGUITools.SetActive(this.textureAnimContainer, false);
	}

	// Token: 0x060010EC RID: 4332 RVA: 0x00066E1C File Offset: 0x0006501C
	private void OnDestroy()
	{
		base.StopAllCoroutines();
		this.ReleaseTextures();
		this.forceExit = true;
	}

	// Token: 0x060010ED RID: 4333 RVA: 0x00066E34 File Offset: 0x00065034
	private IEnumerator AnimateIcons(GachaIcon.Type type)
	{
		int iconIdx = 0;
		while (iconIdx < this.displayIcons.Count && !this.forceExit && !this.resetAnimations)
		{
			if (type == GachaIcon.Type.Attractor && this.displayIcons[iconIdx].isCar)
			{
				GachaUI gachaUI = Util.FindComponent<GachaUI>(ScreenManager.Instance.FindScreen("GachaUI", true).gameObject);
				gachaUI.UpdatePILabels(this.displayIcons[iconIdx].iconPath);
			}
			if (this.forceExit)
			{
				yield break;
			}
			bool isCar = this.displayIcons[iconIdx].isCar;
			NGUITools.SetActive(this.icon.gameObject, !isCar);
			NGUITools.SetActive(this.carIcon.gameObject, isCar);
			foreach (GameObject go in this.carOnlyElements)
			{
				NGUITools.SetActive(go, isCar);
			}
			if (this.displayIcons[iconIdx].isElite)
			{
				TexturePoolManager.Instance.LoadTexture("ui_misc/Elite_badge", this, new global::EB.Action<Texture2D>(this.OnEliteIconLoaded));
			}
			else if (isCar)
			{
				TexturePoolManager.Instance.LoadTexture("ui_gacha/car_keys", this, new global::EB.Action<Texture2D>(this.OnCarKeysLoaded));
			}
			this.carNameLabel.color = this.carNameColor;
			this.otherLabel.color = this.otherNameColor;
			string path = this.displayIcons[iconIdx].iconPath;
			if (this.textures.ContainsKey(path))
			{
				Texture2D tex = this.textures[path];
				this.icon.mainTexture = tex;
				this.carIcon.mainTexture = tex;
			}
			if (this.carNameLabel.text != null)
			{
				this.carNameLabel.text = string.Empty;
			}
			if (this.otherLabel.text != null)
			{
				this.otherLabel.text = string.Empty;
			}
			if (isCar && this.carNameLabel != null)
			{
				this.carNameLabel.text = this.displayIcons[iconIdx].name;
			}
			else if (this.otherLabel != null)
			{
				this.otherLabel.text = this.displayIcons[iconIdx].name;
			}
			if (isCar && path.EndsWith("_large"))
			{
				this.icon.transform.localScale = new Vector3(256f, 128f, 1f);
				this.carIcon.transform.localScale = this.icon.transform.localScale;
			}
			else
			{
				this.icon.MakePixelPerfect();
				this.carIcon.MakePixelPerfect();
			}
			if (this.playTickSounds)
			{
				this.audioEmitter.Play(this.tickAudioEvent);
			}
			if (this.iconAnim == null)
			{
				yield break;
			}
			float fadeSpeed = 1f / this.displayIcons[iconIdx].fadeTime;
			if (type == GachaIcon.Type.Spinner || type == GachaIcon.Type.Attractor)
			{
				this.iconAnim.Play("IconAnimIn");
				this.iconAnim["IconAnimIn"].normalizedSpeed = fadeSpeed;
			}
			else if (type == GachaIcon.Type.Scroller)
			{
				this.iconAnim.Play("IconAnimIn2");
				this.iconAnim["IconAnimIn2"].normalizedSpeed = fadeSpeed;
			}
			while (this.iconAnim.isPlaying && !this.forceExit && !this.resetAnimations)
			{
				if (this.carNameLabel != null)
				{
					this.carNameLabel.alpha = this.icon.alpha;
				}
				if (this.otherLabel != null)
				{
					this.otherLabel.alpha = this.icon.alpha;
				}
				yield return null;
			}
			if (this.icon.alpha != 1f)
			{
				this.icon.alpha = 1f;
				this.carIcon.alpha = 1f;
			}
			float t = 0f;
			float maxT = 0f;
			if (this.displayIcons != null && this.displayIcons.Count > iconIdx)
			{
				maxT = this.displayIcons[iconIdx].displayTime;
			}
			while (maxT > 0f && t < maxT && !this.forceExit && !this.resetAnimations)
			{
				if (!this.paused)
				{
					t += global::UnityEngine.Time.deltaTime;
				}
				yield return null;
			}
			if (iconIdx < this.displayIcons.Count - 1 || this.fadeOutLast)
			{
				if (this.iconAnim == null)
				{
					yield break;
				}
				if (type == GachaIcon.Type.Spinner || type == GachaIcon.Type.Attractor)
				{
					this.iconAnim.Play("IconAnimOut");
					this.iconAnim["IconAnimOut"].normalizedSpeed = fadeSpeed;
				}
				else if (type == GachaIcon.Type.Scroller)
				{
					this.iconAnim.Play("IconAnimOut2");
					this.iconAnim["IconAnimOut2"].normalizedSpeed = fadeSpeed;
				}
				while (this.iconAnim.isPlaying && !this.forceExit && !this.resetAnimations)
				{
					if (this.carNameLabel != null)
					{
						this.carNameLabel.alpha = this.icon.alpha;
					}
					if (this.otherLabel != null)
					{
						this.otherLabel.alpha = this.icon.alpha;
					}
					yield return null;
				}
			}
			iconIdx++;
		}
		if (!this.forceExit && !this.resetAnimations && this.animationCompleteCb != null)
		{
			this.animationCompleteCb();
		}
		yield break;
	}

	// Token: 0x060010EE RID: 4334 RVA: 0x00066E60 File Offset: 0x00065060
	private void OnEliteIconLoaded(Texture2D texture)
	{
		UITexture component = Util.GetObjectExactMatch(base.gameObject, "CarKeys").GetComponent<UITexture>();
		if (texture != null)
		{
			component.mainTexture = texture;
			this.textures["ui_misc/Elite_badge"] = texture;
			component.gameObject.transform.localScale = new Vector3(65f, 65f, 1f);
		}
	}

	// Token: 0x060010EF RID: 4335 RVA: 0x00066ECC File Offset: 0x000650CC
	private void OnCarKeysLoaded(Texture2D texture)
	{
		UITexture component = Util.GetObjectExactMatch(base.gameObject, "CarKeys").GetComponent<UITexture>();
		if (texture != null)
		{
			component.mainTexture = texture;
			this.textures["ui_gacha/car_keys"] = texture;
			component.gameObject.transform.localScale = new Vector3(40f, 80f, 1f);
		}
	}

	// Token: 0x060010F0 RID: 4336 RVA: 0x00066F38 File Offset: 0x00065138
	private void ReleaseTextures()
	{
		if (this.textures == null)
		{
			return;
		}
		foreach (KeyValuePair<string, Texture2D> keyValuePair in this.textures)
		{
			TexturePoolManager.Instance.ReleaseTexture(keyValuePair.Key);
		}
		this.textures = null;
	}

	// Token: 0x040010DA RID: 4314
	public AudioEvent tickAudioEvent;

	// Token: 0x040010DB RID: 4315
	public bool forceExit;

	// Token: 0x040010DC RID: 4316
	public bool playTickSounds = true;

	// Token: 0x040010DD RID: 4317
	public bool fadeOutLast;

	// Token: 0x040010DE RID: 4318
	public bool paused;

	// Token: 0x040010DF RID: 4319
	public global::EB.Action animationCompleteCb;

	// Token: 0x040010E0 RID: 4320
	private UITexture icon;

	// Token: 0x040010E1 RID: 4321
	private UITexture carIcon;

	// Token: 0x040010E2 RID: 4322
	private Animation iconAnim;

	// Token: 0x040010E3 RID: 4323
	private Animation descriptionTextAnim;

	// Token: 0x040010E4 RID: 4324
	private List<GachaIcon.Icon> displayIcons;

	// Token: 0x040010E5 RID: 4325
	private Dictionary<string, Texture2D> textures;

	// Token: 0x040010E6 RID: 4326
	private AudioEmitter audioEmitter;

	// Token: 0x040010E7 RID: 4327
	private bool resetAnimations;

	// Token: 0x040010E8 RID: 4328
	private List<GameObject> carOnlyElements;

	// Token: 0x040010E9 RID: 4329
	private UILabel carNameLabel;

	// Token: 0x040010EA RID: 4330
	private UILabel otherLabel;

	// Token: 0x040010EB RID: 4331
	private Color carNameColor;

	// Token: 0x040010EC RID: 4332
	private Color otherNameColor;

	// Token: 0x040010ED RID: 4333
	private GameObject textureAnimContainer;

	// Token: 0x02000270 RID: 624
	public class Icon
	{
		// Token: 0x060010F1 RID: 4337 RVA: 0x00066FBC File Offset: 0x000651BC
		public Icon(string path, float duration, float fadeTime, string name, bool isCar, bool isElite = false)
		{
			this.iconPath = path;
			this.displayTime = duration;
			this.fadeTime = fadeTime;
			this.name = name;
			this.isCar = isCar;
			this.isElite = isElite;
		}

		// Token: 0x040010EE RID: 4334
		public string iconPath;

		// Token: 0x040010EF RID: 4335
		public float displayTime;

		// Token: 0x040010F0 RID: 4336
		public float fadeTime;

		// Token: 0x040010F1 RID: 4337
		public string name;

		// Token: 0x040010F2 RID: 4338
		public bool isCar;

		// Token: 0x040010F3 RID: 4339
		public bool isElite;
	}

	// Token: 0x02000271 RID: 625
	public enum Type
	{
		// Token: 0x040010F5 RID: 4341
		Scroller,
		// Token: 0x040010F6 RID: 4342
		Spinner,
		// Token: 0x040010F7 RID: 4343
		Attractor
	}
}
