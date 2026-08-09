using System;
using KitchenData;
using Unity.Collections;
using Unity.Collections.LowLevel.Unsafe;
using Unity.Entities;
using Unity.Entities.CodeGeneratedJobForEach;
using Unity.Profiling;

namespace Kitchen
{
	// Token: 0x02000232 RID: 562
	public class ApplyItemTypeChanges : GenericSystemBase
	{
		// Token: 0x060006B9 RID: 1721 RVA: 0x0001BC2F File Offset: 0x00019E2F
		protected override void Initialise()
		{
			base.Initialise();
			this.ChangeItemTypeQuery = base.GetEntityQuery(new ComponentType[] { typeof(CChangeItemType) });
			base.RequireForUpdate(this.ChangeItemTypeQuery);
		}

		// Token: 0x060006BA RID: 1722 RVA: 0x0001BC6C File Offset: 0x00019E6C
		protected override void OnUpdate()
		{
			ApplyItemTypeChanges.<>c__DisplayClass2_0 CS$<>8__locals1 = default(ApplyItemTypeChanges.<>c__DisplayClass2_0);
			EntityCommandBuffer entityCommandBuffer = new EntityCommandBuffer(Allocator.TempJob);
			CS$<>8__locals1.ctx = new EntityContext(base.EntityManager, entityCommandBuffer);
			ForEachLambdaJobDescription entities = base.Entities;
			ApplyItemTypeChanges.<>c__DisplayClass_OnUpdate_LambdaJob0 <>c__DisplayClass_OnUpdate_LambdaJob = default(ApplyItemTypeChanges.<>c__DisplayClass_OnUpdate_LambdaJob0);
			<>c__DisplayClass_OnUpdate_LambdaJob.ScheduleTimeInitialize(this, ref CS$<>8__locals1);
			base.CompleteDependency();
			EntityQuery entityQuery = this.<>OnUpdate_LambdaJob0_entityQuery;
			InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst = ApplyItemTypeChanges.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst;
			this.<>OnUpdate_LambdaJob0_profilerMarker.Begin();
			try
			{
				InternalCompilerInterface.RunJobChunk<ApplyItemTypeChanges.<>c__DisplayClass_OnUpdate_LambdaJob0>(ref <>c__DisplayClass_OnUpdate_LambdaJob, entityQuery, s_RunWithoutJobSystemDelegateFieldNoBurst);
			}
			finally
			{
				this.<>OnUpdate_LambdaJob0_profilerMarker.End();
			}
			<>c__DisplayClass_OnUpdate_LambdaJob.WriteToDisplayClass(ref CS$<>8__locals1);
			entityCommandBuffer.Playback(base.EntityManager);
			entityCommandBuffer.Dispose();
			base.EntityManager.RemoveComponent(this.ChangeItemTypeQuery, typeof(CChangeItemType));
		}

		// Token: 0x060006BC RID: 1724 RVA: 0x0001BD74 File Offset: 0x00019F74
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
			this.<>OnUpdate_LambdaJob0_entityQuery = ApplyItemTypeChanges.<>GetEntityQuery_ForOnUpdate_LambdaJob0_From(this);
			ApplyItemTypeChanges.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst = new InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate(ApplyItemTypeChanges.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem);
			this.<>OnUpdate_LambdaJob0_profilerMarker = new ProfilerMarker("OnUpdate_LambdaJob0");
		}

		// Token: 0x060006BD RID: 1725 RVA: 0x0001BDAC File Offset: 0x00019FAC
		public static EntityQuery <>GetEntityQuery_ForOnUpdate_LambdaJob0_From(ComponentSystemBase componentSystem)
		{
			EntityQueryDesc[] array = new EntityQueryDesc[1];
			EntityQueryDesc entityQueryDesc = new EntityQueryDesc();
			array[0] = entityQueryDesc;
			entityQueryDesc.All = new ComponentType[]
			{
				ComponentType.ReadOnly<CItem>(),
				ComponentType.ReadOnly<CChangeItemType>()
			};
			return componentSystem.GetEntityQuery(array);
		}

		// Token: 0x040005DD RID: 1501
		private EntityQuery ChangeItemTypeQuery;

		// Token: 0x040005DE RID: 1502
		private EntityQuery <>OnUpdate_LambdaJob0_entityQuery;

		// Token: 0x040005DF RID: 1503
		private ProfilerMarker <>OnUpdate_LambdaJob0_profilerMarker;

		// Token: 0x02000234 RID: 564
		[DOTSCompilerGenerated]
		private struct <>c__DisplayClass_OnUpdate_LambdaJob0 : IJobChunk
		{
			// Token: 0x060006C0 RID: 1728 RVA: 0x0001BE34 File Offset: 0x0001A034
			internal void OriginalLambdaBody(Entity e, in CItem item, in CChangeItemType change)
			{
				bool flag = change.CollapseComponents;
				ItemGroup itemGroup;
				if (GameData.Main.TryGet<ItemGroup>(change.NewID, out itemGroup, false))
				{
					flag |= itemGroup.AutoCollapsing;
				}
				this.ctx.ChangeItemType(e, change.NewID, flag, change.ApplyProcessToComponents, change.MakeSelfSplittable);
			}

