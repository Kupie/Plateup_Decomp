using System;
using System.Runtime.InteropServices;
using Unity.Collections;
using Unity.Collections.LowLevel.Unsafe;
using Unity.Entities;
using Unity.Entities.CodeGeneratedJobForEach;
using Unity.Profiling;

namespace Kitchen
{
	// Token: 0x0200041C RID: 1052
	[UpdateInGroup(typeof(ItemTransferPostResolve))]
	public class DetectPlayerPlacedItems : GameSystemBase
	{
		// Token: 0x06000B8E RID: 2958 RVA: 0x000300F4 File Offset: 0x0002E2F4
		protected override void OnUpdate()
		{
			ForEachLambdaJobDescription entities = base.Entities;
			DetectPlayerPlacedItems.<>c__DisplayClass_OnUpdate_LambdaJob0 <>c__DisplayClass_OnUpdate_LambdaJob = default(DetectPlayerPlacedItems.<>c__DisplayClass_OnUpdate_LambdaJob0);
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

		// Token: 0x06000B91 RID: 2961 RVA: 0x000301EF File Offset: 0x0002E3EF
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
			this.<>OnUpdate_LambdaJob0_entityQuery = DetectPlayerPlacedItems.<>GetEntityQuery_ForOnUpdate_LambdaJob0_From(this);
			this.<>OnUpdate_LambdaJob0_profilerMarker = new ProfilerMarker("OnUpdate_LambdaJob0");
		}

		// Token: 0x06000B92 RID: 2962 RVA: 0x00030214 File Offset: 0x0002E414
		public static EntityQuery <>GetEntityQuery_ForOnUpdate_LambdaJob0_From(ComponentSystemBase componentSystem)
		{
			EntityQueryDesc[] array = new EntityQueryDesc[1];
			EntityQueryDesc entityQueryDesc = new EntityQueryDesc();
			array[0] = entityQueryDesc;
			entityQueryDesc.All = new ComponentType[] { ComponentType.ReadOnly<CItemTransferAccept>() };
			return componentSystem.GetEntityQuery(array);
		}

		// Token: 0x04000B0A RID: 2826
		private EntityQuery <>OnUpdate_LambdaJob0_entityQuery;

		// Token: 0x04000B0B RID: 2827
		private ProfilerMarker <>OnUpdate_LambdaJob0_profilerMarker;

		// Token: 0x0200041D RID: 1053
		[DOTSCompilerGenerated]
		private struct <>c__DisplayClass_OnUpdate_LambdaJob0
		{
			// Token: 0x06000B93 RID: 2963 RVA: 0x00030277 File Offset: 0x0002E477
			public void OriginalLambdaBody(Entity e, [In] ref CItemTransferAccept acceptance)
			{
				this.hostInstance.<OnUpdate>b__0_0(e, in acceptance);
			}

			// Token: 0x06000B95 RID: 2965 RVA: 0x000302A0 File Offset: 0x0002E4A0
			public unsafe static void PerformLambda(void* jobStructPtr, void* runtimesPtr, Entity entity)
			{
				ref DetectPlayerPlacedItems.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes ptr = ref UnsafeUtility.AsRef<DetectPlayerPlacedItems.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes>(runtimesPtr);
				Entity entity2 = ptr.runtime_e.For(entity);
				CItemTransferAccept citemTransferAccept2;
				CItemTransferAccept citemTransferAccept = ptr.runtime_acceptance.For(entity, out citemTransferAccept2);
				UnsafeUtility.AsRef<DetectPlayerPlacedItems.<>c__DisplayClass_OnUpdate_LambdaJob0>(jobStructPtr).OriginalLambdaBody(entity2, ref citemTransferAccept);
			}

			// Token: 0x06000B96 RID: 2966 RVA: 0x000302FC File Offset: 0x0002E4FC
			public unsafe void Execute(ComponentSystemBase componentSystem, EntityQuery query)
			{
				DetectPlayerPlacedItems.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes = this._lambdaParameterValueProviders.PrepareToExecuteWithStructuralChanges(componentSystem, query);
				this._runtimes = &runtimes;
				runtimes._entityProvider.IterateEntities((void*)(&this), (void*)this._runtimes, DetectPlayerPlacedItems.<>c__DisplayClass_OnUpdate_LambdaJob0._performLambdaDelegate);
			}

			// Token: 0x06000B97 RID: 2967 RVA: 0x00030345 File Offset: 0x0002E545
			public void ScheduleTimeInitialize(DetectPlayerPlacedItems componentSystem)
			{
				this.hostInstance = componentSystem;
			}

			// Token: 0x04000B0C RID: 2828
			public DetectPlayerPlacedItems hostInstance;

			// Token: 0x04000B0D RID: 2829
			private DetectPlayerPlacedItems.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders _lambdaParameterValueProviders;

			// Token: 0x04000B0E RID: 2830
			[NativeDisableUnsafePtrRestriction]
			private unsafe DetectPlayerPlacedItems.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes* _runtimes;

			// Token: 0x04000B0F RID: 2831
			public static StructuralChangeEntityProvider.PerformLambdaDelegate _performLambdaDelegate = new StructuralChangeEntityProvider.PerformLambdaDelegate(DetectPlayerPlacedItems.<>c__DisplayClass_OnUpdate_LambdaJob0.PerformLambda);

			// Token: 0x0200041E RID: 1054
			private struct LambdaParameterValueProviders
			{
				// Token: 0x06000B98 RID: 2968 RVA: 0x0003034E File Offset: 0x0002E54E
				public void ScheduleTimeInitialize(DetectPlayerPlacedItems componentSystem)
				{
					this.forParameter_e.ScheduleTimeInitialize(componentSystem, true);
					this.forParameter_acceptance.ScheduleTimeInitialize(componentSystem, true);
				}

				// Token: 0x06000B99 RID: 2969 RVA: 0x0003036C File Offset: 0x0002E56C
				public DetectPlayerPlacedItems.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes PrepareToExecuteWithStructuralChanges(ComponentSystemBase p0, EntityQuery p1)
				{
					DetectPlayerPlacedItems.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes = default(DetectPlayerPlacedItems.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes);
					runtimes._entityProvider.PrepareToExecuteWithStructuralChanges(p0, p1);
					runtimes.runtime_e = this.forParameter_e.PrepareToExecuteWithStructuralChanges(p0, p1);
					runtimes.runtime_acceptance = this.forParameter_acceptance.PrepareToExecuteWithStructuralChanges(p0, p1);
					return runtimes;
				}

				// Token: 0x04000B10 RID: 2832
				[ReadOnly]
				private LambdaParameterValueProvider_Entity forParameter_e;

				// Token: 0x04000B11 RID: 2833
				[ReadOnly]
				private LambdaParameterValueProvider_IComponentData<CItemTransferAccept> forParameter_acceptance;

				// Token: 0x0200041F RID: 1055
				public struct Runtimes
				{
					// Token: 0x04000B12 RID: 2834
					public StructuralChangeEntityProvider _entityProvider;

					// Token: 0x04000B13 RID: 2835
					public LambdaParameterValueProvider_Entity.StructuralChangeRuntime runtime_e;

					// Token: 0x04000B14 RID: 2836
					public LambdaParameterValueProvider_IComponentData<CItemTransferAccept>.StructuralChangeRuntime runtime_acceptance;
				}
			}
		}
	}
}
