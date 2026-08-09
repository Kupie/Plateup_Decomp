using System;
using Unity.Entities;
using UnityEngine;

namespace Kitchen
{
	// Token: 0x020000D4 RID: 212
	public class SelectHeatLevel : ItemInteractionSystem
	{
		// Token: 0x1700000F RID: 15
		// (get) Token: 0x06000243 RID: 579 RVA: 0x00003FE3 File Offset: 0x000021E3
		protected override bool AllowActOrGrab
		{
			get
			{
				return true;
			}
		}

		// Token: 0x06000244 RID: 580 RVA: 0x0000E6B9 File Offset: 0x0000C8B9
		protected override void Initialise()
		{
			base.Initialise();
			this.HeatSelectors = base.GetEntityQuery(new ComponentType[] { typeof(SHeatSelector) });
		}

		// Token: 0x06000245 RID: 581 RVA: 0x0000E6EC File Offset: 0x0000C8EC
		protected override bool BeforeRun()
		{
			if (!base.Has<SDishPedestal>())
			{
				return false;
			}
			int dish = base.GetOrDefault<SPrimaryDish>().Dish;
			this.HeatSelectors.RunForEach(delegate(Entity e, SHeatSelector hs)
			{
				hs.Dish = dish;
				hs.Max = ((dish != 0) ? Achievements.GetMaxHeat(dish) : 0);
				hs.Min = ((dish != 0) ? Achievements.GetMinHeat(dish) : 0);
				hs.Current = Mathf.Clamp(hs.Current, hs.Min, hs.Max);
				hs.HasAnyHeat = Achievements.HasAnyHeat();
				this.Set<SHeatSelector>(e, hs);
				if (hs.Current == 0 && (hs.Max != 0 || hs.Min != 0))
				{
					this.Unset<ManageFranchiseTutorialIndicators.CHideIndicator>(e);
					return;
				}
				this.Set<ManageFranchiseTutorialIndicators.CHideIndicator>(e, default(ManageFranchiseTutorialIndicators.CHideIndicator));
			});
			return true;
		}

		// Token: 0x06000246 RID: 582 RVA: 0x0000E73C File Offset: 0x0000C93C
		protected override bool IsPossible(ref InteractionData data)
		{
			if (!base.Require<SHeatSelector>(data.Target, out this.Selector))
			{
				return false;
			}
			int num = ((data.Attempt.Type == InteractionType.Act) ? 1 : (-1));
			return Mathf.Clamp(this.Selector.Current + num, this.Selector.Min, this.Selector.Max) != this.Selector.Current;
		}

		// Token: 0x06000247 RID: 583 RVA: 0x0000E7AC File Offset: 0x0000C9AC
		protected override void Perform(ref InteractionData data)
		{
			int num = ((data.Attempt.Type == InteractionType.Act) ? 1 : (-1));
			this.Selector.Current = Mathf.Clamp(this.Selector.Current + num, this.Selector.Min, this.Selector.Max);
			data.Context.Set<SHeatSelector>(data.Target, this.Selector);
		}

		// Token: 0x06000249 RID: 585 RVA: 0x000040BC File Offset: 0x000022BC
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
		}

		// Token: 0x0400021E RID: 542
		private SHeatSelector Selector;

		// Token: 0x0400021F RID: 543
		private EntityQuery HeatSelectors;
	}
}
