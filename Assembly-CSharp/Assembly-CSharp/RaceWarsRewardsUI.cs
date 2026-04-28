using System;
using System.Collections;
using System.Collections.Generic;
using EB;
using EB.Sequence;
using UnityEngine;

// Token: 0x020002CE RID: 718
public class RaceWarsRewardsUI : PopupScript
{
	// Token: 0x06001529 RID: 5417 RVA: 0x0008B38C File Offset: 0x0008958C
	private void Awake()
	{
		this._playerInfo = RaceWarsManager.Instance.PlayerInfo;
		base.transform.localPosition = new Vector3(2000f, base.transform.localPosition.y, 100f);
		this._startPoint = base.transform.localPosition;
		this._endPoint = new Vector3(0f, base.transform.localPosition.y, -310f);
		this._topBox = Util.GetObjectExactMatch(base.gameObject, "TopBox");
		this._nextRewardLabel = Util.FindComponent<UILabel>(Util.GetObjectExactMatch(base.gameObject, "NextRewardDescription_Label"));
		this._titleLabel = Util.FindComponent<UILabel>(Util.GetObjectExactMatch(base.gameObject, "Title_Label"));
		this._currentRewardsHolder = Util.GetObjectExactMatch(base.gameObject, "AlignRewards");
		this._nextRewardsHolder = Util.GetObjectExactMatch(base.gameObject, "AlignNextRewards");
		this._collectBtn = Util.GetObjectExactMatch(base.gameObject, "Collect_btn");
		base.OnAwake();
	}

	// Token: 0x0600152A RID: 5418 RVA: 0x0008B4A4 File Offset: 0x000896A4
	private void Start()
	{
		if (RaceWarsRewardsUI._rewardType == RaceWarsManager.REWARD_TYPE.POINT)
		{
			this.SetRewards(this._nextRewardsHolder, this._playerInfo.nextPtsRewards);
			this._currentMStoneIndex = RaceWarsManager.Instance.GetCurrentMileStoneIndex(RaceWarsRewardsUI._rewardType) - 1;
		}
		else if (RaceWarsRewardsUI._rewardType == RaceWarsManager.REWARD_TYPE.STREAK)
		{
			if (this._playerInfo.currentStreak >= this._finalStreak)
			{
				NGUITools.SetActive(this._topBox, false);
				this._currentMStoneIndex = RaceWarsManager.Instance.GetCurrentMileStoneIndex(RaceWarsRewardsUI._rewardType);
			}
			else
			{
				this.SetRewards(this._nextRewardsHolder, this._playerInfo.nextStkRewards);
				this._currentMStoneIndex = RaceWarsManager.Instance.GetCurrentMileStoneIndex(RaceWarsRewardsUI._rewardType) - 1;
			}
		}
		this.SetRewards(this._currentRewardsHolder, RaceWarsManager.Instance.GetRewardListAtIndex(RaceWarsRewardsUI._rewardType, this._currentMStoneIndex));
		base.StartCoroutine(this.SlideInOutAnimation(base.gameObject, this._animationDuration, this._startPoint, this._endPoint));
		this.SetLabels();
		global::EB.Sequence.Component.Activate(base.gameObject, "OnRaceWarsRewardsUIOpened", typeof(SequenceEvent_GameEvent));
		base.OnStart();
	}

	// Token: 0x0600152B RID: 5419 RVA: 0x0008B5D4 File Offset: 0x000897D4
	private IEnumerator OnCollectRewardsClicked()
	{
		this._collectBtn.collider.enabled = false;
		base.StartCoroutine(this.SlideInOutAnimation(base.gameObject, this._animationDuration, base.transform.localPosition, base.transform.localPosition + new Vector3(2000f, 0f, 0f)));
		yield return new WaitForSeconds(this._animationDuration);
		this.OnClose();
		yield break;
	}

	// Token: 0x0600152C RID: 5420 RVA: 0x0008B5F0 File Offset: 0x000897F0
	private IEnumerator SlideInOutAnimation(GameObject objectToAnimate, float duration, Vector3 startPoint, Vector3 endPoint)
	{
		base.transform.localPosition = new Vector3(base.transform.localPosition.x, base.transform.localPosition.y, -310f);
		TweenPosition slideAnim = objectToAnimate.AddComponent<TweenPosition>();
		slideAnim.duration = duration;
		slideAnim.from = startPoint;
		slideAnim.to = endPoint;
		slideAnim.Play(true);
		yield return new WaitForSeconds(slideAnim.duration);
		yield break;
	}

	// Token: 0x0600152D RID: 5421 RVA: 0x0008B648 File Offset: 0x00089848
	private void SetLabels()
	{
		if (RaceWarsRewardsUI._rewardType == RaceWarsManager.REWARD_TYPE.STREAK)
		{
			if (this._playerInfo.currentStreak == this._finalStreak)
			{
				this._nextRewardLabel.text = "ID_UI_RACEWARS_REWARDS_FINAL_STREAK";
				GameObject objectExactMatch = Util.GetObjectExactMatch(base.gameObject, "NextRewardDescription_Label");
				NGUITools.SetActive(objectExactMatch, false);
			}
			else
			{
				this._nextRewardLabel.text = Localizer.Format("ID_UI_RACEWARS_REWARDS_WIN_STREAK_MSTONE", new object[] { this._playerInfo.nextStkMStone });
			}
			this._titleLabel.text = Localizer.Format("ID_UI_RACEWARS_REWARDS_REACHED_STREAK_MSTONE", new object[] { RaceWarsManager.Instance.GetMileStoneAtIndex(RaceWarsRewardsUI._rewardType, this._currentMStoneIndex) });
		}
		else if (RaceWarsRewardsUI._rewardType == RaceWarsManager.REWARD_TYPE.POINT)
		{
			this._nextRewardLabel.text = Localizer.Format("ID_UI_RACEWARS_REWARDS_POINT_MSTONE", new object[] { this._playerInfo.nextPtsMStone });
			this._titleLabel.text = Localizer.Format("ID_UI_RACEWARS_REWARDS_REACHED_POINT_MSTONE", new object[] { RaceWarsManager.Instance.GetMileStoneAtIndex(RaceWarsRewardsUI._rewardType, this._currentMStoneIndex) });
		}
	}

