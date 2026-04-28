using System;
using System.Collections;
using System.Collections.Generic;
using EB;
using EB.Sparx;
using UnityEngine;

// Token: 0x020001D5 RID: 469
public class TournamentCarUseTracker : MonoBehaviour, ISaveLoadInterface
{
	// Token: 0x170001DC RID: 476
	// (get) Token: 0x06000B84 RID: 2948 RVA: 0x00045C90 File Offset: 0x00043E90
	// (set) Token: 0x06000B85 RID: 2949 RVA: 0x00045C98 File Offset: 0x00043E98
	public static TournamentCarUseTracker Instance { get; private set; }

	// Token: 0x06000B86 RID: 2950 RVA: 0x00045CA0 File Offset: 0x00043EA0
	public bool IsSetCarProgressInProgress(string carId)
	{
		bool flag = false;
		TournamentCarUseTracker.CarUseInfo carUseInfo = this.carUseInfo.Find((TournamentCarUseTracker.CarUseInfo car) => car.carId == carId);
		if (carUseInfo != null)
		{
			flag = carUseInfo.waitingForServer;
		}
		return flag;
	}

	// Token: 0x06000B87 RID: 2951 RVA: 0x00045CE4 File Offset: 0x00043EE4
	public string GetPrizeForCarProgress(string carId, bool clearPrize = true)
	{
		string text = string.Empty;
		TournamentCarUseTracker.CarUseInfo carUseInfo = this.carUseInfo.Find((TournamentCarUseTracker.CarUseInfo car) => car.carId == carId);
		if (carUseInfo != null)
		{
			text = carUseInfo.prize;
			if (clearPrize)
			{
				carUseInfo.prize = string.Empty;
			}
		}
		return text;
	}

	// Token: 0x06000B88 RID: 2952 RVA: 0x00045D3C File Offset: 0x00043F3C
	public void SetCarProgress(string carId, int progress)
	{
		CarManager.CarRecord car2 = CarManager.Instance.GetCar(carId, 0);
		if (car2 != null)
		{
			TournamentCarUseTracker.CarUseInfo carUse = this.carUseInfo.Find((TournamentCarUseTracker.CarUseInfo car) => car.carId == carId);
			if (carUse == null)
			{
				carUse = new TournamentCarUseTracker.CarUseInfo(carId, progress);
				this.carUseInfo.Add(carUse);
			}
			carUse.progress = progress;
			Hub.Instance.SaveLoadManager.Save(new ISaveLoadInterface[] { this });
			Request request = Hub.Instance.ApiEndPoint.Get("/trials/setCarProgress");
			request.AddData("car", car2.ToJson());
			request.AddData("tournament", TournamentManager.Instance.Latest.id);
			request.AddData("progress", progress);
			request.AddData("nonce", Nonce.Generate());
			carUse.waitingForServer = true;
			Hub.Instance.ApiEndPoint.Service(request, SafeAction.Wrap<Response>(this, delegate(Response response)
			{
				carUse.waitingForServer = false;
				if (response.sucessful)
				{
					carUse.prize = response.str;
				}
				else
				{
					global::EB.Debug.LogError("Problem setting the car progress on the server", new object[0]);
				}
			}));
		}
		else
		{
			global::EB.Debug.LogError("Couldn't find the car {0}", new object[] { carId });
		}
	}

	// Token: 0x06000B89 RID: 2953 RVA: 0x00045E9C File Offset: 0x0004409C
	public int GetCarProgress(string carId)
	{
		TournamentCarUseTracker.CarUseInfo carUseInfo = this.carUseInfo.Find((TournamentCarUseTracker.CarUseInfo car) => car.carId == carId);
		return (carUseInfo != null) ? carUseInfo.progress : 0;
	}

	// Token: 0x06000B8A RID: 2954 RVA: 0x00045EE0 File Offset: 0x000440E0
	public bool IsCarComplete(string carId)
	{
		int carProgress = this.GetCarProgress(carId);
		int num = 6;
		return carProgress >= num;
	}

