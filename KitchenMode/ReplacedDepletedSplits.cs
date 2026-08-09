using System;
using System.Collections.Generic;
using KitchenData;
using Unity.Collections;
using Unity.Collections.LowLevel.Unsafe;
using Unity.Entities;
using Unity.Entities.CodeGeneratedJobForEach;
using Unity.Profiling;

namespace Kitchen
{
	// Token: 0x0200063E RID: 1598
	public class ReplacedDepletedSplits : GameSystemBase
	{
		// Token: 0x06001250 RID: 4688 RVA: 0x0004F15C File Offset: 0x0004D35C
		protected override void OnUpdate()
		{
			ReplacedDepletedSplits.<>c__DisplayClass0_0 CS$<>8__locals1 = default(ReplacedDepletedSplits.<>c__DisplayClass0_0);
			CS$<>8__locals1.<>4__this = this;
			EntityCommandBuffer commandBuffer = base.GetCommandBuffer(ECB.End);
			CS$<>8__locals1.ctx = new EntityContext(base.EntityManager, commandBuffer);
			ForEachLambdaJobDescription entities = base.Entities;
			ReplacedDepletedSplits.<>c__DisplayClass_OnUpdate_LambdaJob0 <>c__DisplayClass_OnUpdate_LambdaJob = default(ReplacedDepletedSplits.<>c__DisplayClass_OnUpdate_LambdaJob0);
			<>c__DisplayClass_OnUpdate_LambdaJob.ScheduleTimeInitialize(this, ref CS$<>8__locals1);
			base.CompleteDependency();
			EntityQuery entityQuery = this.<>OnUpdate_LambdaJob0_entityQuery;
			InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst = ReplacedDepletedSplits.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst;
			this.<>OnUpdate_LambdaJob0_profilerMarker.Begin();
			try
			{
				InternalCompilerInterface.RunJobChunk<ReplacedDepletedSplits.<>c__DisplayClass_OnUpdate_LambdaJob0>(ref <>c__DisplayClass_OnUpdate_LambdaJob, entityQuery, s_RunWithoutJobSystemDelegateFieldNoBurst);
			}
			finally
			{
				this.<>OnUpdate_LambdaJob0_profilerMarker.End();
			}
			<>c__DisplayClass_OnUpdate_LambdaJob.WriteToDisplayClass(ref CS$<>8__locals1);
		}

		// Token: 0x06001252 RID: 4690 RVA: 0x0004F22C File Offset: 0x0004D42C
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
			this.<>OnUpdate_LambdaJob0_entityQuery = ReplacedDepletedSplits.<>GetEntityQuery_ForOnUpdate_LambdaJob0_From(this);
			ReplacedDepletedSplits.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst = new InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate(ReplacedDepletedSplits.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem);
			this.<>OnUpdate_LambdaJob0_profilerMarker = new ProfilerMarker("OnUpdate_LambdaJob0");
		}

		// Token: 0x06001253 RID: 4691 RVA: 0x0004F264 File Offset: 0x0004D464
		public static EntityQuery <>GetEntityQuery_ForOnUpdate_LambdaJob0_From(ComponentSystemBase componentSystem)
		{
			EntityQueryDesc[] array = new EntityQueryDesc[1];
			EntityQueryDesc entityQueryDesc = new EntityQueryDesc();
			array[0] = entityQueryDesc;
			entityQueryDesc.All = new ComponentType[]
			{
				ComponentType.ReadOnly<CItem>(),
				ComponentType.ReadOnly<CSplittableItem>()
			};
			return componentSystem.GetEntityQuery(array);
		}

		// Token: 0x04001208 RID: 4616
		private EntityQuery <>OnUpdate_LambdaJob0_entityQuery;

		// Token: 0x04001209 RID: 4617
		private ProfilerMarker <>OnUpdate_LambdaJob0_profilerMarker;

		// Token: 0x02000640 RID: 1600
		[DOTSCompilerGenerated]
		private struct <>c__DisplayClass_OnUpdate_LambdaJob0 : IJobChunk
		{
			// Token: 0x06001256 RID: 4694 RVA: 0x0004F2EC File Offset: 0x0004D4EC
			internal void OriginalLambdaBody(Entity e, in CItem item_info, in CSplittableItem split)
			{
				if (split.RemainingCount > 0)
				{
					return;
				}
				if (split.SplitAsSelf)
				{
					return;
				}
				Item item;
				if (!this.<>4__this.Data.TryGet<Item>(item_info, out item, true))
				{
					return;
				}
				List<Item> splitDepletedItems = item.SplitDepletedItems;
				if (splitDepletedItems.Count > 0)
				{
					int id = splitDepletedItems.Random<Item>().ID;
					this.ctx.Set<CChangeItemType>(e, new CChangeItemType
					{
						NewID = id,
						CollapseComponents = !split.CopySplit,
						MakeSelfSplittable = (id == item.SplitSubItem.ID)
					});
					return;
				}
				this.ctx.Destroy(e);
				this.ctx.UpdateHolder(e, default(Entity));
			}

			// Token: 0x06001257 RID: 4695 RVA: 0x0004F3AE File Offset: 0x0004D5AE
			public void ReadFromDisplayClass(ref ReplacedDepletedSplits.<>c__DisplayClass0_0 displayClass)
			{
				this.<>4__this = displayClass.<>4__this;
				this.ctx = displayClass.ctx;
			}

