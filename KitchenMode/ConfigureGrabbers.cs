using System;
using System.Runtime.InteropServices;
using Unity.Collections;
using Unity.Collections.LowLevel.Unsafe;
using Unity.Entities;
using Unity.Entities.CodeGeneratedJobForEach;
using Unity.Profiling;

namespace Kitchen
{
	// Token: 0x020000BD RID: 189
	[UpdateInGroup(typeof(ItemTransferPostResolve))]
	public class ConfigureGrabbers : GameSystemBase
	{
		// Token: 0x06000120 RID: 288 RVA: 0x000074E4 File Offset: 0x000056E4
		protected override void OnUpdate()
		{
			ForEachLambdaJobDescription entities = base.Entities;
			ConfigureGrabbers.<>c__DisplayClass_OnUpdate_LambdaJob0 <>c__DisplayClass_OnUpdate_LambdaJob = default(ConfigureGrabbers.<>c__DisplayClass_OnUpdate_LambdaJob0);
			<>c__DisplayClass_OnUpdate_LambdaJob.ScheduleTimeInitialize(this);
			base.CompleteDependency();
			EntityQuery entityQuery = this.<>OnUpdate_LambdaJob0_entityQuery;
			InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst = ConfigureGrabbers.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst;
			this.<>OnUpdate_LambdaJob0_profilerMarker.Begin();
			try
			{
				InternalCompilerInterface.RunJobChunk<ConfigureGrabbers.<>c__DisplayClass_OnUpdate_LambdaJob0>(ref <>c__DisplayClass_OnUpdate_LambdaJob, entityQuery, s_RunWithoutJobSystemDelegateFieldNoBurst);
			}
			finally
			{
				this.<>OnUpdate_LambdaJob0_profilerMarker.End();
			}
		}

		// Token: 0x06000123 RID: 291 RVA: 0x000075DC File Offset: 0x000057DC
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
			this.<>OnUpdate_LambdaJob0_entityQuery = ConfigureGrabbers.<>GetEntityQuery_ForOnUpdate_LambdaJob0_From(this);
			ConfigureGrabbers.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst = new InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate(ConfigureGrabbers.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem);
			this.<>OnUpdate_LambdaJob0_profilerMarker = new ProfilerMarker("OnUpdate_LambdaJob0");
		}

		// Token: 0x06000124 RID: 292 RVA: 0x00007614 File Offset: 0x00005814
		public static EntityQuery <>GetEntityQuery_ForOnUpdate_LambdaJob0_From(ComponentSystemBase componentSystem)
		{
			EntityQueryDesc[] array = new EntityQueryDesc[1];
			EntityQueryDesc entityQueryDesc = new EntityQueryDesc();
			array[0] = entityQueryDesc;
			entityQueryDesc.All = new ComponentType[] { ComponentType.ReadOnly<CItemTransferAccept>() };
			return componentSystem.GetEntityQuery(array);
		}

		// Token: 0x04000163 RID: 355
		private EntityQuery <>OnUpdate_LambdaJob0_entityQuery;

		// Token: 0x04000164 RID: 356
		private ProfilerMarker <>OnUpdate_LambdaJob0_profilerMarker;

		// Token: 0x020000BE RID: 190
		[DOTSCompilerGenerated]
		private struct <>c__DisplayClass_OnUpdate_LambdaJob0 : IJobChunk
		{
			// Token: 0x06000125 RID: 293 RVA: 0x00007677 File Offset: 0x00005877
			public void OriginalLambdaBody(Entity e, [In] ref CItemTransferAccept acceptance)
			{
				this.hostInstance.<OnUpdate>b__0_0(e, in acceptance);
			}

			// Token: 0x06000126 RID: 294 RVA: 0x0000768C File Offset: 0x0000588C
			public unsafe void Execute(ArchetypeChunk chunk, int chunkIndex, int firstEntityIndex)
			{
				ConfigureGrabbers.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes = this._lambdaParameterValueProviders.PrepareToExecuteOnEntitiesInMethod(ref chunk, chunkIndex, firstEntityIndex);
				this._runtimes = &runtimes;
				this.IterateEntities(ref chunk, ref *this._runtimes);
			}

			// Token: 0x06000127 RID: 295 RVA: 0x000076D0 File Offset: 0x000058D0
			public unsafe void IterateEntities(ref ArchetypeChunk chunk, ref ConfigureGrabbers.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes)
			{
				int count = chunk.Count;
				for (int i = 0; i < count; i++)
				{
					this.OriginalLambdaBody(*runtimes.runtime_e.For(i), runtimes.runtime_acceptance.For(i));
				}
			}

			// Token: 0x06000128 RID: 296 RVA: 0x00007734 File Offset: 0x00005934
			public void ScheduleTimeInitialize(ConfigureGrabbers componentSystem)
			{
				this._lambdaParameterValueProviders.ScheduleTimeInitialize(componentSystem);
				this.hostInstance = componentSystem;
			}

			// Token: 0x06000129 RID: 297 RVA: 0x0000774C File Offset: 0x0000594C
			public unsafe static void RunWithoutJobSystem(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
			{
				ref ConfigureGrabbers.<>c__DisplayClass_OnUpdate_LambdaJob0 ptr = ref UnsafeUtility.AsRef<ConfigureGrabbers.<>c__DisplayClass_OnUpdate_LambdaJob0>(jobData);
				(ref ptr).RunWithoutJobs(ref *archetypeChunkIterator);
			}

			// Token: 0x04000165 RID: 357
			public ConfigureGrabbers hostInstance;

			// Token: 0x04000166 RID: 358
			private ConfigureGrabbers.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders _lambdaParameterValueProviders;

			// Token: 0x04000167 RID: 359
			[NativeDisableUnsafePtrRestriction]
			private unsafe ConfigureGrabbers.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes* _runtimes;

			// Token: 0x04000168 RID: 360
			static InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst;

			// Token: 0x020000BF RID: 191
			private struct LambdaParameterValueProviders
			{
				// Token: 0x0600012A RID: 298 RVA: 0x0000776D File Offset: 0x0000596D
				public void ScheduleTimeInitialize(ConfigureGrabbers componentSystem)
				{
					this.forParameter_e.ScheduleTimeInitialize(componentSystem, true);
					this.forParameter_acceptance.ScheduleTimeInitialize(componentSystem, true);
				}

				// Token: 0x0600012B RID: 299 RVA: 0x0000778C File Offset: 0x0000598C
				public ConfigureGrabbers.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes PrepareToExecuteOnEntitiesInMethod(ref ArchetypeChunk p0, int p1, int p2)
				{
					return new ConfigureGrabbers.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes
					{
						runtime_e = this.forParameter_e.PrepareToExecuteOnEntitiesIn(ref p0),
						runtime_acceptance = this.forParameter_acceptance.PrepareToExecuteOnEntitiesIn(ref p0)
					};
				}

				// Token: 0x04000169 RID: 361
				[ReadOnly]
				private LambdaParameterValueProvider_Entity forParameter_e;

				// Token: 0x0400016A RID: 362
				[ReadOnly]
				private LambdaParameterValueProvider_IComponentData<CItemTransferAccept> forParameter_acceptance;

				// Token: 0x020000C0 RID: 192
				public struct Runtimes
				{
					// Token: 0x0400016B RID: 363
					public LambdaParameterValueProvider_Entity.Runtime runtime_e;

					// Token: 0x0400016C RID: 364
					public LambdaParameterValueProvider_IComponentData<CItemTransferAccept>.Runtime runtime_acceptance;
				}
			}
		}
	}
}
