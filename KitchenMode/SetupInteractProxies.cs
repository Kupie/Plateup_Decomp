using System;
using System.Runtime.InteropServices;
using Unity.Collections;
using Unity.Collections.LowLevel.Unsafe;
using Unity.Entities;
using Unity.Entities.CodeGeneratedJobForEach;
using Unity.Profiling;

namespace Kitchen
{
	// Token: 0x020000D4 RID: 212
	public class SetupInteractProxies : GameSystemBase
	{
		// Token: 0x06000173 RID: 371 RVA: 0x00009B9C File Offset: 0x00007D9C
		protected override void Initialise()
		{
			this.NoProxy = base.GetEntityQuery(new EntityQueryDesc[] { new QueryHelper().All(new ComponentType[] { typeof(CPartnerInteractionProxy) }).None(new ComponentType[] { typeof(CInteractionProxy) }) });
		}

		// Token: 0x06000174 RID: 372 RVA: 0x00009C0C File Offset: 0x00007E0C
		protected override void OnUpdate()
		{
			base.EntityManager.AddComponent<CInteractionProxy>(this.NoProxy);
			ForEachLambdaJobDescription entities = base.Entities;
			SetupInteractProxies.<>c__DisplayClass_OnUpdate_LambdaJob0 <>c__DisplayClass_OnUpdate_LambdaJob = default(SetupInteractProxies.<>c__DisplayClass_OnUpdate_LambdaJob0);
			<>c__DisplayClass_OnUpdate_LambdaJob.ScheduleTimeInitialize(this);
			base.CompleteDependency();
			EntityQuery entityQuery = this.<>OnUpdate_LambdaJob0_entityQuery;
			InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst = SetupInteractProxies.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst;
			this.<>OnUpdate_LambdaJob0_profilerMarker.Begin();
			try
			{
				InternalCompilerInterface.RunJobChunk<SetupInteractProxies.<>c__DisplayClass_OnUpdate_LambdaJob0>(ref <>c__DisplayClass_OnUpdate_LambdaJob, entityQuery, s_RunWithoutJobSystemDelegateFieldNoBurst);
			}
			finally
			{
				this.<>OnUpdate_LambdaJob0_profilerMarker.End();
			}
		}

		// Token: 0x06000177 RID: 375 RVA: 0x00009CF2 File Offset: 0x00007EF2
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
			this.<>OnUpdate_LambdaJob0_entityQuery = SetupInteractProxies.<>GetEntityQuery_ForOnUpdate_LambdaJob0_From(this);
			SetupInteractProxies.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst = new InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate(SetupInteractProxies.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem);
			this.<>OnUpdate_LambdaJob0_profilerMarker = new ProfilerMarker("OnUpdate_LambdaJob0");
		}

		// Token: 0x06000178 RID: 376 RVA: 0x00009D28 File Offset: 0x00007F28
		public static EntityQuery <>GetEntityQuery_ForOnUpdate_LambdaJob0_From(ComponentSystemBase componentSystem)
		{
			EntityQueryDesc[] array = new EntityQueryDesc[1];
			EntityQueryDesc entityQueryDesc = new EntityQueryDesc();
			array[0] = entityQueryDesc;
			entityQueryDesc.All = new ComponentType[]
			{
				ComponentType.ReadOnly<CPartnerInteractionProxy>(),
				ComponentType.ReadWrite<CInteractionProxy>(),
				ComponentType.ReadOnly<CAutoPartner>()
			};
			return componentSystem.GetEntityQuery(array);
		}

		// Token: 0x040001AE RID: 430
		private EntityQuery NoProxy;

		// Token: 0x040001AF RID: 431
		private EntityQuery <>OnUpdate_LambdaJob0_entityQuery;

		// Token: 0x040001B0 RID: 432
		private ProfilerMarker <>OnUpdate_LambdaJob0_profilerMarker;

		// Token: 0x020000D5 RID: 213
		[DOTSCompilerGenerated]
		private struct <>c__DisplayClass_OnUpdate_LambdaJob0 : IJobChunk
		{
			// Token: 0x06000179 RID: 377 RVA: 0x00009DAB File Offset: 0x00007FAB
			public void OriginalLambdaBody(Entity e, ref CInteractionProxy proxy, [In] ref CAutoPartner partner)
			{
				this.hostInstance.<OnUpdate>b__2_0(e, ref proxy, in partner);
			}

