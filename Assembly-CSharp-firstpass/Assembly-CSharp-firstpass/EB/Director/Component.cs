using System;
using System.Collections.Generic;
using EB.Director.Runtime;
using EB.Director.Serialization;
using EB.Sequence.Runtime;
using UnityEngine;

namespace EB.Director
{
	// Token: 0x0200009C RID: 156
	public class Component : MonoBehaviour
	{
		// Token: 0x17000065 RID: 101
		// (get) Token: 0x06000558 RID: 1368 RVA: 0x0001A744 File Offset: 0x00018944
		public List<GroupInstance> Instances
		{
			get
			{
				return this._instances;
			}
		}

		// Token: 0x17000066 RID: 102
		// (get) Token: 0x06000559 RID: 1369 RVA: 0x0001A74C File Offset: 0x0001894C
		public bool IsPlaying
		{
			get
			{
				return this._playing;
			}
		}

		// Token: 0x17000067 RID: 103
		// (get) Token: 0x0600055A RID: 1370 RVA: 0x0001A754 File Offset: 0x00018954
		// (set) Token: 0x0600055B RID: 1371 RVA: 0x0001A75C File Offset: 0x0001895C
		public float PlayTime
		{
			get
			{
				return this._playTime;
			}
			set
			{
				this._playTime = value;
			}
		}

		// Token: 0x17000068 RID: 104
		// (get) Token: 0x0600055C RID: 1372 RVA: 0x0001A768 File Offset: 0x00018968
		public virtual bool IsPaused
		{
			get
			{
				return this._paused;
			}
		}

		// Token: 0x17000069 RID: 105
		// (get) Token: 0x0600055D RID: 1373 RVA: 0x0001A770 File Offset: 0x00018970
		// (set) Token: 0x0600055E RID: 1374 RVA: 0x0001A778 File Offset: 0x00018978
		public GameObject DirectorCamera { get; set; }

		// Token: 0x0600055F RID: 1375 RVA: 0x0001A784 File Offset: 0x00018984
		public string[] GetEvents()
		{
			List<string> list = new List<string>();
			Group groupByType = this.GetGroupByType(GroupType.Event);
			if (groupByType != null)
			{
				foreach (Track track in groupByType.tracks)
				{
					if (track.type == TrackType.Event)
					{
						foreach (KeyFrame keyFrame in track.frames)
						{
							string stringValue = keyFrame.StringValue;
							if (!list.Contains(stringValue))
							{
								list.Add(stringValue);
							}
						}
					}
				}
			}
			return list.ToArray();
		}

		// Token: 0x06000560 RID: 1376 RVA: 0x0001A878 File Offset: 0x00018A78
		public Group GetGroupByType(GroupType type)
		{
			foreach (Group group in this.Groups)
			{
				if (group.type == type)
				{
					return group;
				}
			}
			return null;
		}

		// Token: 0x06000561 RID: 1377 RVA: 0x0001A8F0 File Offset: 0x00018AF0
		public GroupInstance GetGroupInstanceById(int id)
		{
			foreach (GroupInstance groupInstance in this._instances)
			{
				if (groupInstance._group.id == id)
				{
					return groupInstance;
				}
			}
			return null;
		}

		// Token: 0x06000562 RID: 1378 RVA: 0x0001A96C File Offset: 0x00018B6C
		public Group GetGroupById(int id)
		{
			foreach (Group group in this.Groups)
			{
				if (group.id == id)
				{
					return group;
				}
			}
			return null;
		}

		// Token: 0x06000563 RID: 1379 RVA: 0x0001A9E4 File Offset: 0x00018BE4
		public bool AddGroup(Group group)
		{
			if (!Utils.HasGroupInput(group.type) && this.GetGroupByType(group.type) != null)
			{
				return false;
			}
			group.id = this._nextId++;
			this.Groups.Add(group);
			this.Groups.Sort(delegate(Group group1, Group group2)
			{
				if (group1.type == group2.type)
				{
					return group1.id - group2.id;
				}
				return group1.type - group2.type;
			});
			return true;
		}

		// Token: 0x06000564 RID: 1380 RVA: 0x0001AA60 File Offset: 0x00018C60
		public void Pause()
		{
			this._paused = true;
		}

		// Token: 0x06000565 RID: 1381 RVA: 0x0001AA6C File Offset: 0x00018C6C
		public void Resume()
		{
			this._paused = false;
		}

		// Token: 0x06000566 RID: 1382 RVA: 0x0001AA78 File Offset: 0x00018C78
		public void FireEvent(string eventName)
		{
			Trigger trigger;
			if (this._action != null && this._events.TryGetValue(eventName, out trigger))
			{
				trigger.Invoke();
			}
		}

