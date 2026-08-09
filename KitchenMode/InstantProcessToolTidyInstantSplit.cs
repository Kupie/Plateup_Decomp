using System;
using Unity.Collections;
using Unity.Collections.LowLevel.Unsafe;
using Unity.Entities;
using Unity.Entities.CodeGeneratedJobForEach;
using Unity.Profiling;

namespace Kitchen
{
	// Token: 0x02000657 RID: 1623
	[UpdateInGroup(typeof(ItemTransferPostResolve))]
	public class InstantProcessToolTidyInstantSplit : GameSystemBase
	{
		// Token: 0x060012A1 RID: 4769 RVA: 0x0005078C File Offset: 0x0004E98C
		protected override void OnUpdate()
		{
			ForEachLambdaJobDescription entities = base.Entities;
			InstantProcessToolTidyInstantSplit.<>c__DisplayClass_OnUpdate_LambdaJob0 <>c__DisplayClass_OnUpdate_LambdaJob = default(InstantProcessToolTidyInstantSplit.<>c__DisplayClass_OnUpdate_LambdaJob0);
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

		// Token: 0x060012A4 RID: 4772 RVA: 0x00050821 File Offset: 0x0004EA21
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
			this.<>OnUpdate_LambdaJob0_entityQuery = InstantProcessToolTidyInstantSplit.<>GetEntityQuery_ForOnUpdate_LambdaJob0_From(this);
			this.<>OnUpdate_LambdaJob0_profilerMarker = new ProfilerMarker("OnUpdate_LambdaJob0");
		}

		// Token: 0x060012A5 RID: 4773 RVA: 0x00050848 File Offset: 0x0004EA48
		public static EntityQuery <>GetEntityQuery_ForOnUpdate_LambdaJob0_From(ComponentSystemBase componentSystem)
		{
			EntityQueryDesc[] array = new EntityQueryDesc[1];
			EntityQueryDesc entityQueryDesc = new EntityQueryDesc();
			array[0] = entityQueryDesc;
			entityQueryDesc.All = new ComponentType[] { ComponentType.ReadOnly<CInstantlyCompleteSplit>() };
			return componentSystem.GetEntityQuery(array);
		}

		// Token: 0x04001256 RID: 4694
		private EntityQuery <>OnUpdate_LambdaJob0_entityQuery;

		// Token: 0x04001257 RID: 4695
		private ProfilerMarker <>OnUpdate_LambdaJob0_profilerMarker;

		// Token: 0x02000658 RID: 1624
		[DOTSCompilerGenerated]
		private struct <>c__DisplayClass_OnUpdate_LambdaJob0
		{
			// Token: 0x060012A6 RID: 4774 RVA: 0x000508AB File Offset: 0x0004EAAB
			public void OriginalLambdaBody(Entity e)
			{
				this.hostInstance.<OnUpdate>b__0_0(e);
			}

			// Token: 0x060012A8 RID: 4776 RVA: 0x000508D0 File Offset: 0x0004EAD0
			public unsafe static void PerformLambda(void* jobStructPtr, void* runtimesPtr, Entity entity)
			{
				ref InstantProcessToolTidyInstantSplit.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes ptr = ref UnsafeUtility.AsRef<InstantProcessToolTidyInstantSplit.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes>(runtimesPtr);
				Entity entity2 = ptr.runtime_e.For(entity);
				UnsafeUtility.AsRef<InstantProcessToolTidyInstantSplit.<>c__DisplayClass_OnUpdate_LambdaJob0>(jobStructPtr).OriginalLambdaBody(entity2);
			}

			// Token: 0x060012A9 RID: 4777 RVA: 0x00050910 File Offset: 0x0004EB10
			public unsafe void Execute(ComponentSystemBase componentSystem, EntityQuery query)
			{
				InstantProcessToolTidyInstantSplit.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes = this._lambdaParameterValueProviders.PrepareToExecuteWithStructuralChanges(componentSystem, query);
				this._runtimes = &runtimes;
				runtimes._entityProvider.IterateEntities((void*)(&this), (void*)this._runtimes, InstantProcessToolTidyInstantSplit.<>c__DisplayClass_OnUpdate_LambdaJob0._performLambdaDelegate);
			}

			// Token: 0x060012AA RID: 4778 RVA: 0x00050959 File Offset: 0x0004EB59
			public void ScheduleTimeInitialize(InstantProcessToolTidyInstantSplit componentSystem)
			{
				this.hostInstance = componentSystem;
			}

			// Token: 0x04001258 RID: 4696
			public InstantProcessToolTidyInstantSplit hostInstance;

			// Token: 0x04001259 RID: 4697
			private InstantProcessToolTidyInstantSplit.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders _lambdaParameterValueProviders;

			// Token: 0x0400125A RID: 4698
			[NativeDisableUnsafePtrRestriction]
			private unsafe InstantProcessToolTidyInstantSplit.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes* _runtimes;

			// Token: 0x0400125B RID: 4699
			public static StructuralChangeEntityProvider.PerformLambdaDelegate _performLambdaDelegate = new StructuralChangeEntityProvider.PerformLambdaDelegate(InstantProcessToolTidyInstantSplit.<>c__DisplayClass_OnUpdate_LambdaJob0.PerformLambda);

			// Token: 0x02000659 RID: 1625
			private struct LambdaParameterValueProviders
			{
				// Token: 0x060012AB RID: 4779 RVA: 0x00050962 File Offset: 0x0004EB62
				public void ScheduleTimeInitialize(InstantProcessToolTidyInstantSplit componentSystem)
				{
					this.forParameter_e.ScheduleTimeInitialize(componentSystem, true);
				}

				// Token: 0x060012AC RID: 4780 RVA: 0x00050974 File Offset: 0x0004EB74
				public InstantProcessToolTidyInstantSplit.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes PrepareToExecuteWithStructuralChanges(ComponentSystemBase p0, EntityQuery p1)
				{
					InstantProcessToolTidyInstantSplit.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes = default(InstantProcessToolTidyInstantSplit.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes);
					runtimes._entityProvider.PrepareToExecuteWithStructuralChanges(p0, p1);
					runtimes.runtime_e = this.forParameter_e.PrepareToExecuteWithStructuralChanges(p0, p1);
					return runtimes;
				}

				// Token: 0x0400125C RID: 4700
				[ReadOnly]
				private LambdaParameterValueProvider_Entity forParameter_e;

				// Token: 0x0200065A RID: 1626
				public struct Runtimes
				{
					// Token: 0x0400125D RID: 4701
					public StructuralChangeEntityProvider _entityProvider;

					// Token: 0x0400125E RID: 4702
					public LambdaParameterValueProvider_Entity.StructuralChangeRuntime runtime_e;
				}
			}
		}
	}
}
