using System;
using Unity.Burst;
using Unity.Collections;
using Unity.Collections.LowLevel.Unsafe;
using Unity.Entities;
using Unity.Entities.CodeGeneratedJobForEach;
using Unity.Profiling;

namespace Kitchen
{
	// Token: 0x02000061 RID: 97
	public class DestroyWhenNotHolding : GenericSystemBase
	{
		// Token: 0x06000090 RID: 144 RVA: 0x000042C4 File Offset: 0x000024C4
		protected override void OnUpdate()
		{
			DestroyWhenNotHolding.<>c__DisplayClass0_0 CS$<>8__locals1 = default(DestroyWhenNotHolding.<>c__DisplayClass0_0);
			CS$<>8__locals1.<>4__this = this;
			CS$<>8__locals1.ecb = base.GetCommandBuffer(ECB.End);
			ForEachLambdaJobDescription entities = base.Entities;
			DestroyWhenNotHolding.<>c__DisplayClass_OnUpdate_LambdaJob0 <>c__DisplayClass_OnUpdate_LambdaJob = default(DestroyWhenNotHolding.<>c__DisplayClass_OnUpdate_LambdaJob0);
			<>c__DisplayClass_OnUpdate_LambdaJob.ScheduleTimeInitialize(this, ref CS$<>8__locals1);
			base.CompleteDependency();
			EntityQuery entityQuery = this.<>OnUpdate_LambdaJob0_entityQuery;
			InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst = DestroyWhenNotHolding.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst;
			this.<>OnUpdate_LambdaJob0_profilerMarker.Begin();
			try
			{
				InternalCompilerInterface.RunJobChunk<DestroyWhenNotHolding.<>c__DisplayClass_OnUpdate_LambdaJob0>(ref <>c__DisplayClass_OnUpdate_LambdaJob, entityQuery, s_RunWithoutJobSystemDelegateFieldNoBurst);
			}
			finally
			{
				this.<>OnUpdate_LambdaJob0_profilerMarker.End();
			}
			<>c__DisplayClass_OnUpdate_LambdaJob.WriteToDisplayClass(ref CS$<>8__locals1);
		}

		// Token: 0x06000092 RID: 146 RVA: 0x0000437C File Offset: 0x0000257C
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
			this.<>OnUpdate_LambdaJob0_entityQuery = DestroyWhenNotHolding.<>GetEntityQuery_ForOnUpdate_LambdaJob0_From(this);
			DestroyWhenNotHolding.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst = new InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate(DestroyWhenNotHolding.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem);
			this.<>OnUpdate_LambdaJob0_profilerMarker = new ProfilerMarker("OnUpdate_LambdaJob0");
		}

		// Token: 0x06000093 RID: 147 RVA: 0x000043B4 File Offset: 0x000025B4
		public static EntityQuery <>GetEntityQuery_ForOnUpdate_LambdaJob0_From(ComponentSystemBase componentSystem)
		{
			EntityQueryDesc[] array = new EntityQueryDesc[1];
			EntityQueryDesc entityQueryDesc = new EntityQueryDesc();
			array[0] = entityQueryDesc;
			entityQueryDesc.All = new ComponentType[]
			{
				ComponentType.ReadOnly<CDestroyWhenNotHolding>(),
				ComponentType.ReadOnly<CItemHolder>()
			};
			return componentSystem.GetEntityQuery(array);
		}

		// Token: 0x04000093 RID: 147
		private EntityQuery <>OnUpdate_LambdaJob0_entityQuery;

		// Token: 0x04000094 RID: 148
		private ProfilerMarker <>OnUpdate_LambdaJob0_profilerMarker;

		// Token: 0x02000063 RID: 99
		[DOTSCompilerGenerated]
		private struct <>c__DisplayClass_OnUpdate_LambdaJob0 : IJobChunk
		{
			// Token: 0x06000096 RID: 150 RVA: 0x0000442E File Offset: 0x0000262E
			internal void OriginalLambdaBody(Entity e, in CDestroyWhenNotHolding id, in CItemHolder hold)
			{
				if (!this._ComponentDataFromEntity_CItem_0.HasComponent(hold.HeldItem))
				{
					this.ecb.DestroyEntity(e);
				}
			}

			// Token: 0x06000097 RID: 151 RVA: 0x00004450 File Offset: 0x00002650
			public void ReadFromDisplayClass(ref DestroyWhenNotHolding.<>c__DisplayClass0_0 displayClass)
			{
				this.ecb = displayClass.ecb;
			}

			// Token: 0x06000098 RID: 152 RVA: 0x0000445E File Offset: 0x0000265E
			public void WriteToDisplayClass(ref DestroyWhenNotHolding.<>c__DisplayClass0_0 displayClass)
			{
				displayClass.ecb = this.ecb;
			}

