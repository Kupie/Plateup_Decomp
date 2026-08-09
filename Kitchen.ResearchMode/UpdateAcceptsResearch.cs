using System;
using Unity.Collections;
using Unity.Collections.LowLevel.Unsafe;
using Unity.Entities;
using Unity.Entities.CodeGeneratedJobForEach;
using Unity.Profiling;

namespace Kitchen
{
	// Token: 0x0200000C RID: 12
	public class UpdateAcceptsResearch : ResearchSystem
	{
		// Token: 0x0600001F RID: 31 RVA: 0x000028A4 File Offset: 0x00000AA4
		protected override void OnUpdate()
		{
			UpdateAcceptsResearch.<>c__DisplayClass0_0 CS$<>8__locals1 = default(UpdateAcceptsResearch.<>c__DisplayClass0_0);
			CS$<>8__locals1.<>4__this = this;
			CS$<>8__locals1.ecb = base.GetCommandBuffer(ECB.End);
			ForEachLambdaJobDescription entities = base.Entities;
			UpdateAcceptsResearch.<>c__DisplayClass_OnUpdate_LambdaJob0 <>c__DisplayClass_OnUpdate_LambdaJob = default(UpdateAcceptsResearch.<>c__DisplayClass_OnUpdate_LambdaJob0);
			<>c__DisplayClass_OnUpdate_LambdaJob.ScheduleTimeInitialize(this, ref CS$<>8__locals1);
			base.CompleteDependency();
			EntityQuery entityQuery = this.<>OnUpdate_LambdaJob0_entityQuery;
			InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst = UpdateAcceptsResearch.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst;
			this.<>OnUpdate_LambdaJob0_profilerMarker.Begin();
			try
			{
				InternalCompilerInterface.RunJobChunk<UpdateAcceptsResearch.<>c__DisplayClass_OnUpdate_LambdaJob0>(ref <>c__DisplayClass_OnUpdate_LambdaJob, entityQuery, s_RunWithoutJobSystemDelegateFieldNoBurst);
			}
			finally
			{
				this.<>OnUpdate_LambdaJob0_profilerMarker.End();
			}
			<>c__DisplayClass_OnUpdate_LambdaJob.WriteToDisplayClass(ref CS$<>8__locals1);
		}

		// Token: 0x06000021 RID: 33 RVA: 0x0000295C File Offset: 0x00000B5C
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
			this.<>OnUpdate_LambdaJob0_entityQuery = UpdateAcceptsResearch.<>GetEntityQuery_ForOnUpdate_LambdaJob0_From(this);
			UpdateAcceptsResearch.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst = new InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate(UpdateAcceptsResearch.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem);
			this.<>OnUpdate_LambdaJob0_profilerMarker = new ProfilerMarker("OnUpdate_LambdaJob0");
		}

		// Token: 0x06000022 RID: 34 RVA: 0x00002994 File Offset: 0x00000B94
		public static EntityQuery <>GetEntityQuery_ForOnUpdate_LambdaJob0_From(ComponentSystemBase componentSystem)
		{
			EntityQueryDesc[] array = new EntityQueryDesc[1];
			EntityQueryDesc entityQueryDesc = new EntityQueryDesc();
			array[0] = entityQueryDesc;
			entityQueryDesc.All = new ComponentType[]
			{
				ComponentType.ReadWrite<CAcceptsResearchValue>(),
				ComponentType.ReadWrite<CItemHolder>()
			};
			return componentSystem.GetEntityQuery(array);
		}

		// Token: 0x04000010 RID: 16
		private EntityQuery <>OnUpdate_LambdaJob0_entityQuery;

		// Token: 0x04000011 RID: 17
		private ProfilerMarker <>OnUpdate_LambdaJob0_profilerMarker;

		// Token: 0x0200000E RID: 14
		[DOTSCompilerGenerated]
		private struct <>c__DisplayClass_OnUpdate_LambdaJob0 : IJobChunk
		{
			// Token: 0x06000025 RID: 37 RVA: 0x00002A20 File Offset: 0x00000C20
			internal void OriginalLambdaBody(Entity e, ref CAcceptsResearchValue accepts, ref CItemHolder holder)
			{
				CResearchValue cresearchValue;
				if (this.<>4__this.EntityManager.RequireComponent(holder.HeldItem, out cresearchValue))
				{
					accepts.ResearchProvided += cresearchValue.ProvidesResearch;
					holder.HeldItem = default(Entity);
					this.ecb.DestroyEntity(holder.HeldItem);
				}
			}

			// Token: 0x06000026 RID: 38 RVA: 0x00002A74 File Offset: 0x00000C74
			public void ReadFromDisplayClass(ref UpdateAcceptsResearch.<>c__DisplayClass0_0 displayClass)
			{
				this.<>4__this = displayClass.<>4__this;
				this.ecb = displayClass.ecb;
			}

