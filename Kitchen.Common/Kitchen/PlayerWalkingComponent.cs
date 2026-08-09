using System;
using Controllers;
using UnityEngine;

namespace Kitchen
{
	// Token: 0x020003F7 RID: 1015
	public class PlayerWalkingComponent : PlayerMovementComponent
	{
		// Token: 0x06000B5A RID: 2906 RVA: 0x00032D64 File Offset: 0x00030F64
		public override void UpdateMovement(bool is_my_player, int player_id, CInputData inputs, float speed_factor, float base_speed)
		{
			if (Mathf.Abs(this.RootTransform.position.y) > 0.001f)
			{
				Transform rootTransform = this.RootTransform;
				Vector3 position = rootTransform.position;
				position.y = 0f;
				rootTransform.position = position;
			}
			ValueTuple<Vector3, Vector3> cameraVectors = PlayerMovementComponent.GetCameraVectors();
			Vector3 item = cameraVectors.Item1;
			Vector3 item2 = cameraVectors.Item2;
			InputState inputState;
			bool flag;
			if (is_my_player && InputSourceIdentifier.DefaultInputSource != null && InputSourceIdentifier.DefaultInputSource.GetCurrentInputData(player_id, out inputState, default(InputLock.Lock)) && !inputs.IsCaptured)
			{
				this.MovementVector = item * inputState.Movement.y + item2 * inputState.Movement.x;
				flag = inputState.StopMoving == ButtonState.Held || inputState.StopMoving == ButtonState.Pressed;
			}
			else
			{
				this.MovementVector = item * inputs.State.Movement.y + item2 * inputs.State.Movement.x;
				flag = inputs.State.StopMoving == ButtonState.Held || inputs.State.StopMoving == ButtonState.Pressed;
			}
			this.IsMoving = false;
			if (this.MovementVector != Vector3.zero)
			{
				Quaternion quaternion = Quaternion.LookRotation(this.MovementVector, Vector3.up);
				this.RootTransform.rotation = Quaternion.RotateTowards(this.RootTransform.rotation, quaternion, this.RotationSpeed * speed_factor * Time.deltaTime);
				if (this.MovementVector.magnitude > this.MovementDeadzone && !flag && Vector3.Angle(this.RootTransform.forward, this.MovementVector) < this.MaximumFacingSpread)
				{
					this.IsMoving = true;
					float num = base_speed * speed_factor;
					Vector3 vector = this.RootTransform.forward * (num * Time.deltaTime);
					vector.y = 0f;
					this.Rigidbody.AddForce(vector);
				}
			}
			this.Animator.SetFloat(PlayerWalkingComponent.AnimHashMovementSpeed, (float)(this.IsMoving ? 1 : 0));
		}

		// Token: 0x06000B5B RID: 2907 RVA: 0x00032F75 File Offset: 0x00031175
		public override void UpdateData(bool is_paused)
		{
			this.Rigidbody.isKinematic = is_paused;
		}

		// Token: 0x04000A57 RID: 2647
		[SerializeField]
		[Header("Configuration")]
		private float RotationSpeed = 1080f;

		// Token: 0x04000A58 RID: 2648
		[SerializeField]
		private float MovementDeadzone = 0.5f;

		// Token: 0x04000A59 RID: 2649
		[SerializeField]
		private float MaximumFacingSpread = 60f;

		// Token: 0x04000A5A RID: 2650
		[SerializeField]
		[Header("References")]
		private Rigidbody Rigidbody;

		// Token: 0x04000A5B RID: 2651
		[SerializeField]
		private Animator Animator;

		// Token: 0x04000A5C RID: 2652
		[Header("State")]
		private bool IsMyPlayer;

		// Token: 0x04000A5D RID: 2653
		private Vector3 MovementVector;

		// Token: 0x04000A5E RID: 2654
		private static readonly int AnimHashMovementSpeed = Animator.StringToHash("MovementSpeed");
	}
}