	// Token: 0x06000B8B RID: 2955 RVA: 0x00045F00 File Offset: 0x00044100
	private void Awake()
	{
		TournamentCarUseTracker.Instance = this;
		Hub.Instance.SaveLoadManager.Register(this);
	}

	// Token: 0x06000B8C RID: 2956 RVA: 0x00045F18 File Offset: 0x00044118
	public IEnumerator Save(Id userId, Hashtable data)
	{
		if (TournamentManager.Instance.Latest == null || !TournamentManager.Instance.Latest.IsActive())
		{
			yield break;
		}
		data["tourneyId"] = TournamentManager.Instance.Latest.id;
		Hashtable useInfo = new Hashtable();
		foreach (TournamentCarUseTracker.CarUseInfo info in this.carUseInfo)
		{
			useInfo[info.carId] = info.progress;
		}
		data["useInfo"] = useInfo;
		yield break;
	}

	// Token: 0x06000B8D RID: 2957 RVA: 0x00045F44 File Offset: 0x00044144
	public IEnumerator Load(Id userId, Hashtable data)
	{
		while (TournamentManager.Instance.GetLastFetchTime() < 1)
		{
			yield return null;
		}
		this.carUseInfo.Clear();
		string tourneyId = Dot.String("tourneyId", data, null);
		Hashtable useInfo = Dot.Object("useInfo", data, new Hashtable());
		if (TournamentManager.Instance.Latest != null && TournamentManager.Instance.Latest.IsActive() && tourneyId == TournamentManager.Instance.Latest.id)
		{
			global::EB.Debug.Log("TournamentCarUseTracker > Load > Old tourney, load used car info.", new object[0]);
			this._postLoadSaveRequired = false;
			foreach (object obj in useInfo)
			{
				DictionaryEntry entry = (DictionaryEntry)obj;
				TournamentCarUseTracker.CarUseInfo info = new TournamentCarUseTracker.CarUseInfo(entry.Key as string, Convert.ToInt32(entry.Value));
				this.carUseInfo.Add(info);
			}
		}
		else if (useInfo.Count > 0)
		{
			global::EB.Debug.Log("TournamentCarUseTracker > Load > Car info does not match current tourney. Discard.", new object[0]);
			this._postLoadSaveRequired = true;
		}
		else
		{
			this._postLoadSaveRequired = false;
		}
		yield break;
	}

	// Token: 0x06000B8E RID: 2958 RVA: 0x00045F70 File Offset: 0x00044170
	public IEnumerator PostLoad(Id userId)
	{
		yield break;
	}

	// Token: 0x170001DD RID: 477
	// (get) Token: 0x06000B8F RID: 2959 RVA: 0x00045F84 File Offset: 0x00044184
	public string Key
	{
		get
		{
			return "tourneyCarUse";
		}
	}

	// Token: 0x170001DE RID: 478
	// (get) Token: 0x06000B90 RID: 2960 RVA: 0x00045F8C File Offset: 0x0004418C
	public bool PostLoadSaveRequired
	{
		get
		{
			return this._postLoadSaveRequired;
		}
	}

	// Token: 0x04000B19 RID: 2841
	private List<TournamentCarUseTracker.CarUseInfo> carUseInfo = new List<TournamentCarUseTracker.CarUseInfo>();

	// Token: 0x04000B1A RID: 2842
	private bool _postLoadSaveRequired;

	// Token: 0x020001D6 RID: 470
	public class CarUseInfo
	{
		// Token: 0x06000B91 RID: 2961 RVA: 0x00045F94 File Offset: 0x00044194
		public CarUseInfo(string carId, int progress)
		{
			this.carId = carId;
			this.progress = progress;
		}

		// Token: 0x04000B1C RID: 2844
		public string carId;

		// Token: 0x04000B1D RID: 2845
		public int progress;

		// Token: 0x04000B1E RID: 2846
		public bool waitingForServer;

		// Token: 0x04000B1F RID: 2847
		public string prize = string.Empty;
	}
}
