using System;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.Serialization;

namespace Kitchen
{
	// Token: 0x020003F8 RID: 1016
	public abstract class PlayerMovementComponent : MonoBehaviour
	{
		// Token: 0x06000B5E RID: 2910 RVA: 0x000034D0 File Offset: 0x000016D0
		public virtual void UpdateData(bool is_paused)
		{
		}

		// Token: 0x06000B5F RID: 2911 RVA: 0x000034D0 File Offset: 0x000016D0
		public virtual void UpdateMovement(bool is_my_player, int player_id, CInputData inputs, float speed_factor, float base_speed)
		{
		}

		// Token: 0x06000B60 RID: 2912 RVA: 0x00032FBD File Offset: 0x000311BD
		public virtual Vector3 GetCurrentPosition()
		{
			return this.RootTransform.position;
		}

		// Token: 0x06000B61 RID: 2913 RVA: 0x00032FCC File Offset: 0x000311CC
		[return: TupleElementNames(new string[] { "camera_up", "camera_right" })]
		protected static ValueTuple<Vector3, Vector3> GetCameraVectors()
		{
			Camera main = Camera.main;
			bool flag = main != null;
			Vector3 normalized = Vector3.ProjectOnPlane(flag ? main.transform.forward : Vector3.forward, Vector3.up).normalized;
			Vector3 normalized2 = Vector3.ProjectOnPlane(flag ? main.transform.right : Vector3.right, Vector3.up).normalized;
			return new ValueTuple<Vector3, Vector3>(normalized, normalized2);
		}

		// Token: 0x04000A5F RID: 2655
		[FormerlySerializedAs("RotationTransform")]
		[Header("References")]
		[SerializeField]
		protected Transform RootTransform;

		// Token: 0x04000A60 RID: 2656
		[Header("State")]
		public bool IsMoving;
	}
}
