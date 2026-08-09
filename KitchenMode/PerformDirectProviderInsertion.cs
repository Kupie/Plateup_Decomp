using System;
using System.Collections.Generic;
using Unity.Entities;

namespace Kitchen
{
	// Token: 0x0200026B RID: 619
	public class PerformDirectProviderInsertion : ItemInteractionSystem
	{
		// Token: 0x060006AE RID: 1710 RVA: 0x0001BC77 File Offset: 0x00019E77
		protected override bool BeforeRun()
		{
			this.ActedEntities.Clear();
			return true;
		}

		// Token: 0x060006AF RID: 1711 RVA: 0x0001BC88 File Offset: 0x00019E88
		protected override bool IsPossible(ref InteractionData data)
		{
			if (this.ActedEntities.Contains(data.Attempt.Target))
			{
				return false;
			}
			if (!base.Require<CItemProvider>(data.Target, out this.Provider))
			{
				return false;
			}
			if (!this.Provider.DirectInsertionOnly)
			{
				return false;
			}
			if (this.Provider.Available == 0 && this.Provider.Maximum != 0)
			{
				return false;
			}
			CItemHolder citemHolder;
			if (base.Require<CItemHolder>(data.Target, out citemHolder) && citemHolder.HeldItem != default(Entity))
			{
				this.FutureHolder = data.Target;
				this.TargetItem = citemHolder;
				return !(this.TargetItem == default(Entity)) && !base.Has<CHeldAppliance>(this.TargetItem) && base.Has<CItem>(this.TargetItem) && data.Context.AttemptItemMerge(out this.NewEntity, this.TargetItem, this.Provider.ProvidedItem, this.Provider.ProvidedComponents, !data.ShouldAct);
			}
			return false;
		}

		// Token: 0x060006B0 RID: 1712 RVA: 0x0001BDA0 File Offset: 0x00019FA0
		protected override void Perform(ref InteractionData data)
		{
			this.ActedEntities.Add(data.Attempt.Target);
			data.Context.Destroy(this.TargetItem);
			data.Context.UpdateHolder(this.NewEntity, this.FutureHolder);
			if (this.Provider.Maximum > 0)
			{
				this.Provider.Available = this.Provider.Available - 1;
				base.Set<CItemProvider>(data.Target, this.Provider);
			}
		}

		// Token: 0x060006B2 RID: 1714 RVA: 0x00015E26 File Offset: 0x00014026
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
		}

		// Token: 0x040005EC RID: 1516
		private CItemProvider Provider;

		// Token: 0x040005ED RID: 1517
		private Entity TargetItem;

		// Token: 0x040005EE RID: 1518
		private Entity FutureHolder;

		// Token: 0x040005EF RID: 1519
		private Entity NewEntity;

		// Token: 0x040005F0 RID: 1520
		private HashSet<Entity> ActedEntities = new HashSet<Entity>();
	}
}
