using System;
using Unity.Collections;
using Unity.Collections.LowLevel.Unsafe;
using Unity.Entities;
using Unity.Entities.CodeGeneratedJobForEach;
using Unity.Profiling;

namespace Kitchen
{
	// Token: 0x0200064F RID: 1615
	[UpdateInGroup(typeof(HighPriorityInteractionGroup))]
	[UpdateBefore(typeof(UpdateTakesDuration))]
	public class InstantProcessToolCompleteProxyDuration : GameSystemBase
	{
		// Token: 0x06001289 RID: 4745 RVA: 0x000500DC File Offset: 0x0004E2DC
		protected override void OnUpdate()
		{
			ForEachLambdaJobDescription entities = base.Entities;
			InstantProcessToolCompleteProxyDuration.<>c__DisplayClass_OnUpdate_LambdaJob0 <>c__DisplayClass_OnUpdate_LambdaJob = default(InstantProcessToolCompleteProxyDuration.<>c__DisplayClass_OnUpdate_LambdaJob0);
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

		// Token: 0x0600128C RID: 4748 RVA: 0x0005029E File Offset: 0x0004E49E
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
			this.<>OnUpdate_LambdaJob0_entityQuery = InstantProcessToolCompleteProxyDuration.<>GetEntityQuery_ForOnUpdate_LambdaJob0_From(this);
			this.<>OnUpdate_LambdaJob0_profilerMarker = new ProfilerMarker("OnUpdate_LambdaJob0");
		}

		// Token: 0x0600128D RID: 4749 RVA: 0x000502C4 File Offset: 0x0004E4C4
		public static EntityQuery <>GetEntityQuery_ForOnUpdate_LambdaJob0_From(ComponentSystemBase componentSystem)
		{
			EntityQueryDesc[] array = new EntityQueryDesc[1];
			EntityQueryDesc entityQueryDesc = new EntityQueryDesc();
			array[0] = entityQueryDesc;
			entityQueryDesc.All = new ComponentType[] { ComponentType.ReadWrite<CTakesDuration>() };
			entityQueryDesc.None = new ComponentType[]
			{
				ComponentType.ReadWrite<CInstantlyCompleteDuration>(),
				ComponentType.ReadWrite<CPreventUse>()
			};
			return componentSystem.GetEntityQuery(array);
		}

		// Token: 0x04001240 RID: 4672
		private EntityQuery <>OnUpdate_LambdaJob0_entityQuery;

		// Token: 0x04001241 RID: 4673
		private ProfilerMarker <>OnUpdate_LambdaJob0_profilerMarker;

		// Token: 0x02000650 RID: 1616
		[DOTSCompilerGenerated]
		private struct <>c__DisplayClass_OnUpdate_LambdaJob0
		{
			// Token: 0x0600128E RID: 4750 RVA: 0x0005035A File Offset: 0x0004E55A
			public void OriginalLambdaBody(Entity e, ref CTakesDuration duration)
			{
				this.hostInstance.<OnUpdate>b__0_0(e, ref duration);
			}

			// Token: 0x06001290 RID: 4752 RVA: 0x00050384 File Offset: 0x0004E584
			public unsafe static void PerformLambda(void* jobStructPtr, void* runtimesPtr, Entity entity)
			{
				ref InstantProcessToolCompleteProxyDuration.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes ptr = ref UnsafeUtility.AsRef<InstantProcessToolCompleteProxyDuration.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes>(runtimesPtr);
				Entity entity2 = ptr.runtime_e.For(entity);
				CTakesDuration ctakesDuration2;
				CTakesDuration ctakesDuration = ptr.runtime_duration.For(entity, out ctakesDuration2);
				UnsafeUtility.AsRef<InstantProcessToolCompleteProxyDuration.<>c__DisplayClass_OnUpdate_LambdaJob0>(jobStructPtr).OriginalLambdaBody(entity2, ref ctakesDuration);
				ptr.runtime_duration.WriteBack(entity, ref ctakesDuration, ref ctakesDuration2);
			}

