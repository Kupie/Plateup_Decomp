using System;
using KitchenData;
using Unity.Entities;

namespace Kitchen
{
	// Token: 0x02000201 RID: 513
	[UpdateAfter(typeof(PickUpAndDropAppliance))]
	public class PickUpAppliance : PickUpAndDropAppliance
	{
		// Token: 0x06000550 RID: 1360 RVA: 0x000164F8 File Offset: 0x000146F8
		protected override bool IsPossible(ref InteractionData data)
		{
			return base.Require<CPosition>(data.Interactor, out this.Position) && base.Require<CPosition>(data.Target, out this.TargetPosition) && base.Require<CItemHolder>(data.Interactor, out this.Holder) && !(this.Holder.HeldItem != default(Entity)) && this.Perform(ref data, false);
		}

		// Token: 0x06000551 RID: 1361 RVA: 0x00015F67 File Offset: 0x00014167
		protected override void Perform(ref InteractionData data)
		{
			this.Perform(ref data, data.ShouldAct);
		}

		// Token: 0x06000552 RID: 1362 RVA: 0x0001656C File Offset: 0x0001476C
		protected override bool Perform(ref InteractionData data, bool should_act)
		{
			CAttemptingInteraction attempt = data.Attempt;
			bool flag = false;
			flag |= this.PerformPickUp(data.Context, data.Interactor, ref attempt, in this.Position, data.ShouldAct && should_act, OccupancyLayer.Default);
			if (should_act)
			{
				this.MadeChanges = this.MadeChanges || flag;
			}
			return flag;
		}

		// Token: 0x06000553 RID: 1363 RVA: 0x000165BC File Offset: 0x000147BC
		protected new bool PerformPickUp(EntityContext ctx, Entity player, ref CAttemptingInteraction interact, in CPosition pos, bool should_act, OccupancyLayer layer)
		{
			Entity target = interact.Target;
			if (!base.TileManager.CanReach(pos, this.TargetPosition, false))
			{
				return false;
			}
			CAppliance cappliance;
			if (!base.Require<CAppliance>(target, out cappliance))
			{
				return false;
			}
			if (base.Has<CHeldAppliance>(target))
			{
				return false;
			}
			if (base.Has<CImmovable>(target))
			{
				return false;
			}
			if (should_act)
			{
				ctx.Add<CHeldAppliance>(target);
				ctx.Add<CHeldBy>(target);
				ctx.Add<CRemoveView>(target);
				ctx.Set<CRequiresView>(target, new CRequiresView
				{
					Type = ViewType.HeldAppliance
				});
				ctx.Set<CHeldBy>(target, new CHeldBy
				{
					Holder = player
				});
				ctx.Set<CPosition>(target, CPosition.Hidden);
				ctx.Set<CItemHolder>(player, new CItemHolder
				{
					HeldItem = target
				});
				base.TileManager.SetOccupant(interact.Location, default(Entity), cappliance.Layer);
			}
			interact.Result = (should_act ? InteractionResult.Performed : InteractionResult.Possible);
			return true;
		}

		// Token: 0x06000555 RID: 1365 RVA: 0x000166CF File Offset: 0x000148CF
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
		}

		// Token: 0x04000493 RID: 1171
		protected CPosition TargetPosition;
	}
}
