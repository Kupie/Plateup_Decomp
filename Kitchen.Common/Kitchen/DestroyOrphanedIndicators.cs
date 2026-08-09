using System;
using System.Runtime.InteropServices;
using Unity.Collections;
using Unity.Collections.LowLevel.Unsafe;
using Unity.Entities;
using Unity.Entities.CodeGeneratedJobForEach;
using Unity.Profiling;

namespace Kitchen
{
	// Token: 0x02000192 RID: 402
	public class DestroyOrphanedIndicators : GenericSystemBase
	{
		// Token: 0x06000546 RID: 1350 RVA: 0x00015CD4 File Offset: 0x00013ED4
		protected override void OnUpdate()
		{
			ForEachLambdaJobDescription entities = base.Entities;
			DestroyOrphanedIndicators.<>c__DisplayClass_OnUpdate_LambdaJob0 <>c__DisplayClass_OnUpdate_LambdaJob = default(DestroyOrphanedIndicators.<>c__DisplayClass_OnUpdate_LambdaJob0);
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

		// Token: 0x06000549 RID: 1353 RVA: 0x00015D76 File Offset: 0x00013F76
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
			this.<>OnUpdate_LambdaJob0_entityQuery = DestroyOrphanedIndicators.<>GetEntityQuery_ForOnUpdate_LambdaJob0_From(this);
			this.<>OnUpdate_LambdaJob0_profilerMarker = new ProfilerMarker("OnUpdate_LambdaJob0");
		}

		// Token: 0x0600054A RID: 1354 RVA: 0x00015D9C File Offset: 0x00013F9C
		public static EntityQuery <>GetEntityQuery_ForOnUpdate_LambdaJob0_From(ComponentSystemBase componentSystem)
		{
			EntityQueryDesc[] array = new EntityQueryDesc[1];
			EntityQueryDesc entityQueryDesc = new EntityQueryDesc();
			array[0] = entityQueryDesc;
			entityQueryDesc.All = new ComponentType[] { ComponentType.ReadOnly<CIndicator>() };
			return componentSystem.GetEntityQuery(array);
		}

		// Token: 0x04000474 RID: 1140
		private EntityQuery <>OnUpdate_LambdaJob0_entityQuery;

		// Token: 0x04000475 RID: 1141
		private ProfilerMarker <>OnUpdate_LambdaJob0_profilerMarker;

		// Token: 0x02000193 RID: 403
		[DOTSCompilerGenerated]
		private struct <>c__DisplayClass_OnUpdate_LambdaJob0
		{
			// Token: 0x0600054B RID: 1355 RVA: 0x00015DFF File Offset: 0x00013FFF
			public void OriginalLambdaBody(Entity e, [In] ref CIndicator indicator)
			{
				this.hostInstance.<OnUpdate>b__0_0(e, in indicator);
			}

			// Token: 0x0600054D RID: 1357 RVA: 0x00015E28 File Offset: 0x00014028
			public unsafe static void PerformLambda(void* jobStructPtr, void* runtimesPtr, Entity entity)
			{
				ref DestroyOrphanedIndicators.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes ptr = ref UnsafeUtility.AsRef<DestroyOrphanedIndicators.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes>(runtimesPtr);
				Entity entity2 = ptr.runtime_e.For(entity);
				CIndicator cindicator2;
				CIndicator cindicator = ptr.runtime_indicator.For(entity, out cindicator2);
				UnsafeUtility.AsRef<DestroyOrphanedIndicators.<>c__DisplayClass_OnUpdate_LambdaJob0>(jobStructPtr).OriginalLambdaBody(entity2, ref cindicator);
			}

			// Token: 0x0600054E RID: 1358 RVA: 0x00015E84 File Offset: 0x00014084
			public unsafe void Execute(ComponentSystemBase componentSystem, EntityQuery query)
			{
				DestroyOrphanedIndicators.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes = this._lambdaParameterValueProviders.PrepareToExecuteWithStructuralChanges(componentSystem, query);
				this._runtimes = &runtimes;
				runtimes._entityProvider.IterateEntities((void*)(&this), (void*)this._runtimes, DestroyOrphanedIndicators.<>c__DisplayClass_OnUpdate_LambdaJob0._performLambdaDelegate);
			}

			// Token: 0x0600054F RID: 1359 RVA: 0x00015ECD File Offset: 0x000140CD
			public void ScheduleTimeInitialize(DestroyOrphanedIndicators componentSystem)
			{
				this.hostInstance = componentSystem;
			}

			// Token: 0x04000476 RID: 1142
			public DestroyOrphanedIndicators hostInstance;

			// Token: 0x04000477 RID: 1143
			private DestroyOrphanedIndicators.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders _lambdaParameterValueProviders;

			// Token: 0x04000478 RID: 1144
			[NativeDisableUnsafePtrRestriction]
			private unsafe DestroyOrphanedIndicators.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes* _runtimes;

			// Token: 0x04000479 RID: 1145
			public static StructuralChangeEntityProvider.PerformLambdaDelegate _performLambdaDelegate = new StructuralChangeEntityProvider.PerformLambdaDelegate(DestroyOrphanedIndicators.<>c__DisplayClass_OnUpdate_LambdaJob0.PerformLambda);

			// Token: 0x02000194 RID: 404
			private struct LambdaParameterValueProviders
			{
				// Token: 0x06000550 RID: 1360 RVA: 0x00015ED6 File Offset: 0x000140D6
				public void ScheduleTimeInitialize(DestroyOrphanedIndicators componentSystem)
				{
					this.forParameter_e.ScheduleTimeInitialize(componentSystem, true);
					this.forParameter_indicator.ScheduleTimeInitialize(componentSystem, true);
				}

				// Token: 0x06000551 RID: 1361 RVA: 0x00015EF4 File Offset: 0x000140F4
				public DestroyOrphanedIndicators.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes PrepareToExecuteWithStructuralChanges(ComponentSystemBase p0, EntityQuery p1)
				{
					DestroyOrphanedIndicators.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes = default(DestroyOrphanedIndicators.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes);
					runtimes._entityProvider.PrepareToExecuteWithStructuralChanges(p0, p1);
					runtimes.runtime_e = this.forParameter_e.PrepareToExecuteWithStructuralChanges(p0, p1);
					runtimes.runtime_indicator = this.forParameter_indicator.PrepareToExecuteWithStructuralChanges(p0, p1);
					return runtimes;
				}

				// Token: 0x0400047A RID: 1146
				[ReadOnly]
				private LambdaParameterValueProvider_Entity forParameter_e;

				// Token: 0x0400047B RID: 1147
				[ReadOnly]
				private LambdaParameterValueProvider_IComponentData<CIndicator> forParameter_indicator;

				// Token: 0x02000195 RID: 405
				public struct Runtimes
				{
					// Token: 0x0400047C RID: 1148
					public StructuralChangeEntityProvider _entityProvider;

					// Token: 0x0400047D RID: 1149
					public LambdaParameterValueProvider_Entity.StructuralChangeRuntime runtime_e;

					// Token: 0x0400047E RID: 1150
					public LambdaParameterValueProvider_IComponentData<CIndicator>.StructuralChangeRuntime runtime_indicator;
				}
			}
		}
	}
}
