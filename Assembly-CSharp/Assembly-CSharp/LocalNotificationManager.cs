using System;
using System.Collections;
using System.Collections.Generic;
using EB;
using EB.Sparx;
using UnityEngine;

// Token: 0x020001EF RID: 495
public class LocalNotificationManager : MonoBehaviour, ISaveLoadInterface
{
	// Token: 0x170001FE RID: 510
	// (get) Token: 0x06000C4D RID: 3149 RVA: 0x0004A434 File Offset: 0x00048634
	// (set) Token: 0x06000C4E RID: 3150 RVA: 0x0004A43C File Offset: 0x0004863C
	public static LocalNotificationManager Instance { get; private set; }

	// Token: 0x06000C4F RID: 3151 RVA: 0x0004A444 File Offset: 0x00048644
	public void Reset()
	{
		this.notifications = new List<LocalNotificationManager.Notification>();
		this.RefreshNotifications();
	}

	// Token: 0x06000C50 RID: 3152 RVA: 0x0004A458 File Offset: 0x00048658
	public void AddNotification(string localizedNotification, DateTime newFireDate, LocalNotificationManager.NotificationType t)
	{
		LocalNotificationManager.Notification notification = new LocalNotificationManager.Notification();
		notification.alertBody = localizedNotification;
		notification.fireDate = newFireDate;
		notification.notificationType = t;
		this.notifications.Add(notification);
		this.RefreshNotifications();
		this.Save();
	}

	// Token: 0x06000C51 RID: 3153 RVA: 0x0004A49C File Offset: 0x0004869C
	public void RemoveNotifications(LocalNotificationManager.NotificationType t)
	{
		List<LocalNotificationManager.Notification> list = this.notifications.FindAll((LocalNotificationManager.Notification item) => item.notificationType == t);
		foreach (LocalNotificationManager.Notification notification in list)
		{
			this.notifications.Remove(notification);
		}
		if (list.Count > 0)
		{
			this.RefreshNotifications();
			this.Save();
		}
	}

	// Token: 0x06000C52 RID: 3154 RVA: 0x0004A544 File Offset: 0x00048744
	public void RemoveNotifications(string localizedNotification)
	{
		List<LocalNotificationManager.Notification> list = this.notifications.FindAll((LocalNotificationManager.Notification item) => item.alertBody == localizedNotification);
		foreach (LocalNotificationManager.Notification notification in list)
		{
			this.notifications.Remove(notification);
		}
		if (list.Count > 0)
		{
			this.RefreshNotifications();
			this.Save();
		}
	}

	// Token: 0x06000C53 RID: 3155 RVA: 0x0004A5EC File Offset: 0x000487EC
	public void AddUniqueNotification(string localizedNotification, DateTime newFireDate, LocalNotificationManager.NotificationType t)
	{
		this.RemoveNotifications(t);
		this.AddNotification(localizedNotification, newFireDate, t);
	}

	// Token: 0x06000C54 RID: 3156 RVA: 0x0004A600 File Offset: 0x00048800
	private void RefreshNotifications()
	{
		if (this.debugLocalNotifications)
		{
			string text = string.Format("LocalNotificationManager > RefreshNotifications > There are {0} notifications.\n", this.notifications.Count);
			int num = 0;
			foreach (LocalNotificationManager.Notification notification in this.notifications)
			{
				text += string.Format("[{0}] msg:'{1}' Fire:'{2}' Type:'{3}'\n", new object[]
				{
					num,
					notification.alertBody,
					notification.fireDate.ToString(),
					notification.notificationType.ToString()
				});
				num++;
			}
			global::EB.Debug.Log(text, new object[0]);
		}
	}

	// Token: 0x06000C55 RID: 3157 RVA: 0x0004A6E4 File Offset: 0x000488E4
	private void Awake()
	{
		LocalNotificationManager.Instance = this;
		Hub.Instance.SaveLoadManager.Register(this);
	}

	// Token: 0x06000C56 RID: 3158 RVA: 0x0004A6FC File Offset: 0x000488FC
	public Coroutine Save()
	{
		return Hub.Instance.SaveLoadManager.Save(new ISaveLoadInterface[] { this });
	}

	// Token: 0x06000C57 RID: 3159 RVA: 0x0004A718 File Offset: 0x00048918
	public IEnumerator Save(Id userId, Hashtable data)
	{
		data["entries"] = this.notifications.Count;
		for (int i = 0; i < this.notifications.Count; i++)
		{
			Hashtable h = new Hashtable();
			h["alertBody"] = this.notifications[i].alertBody;
			h["fireDate"] = this.notifications[i].fireDate.ToBinary().ToString();
			h["notificationType"] = this.notifications[i].notificationType.ToString();
			data[i.ToString()] = h;
		}
		yield break;
	}

	// Token: 0x06000C58 RID: 3160 RVA: 0x0004A744 File Offset: 0x00048944
	public IEnumerator Load(Id userId, Hashtable data)
	{
		int count = Dot.Integer("entries", data, 0);
		this.notifications = new List<LocalNotificationManager.Notification>();
		for (int i = 0; i < count; i++)
		{
			Hashtable h = Dot.Object(i.ToString(), data, new Hashtable());
			LocalNotificationManager.Notification j = new LocalNotificationManager.Notification();
			j.alertBody = Dot.String("alertBody", h, string.Empty);
			j.fireDate = DateTime.FromBinary(Dot.Long("fireDate", h, 0L));
			j.notificationType = (LocalNotificationManager.NotificationType)((int)Enum.Parse(typeof(LocalNotificationManager.NotificationType), Dot.String("notificationType", h, "None")));
			if (j.IsValid())
			{
				this.notifications.Add(j);
			}
		}
		this.RefreshNotifications();
		yield break;
	}

	// Token: 0x06000C59 RID: 3161 RVA: 0x0004A770 File Offset: 0x00048970
	public IEnumerator PostLoad(Id userId)
	{
		yield break;
	}

	// Token: 0x170001FF RID: 511
	// (get) Token: 0x06000C5A RID: 3162 RVA: 0x0004A784 File Offset: 0x00048984
	public string Key
	{
		get
		{
			return "notifications";
		}
	}

	// Token: 0x17000200 RID: 512
	// (get) Token: 0x06000C5B RID: 3163 RVA: 0x0004A78C File Offset: 0x0004898C
	public bool PostLoadSaveRequired
	{
		get
		{
			return false;
		}
	}

	// Token: 0x04000B84 RID: 2948
	private List<LocalNotificationManager.Notification> notifications = new List<LocalNotificationManager.Notification>();

	// Token: 0x04000B85 RID: 2949
	private bool debugLocalNotifications;

	// Token: 0x020001F0 RID: 496
	public enum NotificationType
	{
		// Token: 0x04000B88 RID: 2952
		FullEnergy,
		// Token: 0x04000B89 RID: 2953
		SaleExpiryWarning,
		// Token: 0x04000B8A RID: 2954
		None
	}

	// Token: 0x020001F1 RID: 497
	private class Notification
	{
		// Token: 0x06000C5D RID: 3165 RVA: 0x0004A798 File Offset: 0x00048998
		public bool IsValid()
		{
			return this.notificationType != LocalNotificationManager.NotificationType.None && this.fireDate.CompareTo(DateTime.Now) > 0 && this.alertBody != string.Empty;
		}

		// Token: 0x04000B8B RID: 2955
		public string alertBody;

		// Token: 0x04000B8C RID: 2956
		public DateTime fireDate;

		// Token: 0x04000B8D RID: 2957
		public LocalNotificationManager.NotificationType notificationType;
	}
}