		// Token: 0x06000567 RID: 1383 RVA: 0x0001AAAC File Offset: 0x00018CAC
		public void Bind(SequenceAction_Director action)
		{
			this._action = action;
			this._events.Clear();
			string[] events = this.GetEvents();
			action.Events = new Trigger[events.Length];
			for (int i = 0; i < events.Length; i++)
			{
				action.Events[i] = new Trigger();
				this._events[events[i]] = action.Events[i];
			}
		}

		// Token: 0x06000568 RID: 1384 RVA: 0x0001AB18 File Offset: 0x00018D18
		public void Play()
		{
			this._paused = false;
			if (!this._playing)
			{
				this._instances.Clear();
				int num = 0;
				foreach (Group group in this.Groups)
				{
					Variable variable = Variable.Null;
					if (Utils.HasGroupInput(group.type) && this._action != null)
					{
						if (num < this._action.Groups.Length)
						{
							variable = this._action.Groups[num];
						}
						num++;
					}
					GroupInstance groupInstance = new GroupInstance(this, group, variable);
					this._instances.Add(groupInstance);
				}
				if (this._action != null)
				{
					this._action.Started.Invoke();
				}
				this._playTime = 0f;
				this._playRealTime = Time.realtimeSinceStartup;
				this._playing = true;
				this._doStop = false;
				this._inUpdate = false;
				foreach (GroupInstance groupInstance2 in this.Instances)
				{
					foreach (TrackInstance trackInstance in groupInstance2.Tracks)
					{
						if (trackInstance._track.type == TrackType.Transform)
						{
							TransformTrackInstance transformTrackInstance = (TransformTrackInstance)trackInstance;
							transformTrackInstance.Reset();
						}
					}
				}
				this.OnPlay();
				this.UpdateTracks(0f);
			}
		}

		// Token: 0x06000569 RID: 1385 RVA: 0x0001AD10 File Offset: 0x00018F10
		public void Stop()
		{
			this.Stop(true);
		}

		// Token: 0x0600056A RID: 1386 RVA: 0x0001AD1C File Offset: 0x00018F1C
		public void Stop(bool notify)
		{
			if (this._inUpdate)
			{
				this._doStop = true;
				return;
			}
			if (this._playing)
			{
				this._instances.Clear();
				this._playing = false;
				this._doStop = false;
				this.OnStop();
				if (this._action != null && notify)
				{
					this._action.Stopped.Invoke();
				}
			}
		}

		// Token: 0x0600056B RID: 1387 RVA: 0x0001AD88 File Offset: 0x00018F88
		public virtual void OnPlay()
		{
		}

		// Token: 0x0600056C RID: 1388 RVA: 0x0001AD8C File Offset: 0x00018F8C
		public virtual void OnStop()
		{
		}

		// Token: 0x0600056D RID: 1389 RVA: 0x0001AD90 File Offset: 0x00018F90
		public void LateUpdate()
		{
			float num = Time.realtimeSinceStartup - this._playRealTime;
			this._playRealTime = Time.realtimeSinceStartup;
			num = Mathf.Min(num, 1f);
			this.UpdateTracks(num);
		}

		// Token: 0x0600056E RID: 1390 RVA: 0x0001ADC8 File Offset: 0x00018FC8
		public void UpdateTracks(float dT)
		{
			if (this._playing)
			{
				this._playTime += ((!this.IsPaused) ? (dT * this._playSpeed) : 0f);
				bool flag = false;
				if (this._playTime > this.Length)
				{
					this._playTime = this.Length;
					flag = true;
				}
				float num = this._playTime * 15f;
				this._inUpdate = true;
				foreach (GroupInstance groupInstance in this._instances)
				{
					groupInstance.Update(num);
				}
				this._inUpdate = false;
				if (flag || this._doStop)
				{
					this.Stop();
				}
			}
		}

		// Token: 0x040002E6 RID: 742
		public const int kFPS = 15;

		// Token: 0x040002E7 RID: 743
		public float Length = 10f;

		// Token: 0x040002E8 RID: 744
		public int _nextId = 1;

		// Token: 0x040002E9 RID: 745
		public List<Group> Groups = new List<Group>();

		// Token: 0x040002EA RID: 746
		private bool _playing;

		// Token: 0x040002EB RID: 747
		private bool _paused;

		// Token: 0x040002EC RID: 748
		private bool _inUpdate;

		// Token: 0x040002ED RID: 749
		private bool _doStop;

		// Token: 0x040002EE RID: 750
		private float _playSpeed = 1f;

		// Token: 0x040002EF RID: 751
		private float _playTime;

		// Token: 0x040002F0 RID: 752
		private float _playRealTime;

		// Token: 0x040002F1 RID: 753
		private SequenceAction_Director _action;

		// Token: 0x040002F2 RID: 754
		private List<GroupInstance> _instances = new List<GroupInstance>();

		// Token: 0x040002F3 RID: 755
		private Dictionary<string, Trigger> _events = new Dictionary<string, Trigger>();
	}
}
