using System;
using System.Collections;
using EB;
using UnityEngine;

// Token: 0x02000213 RID: 531
public class MoviePlayer : MonoBehaviour
{
	// Token: 0x17000250 RID: 592
	// (get) Token: 0x06000DCF RID: 3535 RVA: 0x000516E8 File Offset: 0x0004F8E8
	public static MoviePlayer Instance
	{
		get
		{
			return MoviePlayer._this;
		}
	}

	// Token: 0x17000251 RID: 593
	// (get) Token: 0x06000DD1 RID: 3537 RVA: 0x000516F8 File Offset: 0x0004F8F8
	// (set) Token: 0x06000DD0 RID: 3536 RVA: 0x000516F0 File Offset: 0x0004F8F0
	public static bool IsPlaying { get; set; }

	// Token: 0x06000DD2 RID: 3538 RVA: 0x00051700 File Offset: 0x0004F900
	private void Awake()
	{
		MoviePlayer._this = this;
		base.useGUILayout = false;
		if (base.audio == null)
		{
			base.gameObject.AddComponent<AudioSource>();
		}
	}

	// Token: 0x06000DD3 RID: 3539 RVA: 0x00051738 File Offset: 0x0004F938
	public void Play(string name, global::EB.Action onComplete)
	{
		base.enabled = true;
		base.StartCoroutine(this.DoPlay(name, delegate
		{
			if (onComplete != null)
			{
				onComplete();
			}
		}));
		MoviePlayer.IsPlaying = true;
	}

	// Token: 0x06000DD4 RID: 3540 RVA: 0x0005177C File Offset: 0x0004F97C
	private IEnumerator DoPlay(string name, global::EB.Action onComplete)
	{
		MoviePlayer.IsPlaying = false;
		onComplete();
		yield break;
	}

	// Token: 0x04000CB2 RID: 3250
	private static MoviePlayer _this;
}