			// Token: 0x0600017A RID: 378 RVA: 0x00009DC4 File Offset: 0x00007FC4
			public unsafe void Execute(ArchetypeChunk chunk, int chunkIndex, int firstEntityIndex)
			{
				SetupInteractProxies.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes = this._lambdaParameterValueProviders.PrepareToExecuteOnEntitiesInMethod(ref chunk, chunkIndex, firstEntityIndex);
				this._runtimes = &runtimes;
				this.IterateEntities(ref chunk, ref *this._runtimes);
			}

			// Token: 0x0600017B RID: 379 RVA: 0x00009E08 File Offset: 0x00008008
			public unsafe void IterateEntities(ref ArchetypeChunk chunk, ref SetupInteractProxies.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes)
			{
				int count = chunk.Count;
				for (int i = 0; i < count; i++)
				{
					this.OriginalLambdaBody(*runtimes.runtime_e.For(i), runtimes.runtime_proxy.For(i), runtimes.runtime_partner.For(i));
				}
			}

			// Token: 0x0600017C RID: 380 RVA: 0x00009E7B File Offset: 0x0000807B
			public void ScheduleTimeInitialize(SetupInteractProxies componentSystem)
			{
				this._lambdaParameterValueProviders.ScheduleTimeInitialize(componentSystem);
				this.hostInstance = componentSystem;
			}

			// Token: 0x0600017D RID: 381 RVA: 0x00009E94 File Offset: 0x00008094
			public unsafe static void RunWithoutJobSystem(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
			{
				ref SetupInteractProxies.<>c__DisplayClass_OnUpdate_LambdaJob0 ptr = ref UnsafeUtility.AsRef<SetupInteractProxies.<>c__DisplayClass_OnUpdate_LambdaJob0>(jobData);
				(ref ptr).RunWithoutJobs(ref *archetypeChunkIterator);
			}

			// Token: 0x040001B1 RID: 433
			public SetupInteractProxies hostInstance;

			// Token: 0x040001B2 RID: 434
			private SetupInteractProxies.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders _lambdaParameterValueProviders;

			// Token: 0x040001B3 RID: 435
			[NativeDisableUnsafePtrRestriction]
			private unsafe SetupInteractProxies.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes* _runtimes;

			// Token: 0x040001B4 RID: 436
			static InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst;

			// Token: 0x020000D6 RID: 214
			private struct LambdaParameterValueProviders
			{
				// Token: 0x0600017E RID: 382 RVA: 0x00009EB5 File Offset: 0x000080B5
				public void ScheduleTimeInitialize(SetupInteractProxies componentSystem)
				{
					this.forParameter_e.ScheduleTimeInitialize(componentSystem, true);
					this.forParameter_proxy.ScheduleTimeInitialize(componentSystem, false);
					this.forParameter_partner.ScheduleTimeInitialize(componentSystem, true);
				}

				// Token: 0x0600017F RID: 383 RVA: 0x00009EE0 File Offset: 0x000080E0
				public SetupInteractProxies.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes PrepareToExecuteOnEntitiesInMethod(ref ArchetypeChunk p0, int p1, int p2)
				{
					return new SetupInteractProxies.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes
					{
						runtime_e = this.forParameter_e.PrepareToExecuteOnEntitiesIn(ref p0),
						runtime_proxy = this.forParameter_proxy.PrepareToExecuteOnEntitiesIn(ref p0),
						runtime_partner = this.forParameter_partner.PrepareToExecuteOnEntitiesIn(ref p0)
					};
				}

				// Token: 0x040001B5 RID: 437
				[ReadOnly]
				private LambdaParameterValueProvider_Entity forParameter_e;

				// Token: 0x040001B6 RID: 438
				private LambdaParameterValueProvider_IComponentData<CInteractionProxy> forParameter_proxy;

				// Token: 0x040001B7 RID: 439
				[ReadOnly]
				private LambdaParameterValueProvider_IComponentData<CAutoPartner> forParameter_partner;

				// Token: 0x020000D7 RID: 215
				public struct Runtimes
				{
					// Token: 0x040001B8 RID: 440
					public LambdaParameterValueProvider_Entity.Runtime runtime_e;

					// Token: 0x040001B9 RID: 441
					public LambdaParameterValueProvider_IComponentData<CInteractionProxy>.Runtime runtime_proxy;

					// Token: 0x040001BA RID: 442
					public LambdaParameterValueProvider_IComponentData<CAutoPartner>.Runtime runtime_partner;
				}
			}
		}
	}
}
