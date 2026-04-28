using System;
using EB;
using EB.Sequence;
using UnityEngine;

// Token: 0x020001A5 RID: 421
public class TaxiCarController : MonoBehaviour
{
	// Token: 0x060009AD RID: 2477 RVA: 0x00038308 File Offset: 0x00036508
	private void Start()
	{
		this._taxiCarColliderOffset = base.gameObject.GetComponentInChildren<BoxCollider>().size.y * 0.5f;
	}

	// Token: 0x060009AE RID: 2478 RVA: 0x0003833C File Offset: 0x0003653C
	private void Update()
	{
		if (!this._moveCar)
		{
			return;
		}
		this.UpdateTaxiCarSpeed(global::UnityEngine.Time.deltaTime);
		this.UpdateCarPosition(global::UnityEngine.Time.deltaTime);
	}

	// Token: 0x060009AF RID: 2479 RVA: 0x0003836C File Offset: 0x0003656C
	private void UpdateTaxiCarSpeed(float deltaTime)
	{
		if (!this._updateSpeed)
		{
			return;
		}
		float num = Vector3.Distance(this._playerCarGameObj.transform.position, this._taxiCarCollisionPoint.transform.position);
		float num2 = num / this._playerCarEngine.Speed;
		float num3 = 0f;
		if (this._collisionType == TaxiCarController.COLLISION_TYPE.T_BONE_PLAYER_CAR)
		{
			num3 = this._taxiCarColliderOffset;
		}
		float num4 = Vector3.Distance(base.transform.position, this._taxiCarCollisionPoint.transform.position) - num3;
		if (num4 > this.TAXI_SPEED_CALCULATION_CUT_OFF_DISTANCE)
		{
			this._taxiCarSpeed = num4 / num2;
		}
	}

	// Token: 0x060009B0 RID: 2480 RVA: 0x0003840C File Offset: 0x0003660C
	private void UpdateCarPosition(float deltaTime)
	{
		float num = this._taxiCarSpeed;
		if (this._collisionType == TaxiCarController.COLLISION_TYPE.T_BONE_TAXI && this._playerController.CurrentSwerveType == PlayerController.SWERVE_TYPE.LEFT)
		{
			num = this._taxiCarSpeed * this.TAXI_CAR_SPEED_UP_MULTIPLIER;
			this._updateSpeed = false;
		}
		else if (this._collisionType == TaxiCarController.COLLISION_TYPE.T_BONE_PLAYER_CAR && this._playerController.CurrentSwerveType == PlayerController.SWERVE_TYPE.RIGHT)
		{
			num = this._taxiCarSpeed * this.TAXI_CAR_SLOW_DOWN_MULTIPLIER;
			this._updateSpeed = false;
		}
		base.gameObject.transform.Translate(deltaTime * num * base.transform.forward, Space.World);
	}

	// Token: 0x060009B1 RID: 2481 RVA: 0x000384AC File Offset: 0x000366AC
	private void OnPlayerCarHit(GameObject carObj)
	{
		if (carObj.tag == "AI")
		{
			return;
		}
		global::EB.Debug.Log("Firing Game Event: " + this._collisionType.ToString(), new object[0]);
		Util.GetObjectExactMatch(GameObject.Find("LOCATOR_PLAYER"), "AnimNode").animation.Play("tbone_player_car");
		global::EB.Sequence.Component.Activate(base.gameObject, this._collisionType.ToString(), typeof(SequenceEvent_GameEvent));
	}

	// Token: 0x060009B2 RID: 2482 RVA: 0x00038540 File Offset: 0x00036740
	private void OnTrafficEnter(GameObject carObj)
	{
		if (carObj.tag == "AI")
		{
			return;
		}
		this._playerCarGameObj = carObj;
		this._playerController = carObj.transform.root.GetComponentInChildren<PlayerController>();
		this._playerCarEngine = carObj.transform.root.GetComponentInChildren<CarEngine>();
		this._collisionType = TaxiCarController.COLLISION_TYPE.T_BONE_PLAYER_CAR;
		if (this._collisionType == TaxiCarController.COLLISION_TYPE.T_BONE_PLAYER_CAR)
		{
			base.transform.Translate(new Vector3(4.5f, 0f, 0f));
			this._taxiCarCollisionPoint.transform.Translate(new Vector3(2f, 0f, -4.5f));
			this._playerController.CollisionType = TaxiCarController.COLLISION_TYPE.T_BONE_PLAYER_CAR;
		}
		else
		{
			this._playerController.CollisionType = TaxiCarController.COLLISION_TYPE.T_BONE_TAXI;
			this._taxiCarCollisionPoint.transform.Translate(new Vector3(7f, 0f, 0f));
		}
		this._moveCar = true;
		this._updateSpeed = true;
	}

	// Token: 0x060009B3 RID: 2483 RVA: 0x0003863C File Offset: 0x0003683C
	private void OnTrafficExit(GameObject carObj)
	{
		if (carObj.tag == "AI")
		{
			return;
		}
		this._updateSpeed = false;
		this._taxiCarSpeed = 20f;
	}

	// Token: 0x04000906 RID: 2310
	private float TAXI_CAR_SLOW_DOWN_MULTIPLIER = 0.75f;

	// Token: 0x04000907 RID: 2311
	private float TAXI_CAR_SPEED_UP_MULTIPLIER = 1f;

	// Token: 0x04000908 RID: 2312
	private float TAXI_SPEED_CALCULATION_CUT_OFF_DISTANCE;

	// Token: 0x04000909 RID: 2313
	public GameObject _taxiCarCollisionPoint;

	// Token: 0x0400090A RID: 2314
	private CarEngine _playerCarEngine;

	// Token: 0x0400090B RID: 2315
	private PlayerController _playerController;

	// Token: 0x0400090C RID: 2316
	private GameObject _playerCarGameObj;

	// Token: 0x0400090D RID: 2317
	private bool _moveCar;

	// Token: 0x0400090E RID: 2318
	private bool _updateSpeed;

	// Token: 0x0400090F RID: 2319
	private float _taxiCarSpeed;

	// Token: 0x04000910 RID: 2320
	private float _taxiCarColliderOffset;

	// Token: 0x04000911 RID: 2321
	private int _playerCarInitialGear;

	// Token: 0x04000912 RID: 2322
	private TaxiCarController.COLLISION_TYPE _collisionType;

	// Token: 0x020001A6 RID: 422
	public enum COLLISION_TYPE
	{
		// Token: 0x04000914 RID: 2324
		T_BONE_TAXI,
		// Token: 0x04000915 RID: 2325
		T_BONE_PLAYER_CAR
	}
}
