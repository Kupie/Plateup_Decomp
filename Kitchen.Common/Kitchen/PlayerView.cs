using System;
using Controllers;
using MessagePack;
using UnityEngine;
using UnityEngine.Serialization;

namespace Kitchen
{
	// Token: 0x02000437 RID: 1079
	[Serializable]
	public class PlayerView : ResponsiveObjectView<PlayerView.ViewData, PlayerView.ResponseData>
	{
		// Token: 0x1700007A RID: 122
		// (get) Token: 0x06000C27 RID: 3111 RVA: 0x00037470 File Offset: 0x00035670
		protected override Interpolator<Vector3> PositionInterpolator { get; } = new RubberBandInterpolator<Vector3>(default(Vector3Interpolator));

		// Token: 0x1700007B RID: 123
		// (get) Token: 0x06000C28 RID: 3112 RVA: 0x00037478 File Offset: 0x00035678
		protected override Interpolator<Quaternion> RotationInterpolator { get; } = new RubberBandInterpolator<Quaternion>(default(QuaternionInterpolator));

		// Token: 0x06000C29 RID: 3113 RVA: 0x00037480 File Offset: 0x00035680
		public override void Initialise()
		{
			base.Initialise();
			if (this.PlayerIdentificationComponent)
			{
				this.PlayerIdentificationComponent.Setup(this);
			}
		}

		// Token: 0x06000C2A RID: 3114 RVA: 0x000374A1 File Offset: 0x000356A1
		public override void SetHeldItem(IObjectView held_item, int storage_index, bool is_tool)
		{
			this.HoldingSubview.SetHeldItem(held_item, storage_index, is_tool);
		}

		// Token: 0x06000C2B RID: 3115 RVA: 0x000374B4 File Offset: 0x000356B4
		public override void SetPosition(UpdateViewPositionData pos)
		{
			if (!this.IsMyPlayer)
			{
				base.SetPosition(pos);
				return;
			}
			if (pos.Force)
			{
				base.SetPosition(pos);
				Transform transform = base.transform;
				transform.localPosition = pos.Position;
				transform.localRotation = pos.Rotation;
				base.UpdatePosition();
			}
		}

		// Token: 0x06000C2C RID: 3116 RVA: 0x00037503 File Offset: 0x00035703
		protected override void UpdatePosition()
		{
			if (!this.IsMyPlayer)
			{
				base.UpdatePosition();
			}
		}

		// Token: 0x06000C2D RID: 3117 RVA: 0x00037514 File Offset: 0x00035714
		protected override void UpdateData(PlayerView.ViewData view_data)
		{
			this.IsMyPlayer = view_data.InputSource == InputSourceIdentifier.Identifier;
			this.Data = view_data;
			if (this.PlayerMovementComp)
			{
				this.PlayerMovementComp.UpdateData(this.Data.IsPaused);
			}
			if (this.PlayerIdentificationComponent)
			{
				this.PlayerIdentificationComponent.UpdateData(this.Data.PlayerID);
			}
			if (this.PlayerEffectsComponent)
			{
				this.PlayerEffectsComponent.UpdateData(view_data.Process, view_data.IsInteracting, view_data.IsHolding, view_data.IsPaused);
			}
		}

		// Token: 0x06000C2E RID: 3118 RVA: 0x000375BC File Offset: 0x000357BC
		private void Update()
		{
			if (this.Data.IsPaused)
			{
				return;
			}
			bool flag = false;
			if (this.PlayerMovementComp)
			{
				this.PlayerMovementComp.UpdateMovement(this.IsMyPlayer, this.Data.PlayerID, this.Data.Inputs, this.Data.Speed, this.Speed);
				flag = this.PlayerMovementComp.IsMoving;
			}
			if (this.PlayerEffectsComponent)
			{
				this.PlayerEffectsComponent.UpdateMoving(flag);
			}
		}

		// Token: 0x06000C2F RID: 3119 RVA: 0x00037644 File Offset: 0x00035844
		public override bool HasStateUpdate(out IResponseData state)
		{
			state = null;
			if (!this.IsMyPlayer)
			{
				return false;
			}
			Transform transform = base.transform;
			PlayerView.ResponseData responseData = new PlayerView.ResponseData
			{
				Position = this.PlayerMovementComp.GetCurrentPosition(),
				Rotation = transform.localRotation
			};
			if (responseData.Position.ApproximatelyEqual(this.PreviousResponse.Position) && !responseData.Rotation.IsChangedFrom(this.PreviousResponse.Rotation))
			{
				return false;
			}
			this.PreviousResponse = responseData;
			state = responseData;
			return true;
		}

		// Token: 0x04000B5B RID: 2907
		[Header("Configuration")]
		[SerializeField]
		public float Speed = 3000f;

		// Token: 0x04000B5C RID: 2908
		[SerializeField]
		[Header("References")]
		private PlayerHoldingSubview HoldingSubview;

		// Token: 0x04000B5D RID: 2909
		[SerializeField]
		private PlayerEffectsComponent PlayerEffectsComponent;

		// Token: 0x04000B5E RID: 2910
		[SerializeField]
		[FormerlySerializedAs("PlayerWalkingComponent")]
		private PlayerMovementComponent PlayerMovementComp;

		// Token: 0x04000B5F RID: 2911
		[SerializeField]
		private PlayerIdentificationComponent PlayerIdentificationComponent;

		// Token: 0x04000B60 RID: 2912
		[Header("State")]
		private bool IsMyPlayer;

		// Token: 0x04000B61 RID: 2913
		private PlayerView.ViewData Data;

		// Token: 0x04000B62 RID: 2914
		private PlayerView.ResponseData PreviousResponse;

		// Token: 0x02000438 RID: 1080
		[MessagePackObject(false)]
		[Serializable]
		public struct ViewData : IViewData, IViewResponseData, IViewData.ICheckForChanges<PlayerView.ViewData>, IRollUp
		{
			// Token: 0x06000C31 RID: 3121 RVA: 0x00037720 File Offset: 0x00035920
			public bool IsChangedFrom(PlayerView.ViewData check)
			{
				return this.Inputs.IsChangedFrom(check.Inputs) || !Mathf.Approximately(this.Speed, check.Speed) || this.IsPaused != check.IsPaused || this.IsHolding != check.IsHolding || this.IsInteracting != check.IsInteracting || this.Process != check.Process || this.InputSource != check.InputSource || this.PlayerID != check.PlayerID;
			}

			// Token: 0x04000B65 RID: 2917
			[Key(0)]
			public CInputData Inputs;

			// Token: 0x04000B66 RID: 2918
			[Key(1)]
			public float Speed;

			// Token: 0x04000B67 RID: 2919
			[Key(2)]
			public bool IsPaused;

			// Token: 0x04000B68 RID: 2920
			[Key(3)]
			public bool IsHolding;

			// Token: 0x04000B69 RID: 2921
			[Key(4)]
			public bool IsInteracting;

			// Token: 0x04000B6A RID: 2922
			[Key(5)]
			public int Process;

			// Token: 0x04000B6B RID: 2923
			[Key(6)]
			public int InputSource;

			// Token: 0x04000B6C RID: 2924
			[Key(7)]
			public int PlayerID;
		}

		// Token: 0x02000439 RID: 1081
		[MessagePackObject(false)]
		[Serializable]
		public struct ResponseData : IResponseData, IViewResponseData, IRollUp
		{
			// Token: 0x04000B6D RID: 2925
			[Key(0)]
			public Vector3 Position;

			// Token: 0x04000B6E RID: 2926
			[Key(1)]
			public Quaternion Rotation;
		}
	}
}
