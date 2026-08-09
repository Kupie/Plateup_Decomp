using System;
using Unity.Entities;

namespace Kitchen
{
	// Token: 0x020001C6 RID: 454
	[UpdateInGroup(typeof(EndOfDayProgressionGroup))]
	[UpdateAfter(typeof(CreateShopRequests))]
	[UpdateBefore(typeof(FindBonusUnlocks))]
	[UpdateBefore(typeof(HandleNewShop))]
	public class CreateSubcardChoices : RestaurantSystem
	{
		// Token: 0x06000596 RID: 1430 RVA: 0x0001B03C File Offset: 0x0001923C
		protected override void Initialise()
		{
			base.Initialise();
			this.Choices = base.GetEntityQuery(new ComponentType[] { typeof(CSubcardChoice) });
			this.CurrentOptions = base.GetEntityQuery(new ComponentType[] { typeof(CProgressionOption) });
			base.RequireForUpdate(this.Choices);
		}

		// Token: 0x06000597 RID: 1431 RVA: 0x0001B0AC File Offset: 0x000192AC
		protected override void OnUpdate()
		{
			if (!this.CurrentOptions.IsEmpty)
			{
				return;
			}
			Entity entity = this.Choices.First();
			CSubcardChoice csubcardChoice = this.Choices.First<CSubcardChoice>();
			this.AddOption(csubcardChoice.Choice1, csubcardChoice.FromFranchise);
			this.AddOption(csubcardChoice.Choice2, csubcardChoice.FromFranchise);
			base.EntityManager.DestroyEntity(entity);
		}

		// Token: 0x06000598 RID: 1432 RVA: 0x0001B114 File Offset: 0x00019314
		private void AddOption(int id, bool from_franchise)
		{
			Entity entity = base.EntityManager.CreateEntity(new ComponentType[] { typeof(CProgressionOption) });
			base.Set<CUnlockSelectPopupType>(entity, new CUnlockSelectPopupType
			{
				RewardType = UnlockRewardType.Subcard
			});
			base.EntityManager.SetComponentData<CProgressionOption>(entity, new CProgressionOption
			{
				ID = id,
				FromFranchise = from_franchise
			});
		}

		// Token: 0x0600059A RID: 1434 RVA: 0x000021E4 File Offset: 0x000003E4
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
		}

		// Token: 0x04000450 RID: 1104
		private EntityQuery Choices;

		// Token: 0x04000451 RID: 1105
		private EntityQuery CurrentOptions;

		// Token: 0x020001C7 RID: 455
		private struct SHasRun : IComponentData
		{
		}
	}
}