			// Token: 0x06000027 RID: 39 RVA: 0x00002A8E File Offset: 0x00000C8E
			public void WriteToDisplayClass(ref UpdateAcceptsResearch.<>c__DisplayClass0_0 displayClass)
			{
				displayClass.<>4__this = this.<>4__this;
				displayClass.ecb = this.ecb;
			}

			// Token: 0x06000028 RID: 40 RVA: 0x00002AA8 File Offset: 0x00000CA8
			public unsafe void Execute(ArchetypeChunk chunk, int chunkIndex, int firstEntityIndex)
			{
				UpdateAcceptsResearch.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes = this._lambdaParameterValueProviders.PrepareToExecuteOnEntitiesInMethod(ref chunk, chunkIndex, firstEntityIndex);
				this._runtimes = &runtimes;
				this.IterateEntities(ref chunk, ref *this._runtimes);
			}

			// Token: 0x06000029 RID: 41 RVA: 0x00002AEC File Offset: 0x00000CEC
			public unsafe void IterateEntities(ref ArchetypeChunk chunk, ref UpdateAcceptsResearch.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes)
			{
				int count = chunk.Count;
				for (int i = 0; i < count; i++)
				{
					this.OriginalLambdaBody(*runtimes.runtime_e.For(i), runtimes.runtime_accepts.For(i), runtimes.runtime_holder.For(i));
				}
			}

			// Token: 0x0600002A RID: 42 RVA: 0x00002B5F File Offset: 0x00000D5F
			public void ScheduleTimeInitialize(UpdateAcceptsResearch componentSystem, ref UpdateAcceptsResearch.<>c__DisplayClass0_0 displayClass)
			{
				this._lambdaParameterValueProviders.ScheduleTimeInitialize(componentSystem);
				this.ReadFromDisplayClass(ref displayClass);
			}

			// Token: 0x0600002B RID: 43 RVA: 0x00002B78 File Offset: 0x00000D78
			public unsafe static void RunWithoutJobSystem(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
			{
				ref UpdateAcceptsResearch.<>c__DisplayClass_OnUpdate_LambdaJob0 ptr = ref UnsafeUtility.AsRef<UpdateAcceptsResearch.<>c__DisplayClass_OnUpdate_LambdaJob0>(jobData);
				(ref ptr).RunWithoutJobs(ref *archetypeChunkIterator);
			}

			// Token: 0x04000014 RID: 20
			public UpdateAcceptsResearch <>4__this;

			// Token: 0x04000015 RID: 21
			public EntityCommandBuffer ecb;

			// Token: 0x04000016 RID: 22
			private UpdateAcceptsResearch.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders _lambdaParameterValueProviders;

			// Token: 0x04000017 RID: 23
			[NativeDisableUnsafePtrRestriction]
			private unsafe UpdateAcceptsResearch.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes* _runtimes;

			// Token: 0x04000018 RID: 24
			static InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst;

			// Token: 0x0200000F RID: 15
			private struct LambdaParameterValueProviders
			{
				// Token: 0x0600002C RID: 44 RVA: 0x00002B99 File Offset: 0x00000D99
				public void ScheduleTimeInitialize(UpdateAcceptsResearch componentSystem)
				{
					this.forParameter_e.ScheduleTimeInitialize(componentSystem, true);
					this.forParameter_accepts.ScheduleTimeInitialize(componentSystem, false);
					this.forParameter_holder.ScheduleTimeInitialize(componentSystem, false);
				}

				// Token: 0x0600002D RID: 45 RVA: 0x00002BC4 File Offset: 0x00000DC4
				public UpdateAcceptsResearch.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes PrepareToExecuteOnEntitiesInMethod(ref ArchetypeChunk p0, int p1, int p2)
				{
					return new UpdateAcceptsResearch.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes
					{
						runtime_e = this.forParameter_e.PrepareToExecuteOnEntitiesIn(ref p0),
						runtime_accepts = this.forParameter_accepts.PrepareToExecuteOnEntitiesIn(ref p0),
						runtime_holder = this.forParameter_holder.PrepareToExecuteOnEntitiesIn(ref p0)
					};
				}

				// Token: 0x04000019 RID: 25
				[ReadOnly]
				private LambdaParameterValueProvider_Entity forParameter_e;

				// Token: 0x0400001A RID: 26
				private LambdaParameterValueProvider_IComponentData<CAcceptsResearchValue> forParameter_accepts;

				// Token: 0x0400001B RID: 27
				private LambdaParameterValueProvider_IComponentData<CItemHolder> forParameter_holder;

				// Token: 0x02000010 RID: 16
				public struct Runtimes
				{
					// Token: 0x0400001C RID: 28
					public LambdaParameterValueProvider_Entity.Runtime runtime_e;

					// Token: 0x0400001D RID: 29
					public LambdaParameterValueProvider_IComponentData<CAcceptsResearchValue>.Runtime runtime_accepts;

					// Token: 0x0400001E RID: 30
					public LambdaParameterValueProvider_IComponentData<CItemHolder>.Runtime runtime_holder;
				}
			}
		}
	}
}
