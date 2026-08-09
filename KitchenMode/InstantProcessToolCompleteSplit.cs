using System;
using Unity.Collections;
using Unity.Collections.LowLevel.Unsafe;
using Unity.Entities;
using Unity.Entities.CodeGeneratedJobForEach;
using Unity.Profiling;

namespace Kitchen
{
	// Token: 0x02000653 RID: 1619
	[UpdateInGroup(typeof(ItemTransferSetup))]
	public class InstantProcessToolCompleteSplit : GameSystemBase
	{
		// Token: 0x06001295 RID: 4757 RVA: 0x000504C0 File Offset: 0x0004E6C0
		protected override void OnUpdate()
		{
			ForEachLambdaJobDescription entities = base.Entities;
			InstantProcessToolCompleteSplit.<>c__DisplayClass_OnUpdate_LambdaJob0 <>c__DisplayClass_OnUpdate_LambdaJob = default(InstantProcessToolCompleteSplit.<>c__DisplayClass_OnUpdate_LambdaJob0);
			<>c__DisplayClass_OnUpdate_LambdaJob.ScheduleTimeInitialize(this);
			base.CompleteDependency();
			EntityQuery entityQuery = this.<>OnUpdate_LambdaJob0_entityQuery;
			this.<>OnUpdate_LambdaJob0_profilerMarker.Begin();
			try
			{
				<>c__DisplayClass_OnUpdate_LambdaJob.Execute(this, entityQuery);
			}
			finally
			{
				this.<>OnUpdate_LambdaJob0_profilerMarker.End();
			}
		}

		// Token: 0x06001298 RID: 4760 RVA: 0x0005059F File Offset: 0x0004E79F
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
			this.<>OnUpdate_LambdaJob0_entityQuery = InstantProcessToolCompleteSplit.<>GetEntityQuery_ForOnUpdate_LambdaJob0_From(this);
			this.<>OnUpdate_LambdaJob0_profilerMarker = new ProfilerMarker("OnUpdate_LambdaJob0");
		}

		// Token: 0x06001299 RID: 4761 RVA: 0x000505C4 File Offset: 0x0004E7C4
		public static EntityQuery <>GetEntityQuery_ForOnUpdate_LambdaJob0_From(ComponentSystemBase componentSystem)
		{
			EntityQueryDesc[] array = new EntityQueryDesc[1];
			EntityQueryDesc entityQueryDesc = new EntityQueryDesc();
			array[0] = entityQueryDesc;
			entityQueryDesc.All = new ComponentType[] { ComponentType.ReadWrite<CItemUndergoingProcess>() };
			return componentSystem.GetEntityQuery(array);
		}

		// Token: 0x0400124B RID: 4683
		private EntityQuery <>OnUpdate_LambdaJob0_entityQuery;

		// Token: 0x0400124C RID: 4684
		private ProfilerMarker <>OnUpdate_LambdaJob0_profilerMarker;

		// Token: 0x02000654 RID: 1620
		[DOTSCompilerGenerated]
		private struct <>c__DisplayClass_OnUpdate_LambdaJob0
		{
			// Token: 0x0600129A RID: 4762 RVA: 0x00050627 File Offset: 0x0004E827
			public void OriginalLambdaBody(Entity e, ref CItemUndergoingProcess process)
			{
				this.hostInstance.<OnUpdate>b__0_0(e, ref process);
			}

			// Token: 0x0600129C RID: 4764 RVA: 0x00050650 File Offset: 0x0004E850
			public unsafe static void PerformLambda(void* jobStructPtr, void* runtimesPtr, Entity entity)
			{
				ref InstantProcessToolCompleteSplit.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes ptr = ref UnsafeUtility.AsRef<InstantProcessToolCompleteSplit.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes>(runtimesPtr);
				Entity entity2 = ptr.runtime_e.For(entity);
				CItemUndergoingProcess citemUndergoingProcess2;
				CItemUndergoingProcess citemUndergoingProcess = ptr.runtime_process.For(entity, out citemUndergoingProcess2);
				UnsafeUtility.AsRef<InstantProcessToolCompleteSplit.<>c__DisplayClass_OnUpdate_LambdaJob0>(jobStructPtr).OriginalLambdaBody(entity2, ref citemUndergoingProcess);
				ptr.runtime_process.WriteBack(entity, ref citemUndergoingProcess, ref citemUndergoingProcess2);
			}