			// Token: 0x060006C1 RID: 1729 RVA: 0x0001BE85 File Offset: 0x0001A085
			public void ReadFromDisplayClass(ref ApplyItemTypeChanges.<>c__DisplayClass2_0 displayClass)
			{
				this.ctx = displayClass.ctx;
			}

			// Token: 0x060006C2 RID: 1730 RVA: 0x0001BE93 File Offset: 0x0001A093
			public void WriteToDisplayClass(ref ApplyItemTypeChanges.<>c__DisplayClass2_0 displayClass)
			{
				displayClass.ctx = this.ctx;
			}

			// Token: 0x060006C3 RID: 1731 RVA: 0x0001BEA4 File Offset: 0x0001A0A4
			public unsafe void Execute(ArchetypeChunk chunk, int chunkIndex, int firstEntityIndex)
			{
				ApplyItemTypeChanges.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes = this._lambdaParameterValueProviders.PrepareToExecuteOnEntitiesInMethod(ref chunk, chunkIndex, firstEntityIndex);
				this._runtimes = &runtimes;
				this.IterateEntities(ref chunk, ref *this._runtimes);
			}

			// Token: 0x060006C4 RID: 1732 RVA: 0x0001BEE8 File Offset: 0x0001A0E8
			public unsafe void IterateEntities(ref ArchetypeChunk chunk, ref ApplyItemTypeChanges.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes)
			{
				int count = chunk.Count;
				for (int i = 0; i < count; i++)
				{
					this.OriginalLambdaBody(*runtimes.runtime_e.For(i), runtimes.runtime_item.For(i), runtimes.runtime_change.For(i));
				}
			}

			// Token: 0x060006C5 RID: 1733 RVA: 0x0001BF5B File Offset: 0x0001A15B
			public void ScheduleTimeInitialize(ApplyItemTypeChanges componentSystem, ref ApplyItemTypeChanges.<>c__DisplayClass2_0 displayClass)
			{
				this._lambdaParameterValueProviders.ScheduleTimeInitialize(componentSystem);
				this.ReadFromDisplayClass(ref displayClass);
			}

			// Token: 0x060006C6 RID: 1734 RVA: 0x0001BF74 File Offset: 0x0001A174
			public unsafe static void RunWithoutJobSystem(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
			{
				ref ApplyItemTypeChanges.<>c__DisplayClass_OnUpdate_LambdaJob0 ptr = ref UnsafeUtility.AsRef<ApplyItemTypeChanges.<>c__DisplayClass_OnUpdate_LambdaJob0>(jobData);
				(ref ptr).RunWithoutJobs(ref *archetypeChunkIterator);
			}

			// Token: 0x040005E1 RID: 1505
			public EntityContext ctx;

			// Token: 0x040005E2 RID: 1506
			private ApplyItemTypeChanges.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders _lambdaParameterValueProviders;

			// Token: 0x040005E3 RID: 1507
			[NativeDisableUnsafePtrRestriction]
			private unsafe ApplyItemTypeChanges.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes* _runtimes;

			// Token: 0x040005E4 RID: 1508
			static InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst;

			// Token: 0x02000235 RID: 565
			private struct LambdaParameterValueProviders
			{
				// Token: 0x060006C7 RID: 1735 RVA: 0x0001BF95 File Offset: 0x0001A195
				public void ScheduleTimeInitialize(ApplyItemTypeChanges componentSystem)
				{
					this.forParameter_e.ScheduleTimeInitialize(componentSystem, true);
					this.forParameter_item.ScheduleTimeInitialize(componentSystem, true);
					this.forParameter_change.ScheduleTimeInitialize(componentSystem, true);
				}

				// Token: 0x060006C8 RID: 1736 RVA: 0x0001BFC0 File Offset: 0x0001A1C0
				public ApplyItemTypeChanges.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes PrepareToExecuteOnEntitiesInMethod(ref ArchetypeChunk p0, int p1, int p2)
				{
					return new ApplyItemTypeChanges.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes
					{
						runtime_e = this.forParameter_e.PrepareToExecuteOnEntitiesIn(ref p0),
						runtime_item = this.forParameter_item.PrepareToExecuteOnEntitiesIn(ref p0),
						runtime_change = this.forParameter_change.PrepareToExecuteOnEntitiesIn(ref p0)
					};
				}

				// Token: 0x040005E5 RID: 1509
				[ReadOnly]
				private LambdaParameterValueProvider_Entity forParameter_e;

				// Token: 0x040005E6 RID: 1510
				[ReadOnly]
				private LambdaParameterValueProvider_IComponentData<CItem> forParameter_item;

				// Token: 0x040005E7 RID: 1511
				[ReadOnly]
				private LambdaParameterValueProvider_IComponentData<CChangeItemType> forParameter_change;

				// Token: 0x02000236 RID: 566
				public struct Runtimes
				{
					// Token: 0x040005E8 RID: 1512
					public LambdaParameterValueProvider_Entity.Runtime runtime_e;

					// Token: 0x040005E9 RID: 1513
					public LambdaParameterValueProvider_IComponentData<CItem>.Runtime runtime_item;

					// Token: 0x040005EA RID: 1514
					public LambdaParameterValueProvider_IComponentData<CChangeItemType>.Runtime runtime_change;
				}
			}
		}
	}
}
