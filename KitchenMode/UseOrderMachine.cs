using System;
using Unity.Collections;
using Unity.Entities;

namespace Kitchen
{
	// Token: 0x02000203 RID: 515
	public class UseOrderMachine : ItemInteractionSystem
	{
		// Token: 0x0600055A RID: 1370 RVA: 0x000166F8 File Offset: 0x000148F8
		protected override void Initialise()
		{
			base.Initialise();
			this.ReadyToOrder = base.GetEntityQuery(new ComponentType[] { typeof(CGroupReadyToOrder) });
			this.Reorderable = base.GetEntityQuery(new EntityQueryDesc[] { new QueryHelper().All(new ComponentType[]
			{
				typeof(CGroupAwaitingOrder),
				typeof(CWaitingForItem)
			}).None(new ComponentType[] { typeof(CGroupHasChangedMind) }) });
		}

		// Token: 0x0600055B RID: 1371 RVA: 0x000167AA File Offset: 0x000149AA
		protected override bool BeforeRun()
		{
			base.BeforeRun();
			this.OrderTargets = this.ReadyToOrder.ToEntityArray(Allocator.TempJob);
			this.ReOrderTargets = this.Reorderable.ToEntityArray(Allocator.TempJob);
			this.OrderOffset = 0;
			this.ReOrderOffset = 0;
			return true;
		}

		// Token: 0x0600055C RID: 1372 RVA: 0x000167E6 File Offset: 0x000149E6
		protected override void AfterRun()
		{
			base.AfterRun();
			this.OrderTargets.Dispose();
			this.ReOrderTargets.Dispose();
		}

		// Token: 0x0600055D RID: 1373 RVA: 0x00016804 File Offset: 0x00014A04
		protected override bool IsPossible(ref InteractionData data)
		{
			return base.Has<CApplianceOrderMachine>(data.Target);
		}

		// Token: 0x0600055E RID: 1374 RVA: 0x00016818 File Offset: 0x00014A18
		protected override void Perform(ref InteractionData data)
		{
			if (base.GetComponent<CApplianceOrderMachine>(data.Target).IsReorderMachine)
			{
				Entity nextReorderGroup = this.GetNextReorderGroup();
				if (nextReorderGroup != default(Entity))
				{
					data.Context.Add<CGroupForceChangedMind>(nextReorderGroup);
					return;
				}
			}
			else if (this.OrderTargets.Length > this.OrderOffset)
			{
				int orderOffset = this.OrderOffset;
				this.OrderOffset = orderOffset + 1;
				data.Context.Add<CGroupPromptedForOrder>(this.OrderTargets[orderOffset]);
			}
		}

		// Token: 0x0600055F RID: 1375 RVA: 0x00016898 File Offset: 0x00014A98
		private Entity GetNextReorderGroup()
		{
			for (int i = this.ReOrderOffset; i < this.ReOrderTargets.Length; i++)
			{
				Entity entity = this.ReOrderTargets[i];
				DynamicBuffer<CWaitingForItem> buffer = base.GetBuffer<CWaitingForItem>(entity);
				bool flag = true;
				using (NativeArray<CWaitingForItem>.Enumerator enumerator = buffer.GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						if (enumerator.Current.Satisfied)
						{
							flag = false;
							break;
						}
					}
				}
				if (flag)
				{
					return entity;
				}
			}
			return default(Entity);
		}

		// Token: 0x06000561 RID: 1377 RVA: 0x00015E26 File Offset: 0x00014026
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
		}

		// Token: 0x04000495 RID: 1173
		private EntityQuery ReadyToOrder;

		// Token: 0x04000496 RID: 1174
		private EntityQuery Reorderable;

		// Token: 0x04000497 RID: 1175
		private NativeArray<Entity> OrderTargets;

		// Token: 0x04000498 RID: 1176
		private NativeArray<Entity> ReOrderTargets;

		// Token: 0x04000499 RID: 1177
		private int OrderOffset;

		// Token: 0x0400049A RID: 1178
		private int ReOrderOffset;
	}
}