			// Token: 0x0600129D RID: 4765 RVA: 0x000506C4 File Offset: 0x0004E8C4
			public unsafe void Execute(ComponentSystemBase componentSystem, EntityQuery query)
			{
				InstantProcessToolCompleteSplit.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes = this._lambdaParameterValueProviders.PrepareToExecuteWithStructuralChanges(componentSystem, query);
				this._runtimes = &runtimes;
				runtimes._entityProvider.IterateEntities((void*)(&this), (void*)this._runtimes, InstantProcessToolCompleteSplit.<>c__DisplayClass_OnUpdate_LambdaJob0._performLambdaDelegate);
			}

			// Token: 0x0600129E RID: 4766 RVA: 0x0005070D File Offset: 0x0004E90D
			public void ScheduleTimeInitialize(InstantProcessToolCompleteSplit componentSystem)
			{
				this.hostInstance = componentSystem;
			}

			// Token: 0x0400124D RID: 4685
			public InstantProcessToolCompleteSplit hostInstance;

			// Token: 0x0400124E RID: 4686
			private InstantProcessToolCompleteSplit.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders _lambdaParameterValueProviders;

			// Token: 0x0400124F RID: 4687
			[NativeDisableUnsafePtrRestriction]
			private unsafe InstantProcessToolCompleteSplit.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes* _runtimes;

			// Token: 0x04001250 RID: 4688
			public static StructuralChangeEntityProvider.PerformLambdaDelegate _performLambdaDelegate = new StructuralChangeEntityProvider.PerformLambdaDelegate(InstantProcessToolCompleteSplit.<>c__DisplayClass_OnUpdate_LambdaJob0.PerformLambda);

			// Token: 0x02000655 RID: 1621
			private struct LambdaParameterValueProviders
			{
				// Token: 0x0600129F RID: 4767 RVA: 0x00050716 File Offset: 0x0004E916
				public void ScheduleTimeInitialize(InstantProcessToolCompleteSplit componentSystem)
				{
					this.forParameter_e.ScheduleTimeInitialize(componentSystem, true);
					this.forParameter_process.ScheduleTimeInitialize(componentSystem, false);
				}

				// Token: 0x060012A0 RID: 4768 RVA: 0x00050734 File Offset: 0x0004E934
				public InstantProcessToolCompleteSplit.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes PrepareToExecuteWithStructuralChanges(ComponentSystemBase p0, EntityQuery p1)
				{
					InstantProcessToolCompleteSplit.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes = default(InstantProcessToolCompleteSplit.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes);
					runtimes._entityProvider.PrepareToExecuteWithStructuralChanges(p0, p1);
					runtimes.runtime_e = this.forParameter_e.PrepareToExecuteWithStructuralChanges(p0, p1);
					runtimes.runtime_process = this.forParameter_process.PrepareToExecuteWithStructuralChanges(p0, p1);
					return runtimes;
				}

				// Token: 0x04001251 RID: 4689
				[ReadOnly]
				private LambdaParameterValueProvider_Entity forParameter_e;

				// Token: 0x04001252 RID: 4690
				private LambdaParameterValueProvider_IComponentData<CItemUndergoingProcess> forParameter_process;

				// Token: 0x02000656 RID: 1622
				public struct Runtimes
				{
					// Token: 0x04001253 RID: 4691
					public StructuralChangeEntityProvider _entityProvider;

					// Token: 0x04001254 RID: 4692
					public LambdaParameterValueProvider_Entity.StructuralChangeRuntime runtime_e;

					// Token: 0x04001255 RID: 4693
					public LambdaParameterValueProvider_IComponentData<CItemUndergoingProcess>.StructuralChangeRuntime runtime_process;
				}
			}
		}
	}
}
