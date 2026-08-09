using System;
using KitchenData;
using MessagePack;
using Unity.Entities;

namespace Kitchen
{
	// Token: 0x020005A9 RID: 1449
	public class RestartDayPopup : GenericChoicePopupManager
	{
		// Token: 0x06001056 RID: 4182 RVA: 0x00045161 File Offset: 0x00043361
		protected override void Initialise()
		{
			base.Initialise();
			this.RestartOffers = base.GetEntityQuery(new ComponentType[] { typeof(COfferRestartDay) });
		}

		// Token: 0x1700004F RID: 79
		// (get) Token: 0x06001057 RID: 4183 RVA: 0x00045191 File Offset: 0x00043391
		public override PopupType ManagedType
		{
			get
			{
				return PopupType.RestartRestaurantAfterFailure;
			}
		}

		// Token: 0x06001058 RID: 4184 RVA: 0x00045194 File Offset: 0x00043394
		public override Entity CreateNewPopup(Entity request)
		{
			Entity entity = base.PopupUtilities.CreateGenericPopup(GenericChoiceType.AcceptOrConsentCancel, this.ManagedType, PopupLocation.Centre);
			base.EntityManager.AddComponent<CGamePauseRequest>(entity);
			base.CopyData<RestartDayPopup.SPopup>(request, entity);
			return entity;
		}

		// Token: 0x06001059 RID: 4185 RVA: 0x000451D4 File Offset: 0x000433D4
		protected override bool HandleDecision(Entity popup, GenericChoiceDecision decision)
		{
			RestartDayPopup.SPopup spopup;
			if (!base.Require<RestartDayPopup.SPopup>(popup, out spopup))
			{
				return true;
			}
			if (decision == GenericChoiceDecision.Accept)
			{
				base.World.Add<CRestartDayEvent>();
			}
			else
			{
				base.World.Add(new SGameOver
				{
					Reason = spopup.Reason
				});
			}
			return true;
		}

		// Token: 0x0600105A RID: 4186 RVA: 0x00045224 File Offset: 0x00043424
		protected override void OnUpdate()
		{
			if (!this.RestartOffers.IsEmpty)
			{
				COfferRestartDay cofferRestartDay = this.RestartOffers.First<COfferRestartDay>();
				Entity entity = base.PopupUtilities.RequestManagedPopup(PopupType.RestartRestaurantAfterFailure);
				base.EntityManager.AddComponentData<RestartDayPopup.SPopup>(entity, new RestartDayPopup.SPopup
				{
					Reason = cofferRestartDay.Reason
				});
				base.EntityManager.DestroyEntity(this.RestartOffers);
			}
		}

		// Token: 0x0600105C RID: 4188 RVA: 0x00045299 File Offset: 0x00043499
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
		}

		// Token: 0x04000F92 RID: 3986
		private EntityQuery RestartOffers;

		// Token: 0x020005AA RID: 1450
		[MessagePackObject(false)]
		public struct SPopup : IManagedPopupData, IComponentData
		{
			// Token: 0x04000F93 RID: 3987
			[Key(0)]
			public LossReason Reason;
		}
	}
}