			// Token: 0x06000099 RID: 153 RVA: 0x0000446C File Offset: 0x0000266C
			public unsafe void Execute(ArchetypeChunk chunk, int chunkIndex, int firstEntityIndex)
			{
				DestroyWhenNotHolding.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes = this._lambdaParameterValueProviders.PrepareToExecuteOnEntitiesInMethod(ref chunk, chunkIndex, firstEntityIndex);
				this._runtimes = &runtimes;
				this.IterateEntities(ref chunk, ref *this._runtimes);
			}

			// Token: 0x0600009A RID: 154 RVA: 0x000044B0 File Offset: 0x000026B0
			public unsafe void IterateEntities(ref ArchetypeChunk chunk, ref DestroyWhenNotHolding.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes)
			{
				int count = chunk.Count;
				for (int i = 0; i < count; i++)
				{
					Entity entity = *runtimes.runtime_e.For(i);
					CDestroyWhenNotHolding cdestroyWhenNotHolding = runtimes.runtime_id.For(i);
					this.OriginalLambdaBody(entity, in cdestroyWhenNotHolding, runtimes.runtime_hold.For(i));
				}
			}

			// Token: 0x0600009B RID: 155 RVA: 0x0000452B File Offset: 0x0000272B
			public void ScheduleTimeInitialize(DestroyWhenNotHolding componentSystem, ref DestroyWhenNotHolding.<>c__DisplayClass0_0 displayClass)
			{
				this._lambdaParameterValueProviders.ScheduleTimeInitialize(componentSystem);
				this.ReadFromDisplayClass(ref displayClass);
				this._ComponentDataFromEntity_CItem_0 = componentSystem.GetComponentDataFromEntity<CItem>(true);
			}

			// Token: 0x0600009C RID: 156 RVA: 0x00004550 File Offset: 0x00002750
			public unsafe static void RunWithoutJobSystem(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
			{
				ref DestroyWhenNotHolding.<>c__DisplayClass_OnUpdate_LambdaJob0 ptr = ref UnsafeUtility.AsRef<DestroyWhenNotHolding.<>c__DisplayClass_OnUpdate_LambdaJob0>(jobData);
				(ref ptr).RunWithoutJobs(ref *archetypeChunkIterator);
			}

			// Token: 0x04000097 RID: 151
			public EntityCommandBuffer ecb;

			// Token: 0x04000098 RID: 152
			[ReadOnly]
			[NoAlias]
			private ComponentDataFromEntity<CItem> _ComponentDataFromEntity_CItem_0;

			// Token: 0x04000099 RID: 153
			private DestroyWhenNotHolding.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders _lambdaParameterValueProviders;

			// Token: 0x0400009A RID: 154
			[NativeDisableUnsafePtrRestriction]
			private unsafe DestroyWhenNotHolding.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes* _runtimes;

			// Token: 0x0400009B RID: 155
			static InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst;

			// Token: 0x02000064 RID: 100
			private struct LambdaParameterValueProviders
			{
				// Token: 0x0600009D RID: 157 RVA: 0x00004571 File Offset: 0x00002771
				public void ScheduleTimeInitialize(DestroyWhenNotHolding componentSystem)
				{
					this.forParameter_e.ScheduleTimeInitialize(componentSystem, true);
					this.forParameter_id.ScheduleTimeInitialize(componentSystem, true);
					this.forParameter_hold.ScheduleTimeInitialize(componentSystem, true);
				}

				// Token: 0x0600009E RID: 158 RVA: 0x0000459C File Offset: 0x0000279C
				public DestroyWhenNotHolding.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes PrepareToExecuteOnEntitiesInMethod(ref ArchetypeChunk p0, int p1, int p2)
				{
					return new DestroyWhenNotHolding.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes
					{
						runtime_e = this.forParameter_e.PrepareToExecuteOnEntitiesIn(ref p0),
						runtime_id = this.forParameter_id.PrepareToExecuteOnEntitiesIn(ref p0),
						runtime_hold = this.forParameter_hold.PrepareToExecuteOnEntitiesIn(ref p0)
					};
				}

				// Token: 0x0400009C RID: 156
				[ReadOnly]
				private LambdaParameterValueProvider_Entity forParameter_e;

				// Token: 0x0400009D RID: 157
				[ReadOnly]
				private LambdaParameterValueProvider_IComponentData_Tag<CDestroyWhenNotHolding> forParameter_id;

				// Token: 0x0400009E RID: 158
				[ReadOnly]
				private LambdaParameterValueProvider_IComponentData<CItemHolder> forParameter_hold;

				// Token: 0x02000065 RID: 101
				public struct Runtimes
				{
					// Token: 0x0400009F RID: 159
					public LambdaParameterValueProvider_Entity.Runtime runtime_e;

					// Token: 0x040000A0 RID: 160
					public LambdaParameterValueProvider_IComponentData_Tag<CDestroyWhenNotHolding>.Runtime runtime_id;

					// Token: 0x040000A1 RID: 161
					public LambdaParameterValueProvider_IComponentData<CItemHolder>.Runtime runtime_hold;
				}
			}
		}
	}
}