	// Token: 0x0600152E RID: 5422 RVA: 0x0008B784 File Offset: 0x00089984
	private void SetRewards(GameObject rewardsHolder, List<RaceWarsManager.MileStoneReward> rewards)
	{
		if (rewards == null)
		{
			for (int i = 0; i < this._maxRewards; i++)
			{
				GameObject gameObject = Util.GetObjectExactMatch(rewardsHolder, "Reward" + i.ToString() + "_Holder");
				if (!(gameObject == null))
				{
					NGUITools.SetActive(gameObject, false);
				}
			}
			return;
		}
		if (rewardsHolder != null)
		{
			for (int j = 0; j < this._maxRewards; j++)
			{
				GameObject gameObject = Util.GetObjectExactMatch(rewardsHolder, "Reward" + j.ToString() + "_Holder");
				if (!(gameObject == null))
				{
					NGUITools.SetActive(gameObject, true);
					UILabel uilabel = Util.FindComponent<UILabel>(Util.GetObjectExactMatch(gameObject, "Reward" + j.ToString() + "_Label"));
					UISprite uisprite = Util.FindComponent<UISprite>(Util.GetObjectExactMatch(gameObject, "Reward" + j.ToString() + "_Icon"));
					UISlicedSprite uislicedSprite = Util.FindComponent<UISlicedSprite>(Util.GetObjectExactMatch(gameObject, "Reward" + j.ToString() + "_BG"));
					UITexture uitexture = Util.FindComponent<UITexture>(Util.GetObjectExactMatch(gameObject, "Reward" + j.ToString() + "_Texture"));
					if (j < rewards.Count)
					{
						NGUITools.SetActive(uilabel.gameObject, true);
						if (uislicedSprite != null)
						{
							NGUITools.SetActive(uislicedSprite.gameObject, true);
						}
						uilabel.text = rewards[j].quantity.ToString();
						if (rewards[j].type == 2 || rewards[j].type == 3 || rewards[j].type == 9)
						{
							NGUITools.SetActive(uisprite.gameObject, false);
							NGUITools.SetActive(uitexture.gameObject, true);
							RewardTextureHelper rewardTextureHelper = Util.FindComponent<RewardTextureHelper>(uitexture.gameObject);
							rewardTextureHelper.LoadTexture(rewards[j].GetRewardIconName());
							uitexture.transform.localScale = rewards[j].GetImgScale();
						}
						else if (rewards[j].type == 8 || rewards[j].type == 7)
						{
							NGUITools.SetActive(uisprite.gameObject, true);
							NGUITools.SetActive(uitexture.gameObject, false);
							uisprite.atlas = this._inGameAtlas;
							uisprite.spriteName = rewards[j].GetRewardIconName();
							uisprite.transform.localScale = rewards[j].GetImgScale();
						}
						else
						{
							uisprite.atlas = this._screenAtlas;
							NGUITools.SetActive(uisprite.gameObject, true);
							NGUITools.SetActive(uitexture.gameObject, false);
							uisprite.spriteName = rewards[j].GetRewardIconName();
							uisprite.transform.localScale = rewards[j].GetImgScale();
						}
					}
					else
					{
						NGUITools.SetActive(gameObject, false);
					}
				}
			}
		}
	}

	// Token: 0x0600152F RID: 5423 RVA: 0x0008BA80 File Offset: 0x00089C80
	protected override void OnClose()
	{
		base.OnClose();
	}

	// Token: 0x0400151C RID: 5404
	private float _animationDuration = 0.5f;

	// Token: 0x0400151D RID: 5405
	private Vector3 _startPoint;

	// Token: 0x0400151E RID: 5406
	private Vector3 _endPoint;

	// Token: 0x0400151F RID: 5407
	private GameObject _currentRewardsHolder;

	// Token: 0x04001520 RID: 5408
	private GameObject _nextRewardsHolder;

	// Token: 0x04001521 RID: 5409
	private GameObject _collectBtn;

	// Token: 0x04001522 RID: 5410
	private GameObject _topBox;

	// Token: 0x04001523 RID: 5411
	private UILabel _nextRewardLabel;

	// Token: 0x04001524 RID: 5412
	private UILabel _titleLabel;

	// Token: 0x04001525 RID: 5413
	private UIPanel _UIPanel;

	// Token: 0x04001526 RID: 5414
	private int _currentMStoneIndex;

	// Token: 0x04001527 RID: 5415
	private int _finalStreak = 21;

	// Token: 0x04001528 RID: 5416
	private int _maxRewards = 3;

	// Token: 0x04001529 RID: 5417
	public static RaceWarsManager.REWARD_TYPE _rewardType;

	// Token: 0x0400152A RID: 5418
	private RaceWarsManager.RaceWarsPlayerInfo _playerInfo;

	// Token: 0x0400152B RID: 5419
	public UIAtlas _screenAtlas;

	// Token: 0x0400152C RID: 5420
	public UIAtlas _inGameAtlas;
}
