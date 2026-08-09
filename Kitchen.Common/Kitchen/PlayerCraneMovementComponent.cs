using System;
using Controllers;
using Platforms;
using UnityEngine;

namespace Kitchen
{
	// Token: 0x020003F6 RID: 1014
	public class PlayerCraneMovementComponent : PlayerMovementComponent
	{
		// Token: 0x06000B54 RID: 2900 RVA: 0x0003291F File Offset: 0x00030B1F
		private void Awake()
		{
			if (InputSourceIdentifier.DefaultInputSource != null)
			{
				this.RecentMousePosition = InputSourceIdentifier.DefaultInputSource.GetMousePosition();
			}
			this.MainCamera = Camera.main;
		}

		// Token: 0x06000B55 RID: 2901 RVA: 0x00032943 File Offset: 0x00030B43
		public override void UpdateData(bool is_paused)
		{
			this.IsPaused = is_paused;
		}

		// Token: 0x06000B56 RID: 2902 RVA: 0x0003294C File Offset: 0x00030B4C
		public override Vector3 GetCurrentPosition()
		{
			if (this.UseMouseTarget)
			{
				return this.MouseTargetVector;
			}
			return base.GetCurrentPosition();
		}

		// Token: 0x06000B57 RID: 2903 RVA: 0x00032964 File Offset: 0x00030B64
		private bool IsIssuingMouseTarget(int player_id)
		{
			if (!this.MainCamera)
			{
				return false;
			}
			bool flag;
			Preferences.TryGet<bool>(Pref.SpeedrunMode, out flag);
			if (flag)
			{
				return false;
			}
			if ((InputSourceIdentifier.DefaultInputSource.GetCurrentController(player_id) & ControllerType.Keyboard) <= ControllerType.None)
			{
				return false;
			}
			Vector2 mousePosition = InputSourceIdentifier.DefaultInputSource.GetMousePosition();
			if ((mousePosition - this.RecentMousePosition).sqrMagnitude < 10f)
			{
				return false;
			}
			this.RecentMousePosition = mousePosition;
			Vector3 vector = this.MainCamera.ScreenToWorldPoint(new Vector3(mousePosition.x, mousePosition.y, 1f));
			Ray ray = new Ray(this.MainCamera.transform.position, vector - this.MainCamera.transform.position);
			Plane plane = new Plane(new Vector3(0f, 1f, 0f), Vector3.zero);
			float num;
			if (!plane.Raycast(ray, out num) || num <= 0f)
			{
				return false;
			}
			Vector3 vector2 = ray.GetPoint(num);
			if (!GameInfo.GetCurrentPlayableBounds(true, false).Contains(vector2))
			{
				vector2 = GameInfo.RestrictToPlayableBounds(vector2);
			}
			this.MouseTargetVector = vector2;
			return true;
		}

		// Token: 0x06000B58 RID: 2904 RVA: 0x00032A90 File Offset: 0x00030C90
		public override void UpdateMovement(bool is_my_player, int player_id, CInputData inputs, float speed_factor, float base_speed)
		{
			if (this.IsPaused)
			{
				return;
			}
			ValueTuple<Vector3, Vector3> cameraVectors = PlayerMovementComponent.GetCameraVectors();
			Vector3 item = cameraVectors.Item1;
			Vector3 item2 = cameraVectors.Item2;
			this.RootTransform.rotation = default(Quaternion);
			bool flag = false;
			InputState inputState;
			if (is_my_player && InputSourceIdentifier.DefaultInputSource != null && InputSourceIdentifier.DefaultInputSource.GetCurrentInputData(player_id, out inputState, default(InputLock.Lock)) && !inputs.IsCaptured)
			{
				if (this.IsIssuingMouseTarget(player_id))
				{
					this.UseMouseTarget = true;
				}
				else if (!this.UseMouseTarget || inputState.Movement.magnitude > this.MovementDeadzone)
				{
					this.UseMouseTarget = false;
					this.MovementVector = item * inputState.Movement.y + item2 * inputState.Movement.x;
					flag = inputState.StopMoving == ButtonState.Held || inputState.StopMoving == ButtonState.Pressed;
				}
				if (this.UseMouseTarget)
				{
					Vector3 vector = this.MouseTargetVector - this.Rigidbody.position;
					this.MovementVector = vector.normalized;
					flag = vector.sqrMagnitude < 0.01f;
				}
			}
			else
			{
				this.MovementVector = item * inputs.State.Movement.y + item2 * inputs.State.Movement.x;
				flag = inputs.State.StopMoving == ButtonState.Held || inputs.State.StopMoving == ButtonState.Pressed;
			}
			this.IsMoving = false;
			if (this.MovementVector != Vector3.zero && this.MovementVector.magnitude > this.MovementDeadzone && !flag)
			{
				this.IsMoving = true;
				float num;
				if (this.UseMouseTarget)
				{
					num = base_speed * 8f;
					float magnitude = (this.MouseTargetVector - this.Rigidbody.position).magnitude;
					num = Mathf.Clamp(num, 0f, this.MouseMaxSecondsToGoalForce * 1000f * magnitude / Time.deltaTime);
				}
				else
				{
					num = base_speed * 1.5f;
				}
				Vector3 vector2 = this.MovementVector * (num * Time.deltaTime);
				vector2.y = 0f;
				this.Rigidbody.AddForce(vector2);
				this.TopRigidbody.AddForce(vector2 * this.TopForceFactor);
			}
			Bounds currentPlayableBounds = GameInfo.GetCurrentPlayableBounds(true, true);
			if (!currentPlayableBounds.Contains(this.Rigidbody.position))
			{
				this.Rigidbody.MovePosition(currentPlayableBounds.ClosestPoint(this.Rigidbody.position));
			}
		}

		// Token: 0x04000A4B RID: 2635
		[Header("Configuration")]
		[SerializeField]
		private float MovementDeadzone = 0.5f;

		// Token: 0x04000A4C RID: 2636
		[SerializeField]
		private float TopForceFactor = 2f;

		// Token: 0x04000A4D RID: 2637
		[SerializeField]
		private float MouseMaxSecondsToGoalForce = 0.2f;

		// Token: 0x04000A4E RID: 2638
		[SerializeField]
		[Header("References")]
		private Rigidbody Rigidbody;

		// Token: 0x04000A4F RID: 2639
		[SerializeField]
		private Rigidbody TopRigidbody;

		// Token: 0x04000A50 RID: 2640
		[Header("State")]
		private bool IsPaused;

		// Token: 0x04000A51 RID: 2641
		private bool IsMyPlayer;

		// Token: 0x04000A52 RID: 2642
		private Vector3 MovementVector;

		// Token: 0x04000A53 RID: 2643
		private bool UseMouseTarget;

		// Token: 0x04000A54 RID: 2644
		private Vector2 RecentMousePosition;

		// Token: 0x04000A55 RID: 2645
		private Vector3 MouseTargetVector;

		// Token: 0x04000A56 RID: 2646
		private Camera MainCamera;
	}
}