			// Token: 0x06001291 RID: 4753 RVA: 0x000503F8 File Offset: 0x0004E5F8
			public unsafe void Execute(ComponentSystemBase componentSystem, EntityQuery query)
			{
				InstantProcessToolCompleteProxyDuration.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes = this._lambdaParameterValueProviders.PrepareToExecuteWithStructuralChanges(componentSystem, query);
				this._runtimes = &runtimes;
				runtimes._entityProvider.IterateEntities((void*)(&this), (void*)this._runtimes, InstantProcessToolCompleteProxyDuration.<>c__DisplayClass_OnUpdate_LambdaJob0._performLambdaDelegate);
			}

			// Token: 0x06001292 RID: 4754 RVA: 0x00050441 File Offset: 0x0004E641
			public void ScheduleTimeInitialize(InstantProcessToolCompleteProxyDuration componentSystem)
			{
				this.hostInstance = componentSystem;
			}

			// Token: 0x04001242 RID: 4674
			public InstantProcessToolCompleteProxyDuration hostInstance;

			// Token: 0x04001243 RID: 4675
			private InstantProcessToolCompleteProxyDuration.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders _lambdaParameterValueProviders;

			// Token: 0x04001244 RID: 4676
			[NativeDisableUnsafePtrRestriction]
			private unsafe InstantProcessToolCompleteProxyDuration.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes* _runtimes;

			// Token: 0x04001245 RID: 4677
			public static StructuralChangeEntityProvider.PerformLambdaDelegate _performLambdaDelegate = new StructuralChangeEntityProvider.PerformLambdaDelegate(InstantProcessToolCompleteProxyDuration.<>c__DisplayClass_OnUpdate_LambdaJob0.PerformLambda);

			// Token: 0x02000651 RID: 1617
			private struct LambdaParameterValueProviders
			{
				// Token: 0x06001293 RID: 4755 RVA: 0x0005044A File Offset: 0x0004E64A
				public void ScheduleTimeInitialize(InstantProcessToolCompleteProxyDuration componentSystem)
				{
					this.forParameter_e.ScheduleTimeInitialize(componentSystem, true);
					this.forParameter_duration.ScheduleTimeInitialize(componentSystem, false);
				}

				// Token: 0x06001294 RID: 4756 RVA: 0x00050468 File Offset: 0x0004E668
				public InstantProcessToolCompleteProxyDuration.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes PrepareToExecuteWithStructuralChanges(ComponentSystemBase p0, EntityQuery p1)
				{
					InstantProcessToolCompleteProxyDuration.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes = default(InstantProcessToolCompleteProxyDuration.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes);
					runtimes._entityProvider.PrepareToExecuteWithStructuralChanges(p0, p1);
					runtimes.runtime_e = this.forParameter_e.PrepareToExecuteWithStructuralChanges(p0, p1);
					runtimes.runtime_duration = this.forParameter_duration.PrepareToExecuteWithStructuralChanges(p0, p1);
					return runtimes;
				}

				// Token: 0x04001246 RID: 4678
				[ReadOnly]
				private LambdaParameterValueProvider_Entity forParameter_e;

				// Token: 0x04001247 RID: 4679
				private LambdaParameterValueProvider_IComponentData<CTakesDuration> forParameter_duration;

				// Token: 0x02000652 RID: 1618
				public struct Runtimes
				{
					// Token: 0x04001248 RID: 4680
					public StructuralChangeEntityProvider _entityProvider;

					// Token: 0x04001249 RID: 4681
					public LambdaParameterValueProvider_Entity.StructuralChangeRuntime runtime_e;

					// Token: 0x0400124A RID: 4682
					public LambdaParameterValueProvider_IComponentData<CTakesDuration>.StructuralChangeRuntime runtime_duration;
				}
			}
		}
	}
}
