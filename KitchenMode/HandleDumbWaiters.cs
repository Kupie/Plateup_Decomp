using System;
using Unity.Collections;
using Unity.Entities;

namespace Kitchen
{
	// Token: 0x020001FE RID: 510
	public class HandleDumbWaiters : ItemInteractionSystem
	{
		// Token: 0x0600053D RID: 1341 RVA: 0x00015CB4 File Offset: 0x00013EB4
		protected override void Initialise()
		{
			base.Initialise();
			this.DumbWaiters = base.GetEntityQuery(new ComponentType[]
			{
				typeof(CApplianceDumbWaiter),
				typeof(CItemHolder)
			});
			base.RequireForUpdate(this.DumbWaiters);
		}

		// Token: 0x0600053E RID: 1342 RVA: 0x00015D11 File Offset: 0x00013F11
		protected override bool BeforeRun()
		{
			base.BeforeRun();
			this.WaiterEntities = this.DumbWaiters.ToEntityArray(Allocator.TempJob);
			return true;
		}

		// Token: 0x0600053F RID: 1343 RVA: 0x00015D2D File Offset: 0x00013F2D
		protected override void AfterRun()
		{
			base.AfterRun();
			this.WaiterEntities.Dispose();
		}

		// Token: 0x06000540 RID: 1344 RVA: 0x00015D40 File Offset: 0x00013F40
		protected override bool IsPossible(ref InteractionData data)
		{
			return base.Has<CApplianceDumbWaiter>(data.Target) && base.Has<CItemHolder>(data.Target);
		}

		// Token: 0x06000541 RID: 1345 RVA: 0x00015D64 File Offset: 0x00013F64
		protected override void Perform(ref InteractionData data)
		{
			if (base.HasComponent<CIsInactive>(data.Target))
			{
				data.Context.Remove<CIsInactive>(data.Target);
				int length = this.WaiterEntities.Length;
				for (int i = 0; i < length; i++)
				{
					Entity entity = this.WaiterEntities[i];
					if (!base.HasComponent<CIsInactive>(entity) && entity != data.Target)
					{
						data.Context.Add<CIsInactive>(entity);
					}
					Entity heldItem = base.GetComponent<CItemHolder>(entity).HeldItem;
					if (heldItem != default(Entity))
					{
						data.Context.UpdateHolder(heldItem, data.Target);
					}
				}
				return;
			}
			data.Context.Add<CIsInactive>(data.Target);
		}

		// Token: 0x06000543 RID: 1347 RVA: 0x00015E26 File Offset: 0x00014026
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
		}

		// Token: 0x0400048C RID: 1164
		private EntityQuery DumbWaiters;

		// Token: 0x0400048D RID: 1165
		private NativeArray<Entity> WaiterEntities;
	}
}