			// Token: 0x06001258 RID: 4696 RVA: 0x0004F3C8 File Offset: 0x0004D5C8
			public void WriteToDisplayClass(ref ReplacedDepletedSplits.<>c__DisplayClass0_0 displayClass)
			{
				displayClass.<>4__this = this.<>4__this;
				displayClass.ctx = this.ctx;
			}

			// Token: 0x06001259 RID: 4697 RVA: 0x0004F3E4 File Offset: 0x0004D5E4
			public unsafe void Execute(ArchetypeChunk chunk, int chunkIndex, int firstEntityIndex)
			{
				ReplacedDepletedSplits.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes = this._lambdaParameterValueProviders.PrepareToExecuteOnEntitiesInMethod(ref chunk, chunkIndex, firstEntityIndex);
				this._runtimes = &runtimes;
				this.IterateEntities(ref chunk, ref *this._runtimes);
			}

			// Token: 0x0600125A RID: 4698 RVA: 0x0004F428 File Offset: 0x0004D628
			public unsafe void IterateEntities(ref ArchetypeChunk chunk, ref ReplacedDepletedSplits.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes)
			{
				int count = chunk.Count;
				for (int i = 0; i < count; i++)
				{
					this.OriginalLambdaBody(*runtimes.runtime_e.For(i), runtimes.runtime_item_info.For(i), runtimes.runtime_split.For(i));
				}
			}

			// Token: 0x0600125B RID: 4699 RVA: 0x0004F49B File Offset: 0x0004D69B
			public void ScheduleTimeInitialize(ReplacedDepletedSplits componentSystem, ref ReplacedDepletedSplits.<>c__DisplayClass0_0 displayClass)
			{
				this._lambdaParameterValueProviders.ScheduleTimeInitialize(componentSystem);
				this.ReadFromDisplayClass(ref displayClass);
			}

			// Token: 0x0600125C RID: 4700 RVA: 0x0004F4B4 File Offset: 0x0004D6B4
			public unsafe static void RunWithoutJobSystem(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
			{
				ref ReplacedDepletedSplits.<>c__DisplayClass_OnUpdate_LambdaJob0 ptr = ref UnsafeUtility.AsRef<ReplacedDepletedSplits.<>c__DisplayClass_OnUpdate_LambdaJob0>(jobData);
				(ref ptr).RunWithoutJobs(ref *archetypeChunkIterator);
			}

			// Token: 0x0400120C RID: 4620
			public ReplacedDepletedSplits <>4__this;

			// Token: 0x0400120D RID: 4621
			public EntityContext ctx;

			// Token: 0x0400120E RID: 4622
			private ReplacedDepletedSplits.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders _lambdaParameterValueProviders;

			// Token: 0x0400120F RID: 4623
			[NativeDisableUnsafePtrRestriction]
			private unsafe ReplacedDepletedSplits.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes* _runtimes;

			// Token: 0x04001210 RID: 4624
			static InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst;

			// Token: 0x02000641 RID: 1601
			private struct LambdaParameterValueProviders
			{
				// Token: 0x0600125D RID: 4701 RVA: 0x0004F4D5 File Offset: 0x0004D6D5
				public void ScheduleTimeInitialize(ReplacedDepletedSplits componentSystem)
				{
					this.forParameter_e.ScheduleTimeInitialize(componentSystem, true);
					this.forParameter_item_info.ScheduleTimeInitialize(componentSystem, true);
					this.forParameter_split.ScheduleTimeInitialize(componentSystem, true);
				}

				// Token: 0x0600125E RID: 4702 RVA: 0x0004F500 File Offset: 0x0004D700
				public ReplacedDepletedSplits.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes PrepareToExecuteOnEntitiesInMethod(ref ArchetypeChunk p0, int p1, int p2)
				{
					return new ReplacedDepletedSplits.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes
					{
						runtime_e = this.forParameter_e.PrepareToExecuteOnEntitiesIn(ref p0),
						runtime_item_info = this.forParameter_item_info.PrepareToExecuteOnEntitiesIn(ref p0),
						runtime_split = this.forParameter_split.PrepareToExecuteOnEntitiesIn(ref p0)
					};
				}

				// Token: 0x04001211 RID: 4625
				[ReadOnly]
				private LambdaParameterValueProvider_Entity forParameter_e;

				// Token: 0x04001212 RID: 4626
				[ReadOnly]
				private LambdaParameterValueProvider_IComponentData<CItem> forParameter_item_info;

				// Token: 0x04001213 RID: 4627
				[ReadOnly]
				private LambdaParameterValueProvider_IComponentData<CSplittableItem> forParameter_split;

				// Token: 0x02000642 RID: 1602
				public struct Runtimes
				{
					// Token: 0x04001214 RID: 4628
					public LambdaParameterValueProvider_Entity.Runtime runtime_e;

					// Token: 0x04001215 RID: 4629
					public LambdaParameterValueProvider_IComponentData<CItem>.Runtime runtime_item_info;

					// Token: 0x04001216 RID: 4630
					public LambdaParameterValueProvider_IComponentData<CSplittableItem>.Runtime runtime_split;
				}
			}
		}
	}
}
