using System;
using KitchenData;
using Sirenix.Utilities;
using Unity.Collections;
using Unity.Entities;

namespace Kitchen
{
	// Token: 0x02000027 RID: 39
	public class ToggleFranchiseSelector : ItemInteractionSystem
	{
		// Token: 0x06000072 RID: 114 RVA: 0x000040C4 File Offset: 0x000022C4
		protected override void Initialise()
		{
			base.Initialise();
			this.CardViewers = base.GetEntityQuery(new ComponentType[] { typeof(CFranchiseCardViewer) });
			this.SpeedrunDishes = base.GetEntityQuery(new ComponentType[] { typeof(CSpeedrun) });
		}

		// Token: 0x17000003 RID: 3
		// (get) Token: 0x06000073 RID: 115 RVA: 0x00003FE3 File Offset: 0x000021E3
		protected override bool AllowActOrGrab
		{
			get
			{
				return true;
			}
		}

		// Token: 0x06000074 RID: 116 RVA: 0x00004127 File Offset: 0x00002327
		protected override bool BeforeRun()
		{
			base.BeforeRun();
			this.ViewerEntities = this.CardViewers.ToEntityArray(Allocator.TempJob);
			this.SpeedrunDishEntities = this.SpeedrunDishes.ToEntityArray(Allocator.TempJob);
			return true;
		}

		// Token: 0x06000075 RID: 117 RVA: 0x00004155 File Offset: 0x00002355
		protected override void AfterRun()
		{
			base.AfterRun();
			this.ViewerEntities.Dispose();
			this.SpeedrunDishEntities.Dispose();
		}

		// Token: 0x06000076 RID: 118 RVA: 0x00004173 File Offset: 0x00002373
		protected override bool IsPossible(ref InteractionData data)
		{
			return base.Require<SFranchiseSelector>(data.Target, out this.Selector) && base.RequireBuffer<CAvailableFranchises>(data.Target, out this.Available);
		}

		// Token: 0x06000077 RID: 119 RVA: 0x000041A4 File Offset: 0x000023A4
		protected override void Perform(ref InteractionData data)
		{
			foreach (Entity entity in this.SpeedrunDishEntities)
			{
				HolderHelpers.GoHome(base.EntityManager, entity);
			}
			int num = ((data.Attempt.Type == InteractionType.Grab) ? 1 : (-1));
			this.Selector.SelectedIndex = (this.Selector.SelectedIndex + num + this.Available.Length) % this.Available.Length;
			this.Selector.SelectedFranchise = this.Available[this.Selector.SelectedIndex].Franchise;
			if (this.Selector.SelectedFranchise == default(Entity))
			{
				this.Selector.RequiresAdditionalBase = true;
			}
			else
			{
				CFranchiseItem component = base.GetComponent<CFranchiseItem>(this.Selector.SelectedFranchise);
				int num2 = 1;
				foreach (int num3 in component.Cards)
				{
					Dish dish;
					if (base.Data.TryGet<Dish>(num3, out dish, false) && dish.Type == DishType.Base)
					{
						num2--;
					}
					UnlockCard unlockCard;
					if (base.Data.TryGet<UnlockCard>(num3, out unlockCard, false) && !unlockCard.Effects.IsNullOrEmpty<UnlockEffect>())
					{
						foreach (UnlockEffect unlockEffect in unlockCard.Effects)
						{
							FranchiseEffect franchiseEffect = unlockEffect as FranchiseEffect;
							if (franchiseEffect != null)
							{
								num2 += franchiseEffect.IncreasedBaseDishCount;
							}
						}
					}
				}
				this.Selector.RequiresAdditionalBase = num2 > 0;
			}
			base.SetComponent<SFranchiseSelector>(data.Target, this.Selector);
			foreach (Entity entity2 in this.ViewerEntities)
			{
				data.Context.Set<CFranchiseCardViewer>(entity2, default(CFranchiseCardViewer));
			}
		}

		// Token: 0x06000079 RID: 121 RVA: 0x000040BC File Offset: 0x000022BC
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
		}

		// Token: 0x04000061 RID: 97
		private EntityQuery CardViewers;

		// Token: 0x04000062 RID: 98
		private EntityQuery SpeedrunDishes;

		// Token: 0x04000063 RID: 99
		private SFranchiseSelector Selector;

		// Token: 0x04000064 RID: 100
		private DynamicBuffer<CAvailableFranchises> Available;

		// Token: 0x04000065 RID: 101
		private NativeArray<Entity> ViewerEntities;

		// Token: 0x04000066 RID: 102
		private NativeArray<Entity> SpeedrunDishEntities;
	}
}
