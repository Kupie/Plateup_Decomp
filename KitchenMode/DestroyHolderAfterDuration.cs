using System;
using System.Runtime.InteropServices;
using Unity.Collections;
using Unity.Collections.LowLevel.Unsafe;
using Unity.Entities;
using Unity.Entities.CodeGeneratedJobForEach;
using Unity.Profiling;

namespace Kitchen
{
	// Token: 0x02000125 RID: 293
	public class DestroyHolderAfterDuration : GameSystemBase
	{
		// Token: 0x06000284 RID: 644 RVA: 0x0000D8BC File Offset: 0x0000BABC
		protected override void OnUpdate()
		{
			ForEachLambdaJobDescription entities = base.Entities;
			DestroyHolderAfterDuration.<>c__DisplayClass_OnUpdate_LambdaJob0 <>c__DisplayClass_OnUpdate_LambdaJob = default(DestroyHolderAfterDuration.<>c__DisplayClass_OnUpdate_LambdaJob0);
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

		// Token: 0x06000287 RID: 647 RVA: 0x0000D978 File Offset: 0x0000BB78
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
			this.<>OnUpdate_LambdaJob0_entityQuery = DestroyHolderAfterDuration.<>GetEntityQuery_ForOnUpdate_LambdaJob0_From(this);
			this.<>OnUpdate_LambdaJob0_profilerMarker = new ProfilerMarker("OnUpdate_LambdaJob0");
		}

		// Token: 0x06000288 RID: 648 RVA: 0x0000D99C File Offset: 0x0000BB9C
		public static EntityQuery <>GetEntityQuery_ForOnUpdate_LambdaJob0_From(ComponentSystemBase componentSystem)
		{
			EntityQueryDesc[] array = new EntityQueryDesc[1];
			EntityQueryDesc entityQueryDesc = new EntityQueryDesc();
			array[0] = entityQueryDesc;
			entityQueryDesc.All = new ComponentType[]
			{
				ComponentType.ReadWrite<CItemHolder>(),
				ComponentType.ReadOnly<CTakesDuration>(),
				ComponentType.ReadOnly<CDestroyHolderAfterDuration>()
			};
			return componentSystem.GetEntityQuery(array);
		}

		// Token: 0x04000283 RID: 643
		private EntityQuery <>OnUpdate_LambdaJob0_entityQuery;

		// Token: 0x04000284 RID: 644
		private ProfilerMarker <>OnUpdate_LambdaJob0_profilerMarker;

		// Token: 0x02000126 RID: 294
		[DOTSCompilerGenerated]
		private struct <>c__DisplayClass_OnUpdate_LambdaJob0
		{
			// Token: 0x06000289 RID: 649 RVA: 0x0000DA1F File Offset: 0x0000BC1F
			public void OriginalLambdaBody(Entity e, ref CItemHolder holder, [In] ref CTakesDuration duration, [In] ref CDestroyHolderAfterDuration empty)
			{
				this.hostInstance.<OnUpdate>b__0_0(e, ref holder, in duration, in empty);
			}

			// Token: 0x0600028B RID: 651 RVA: 0x0000DA50 File Offset: 0x0000BC50
			public unsafe static void PerformLambda(void* jobStructPtr, void* runtimesPtr, Entity entity)
			{
				ref DestroyHolderAfterDuration.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes ptr = ref UnsafeUtility.AsRef<DestroyHolderAfterDuration.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes>(runtimesPtr);
				Entity entity2 = ptr.runtime_e.For(entity);
				CItemHolder citemHolder2;
				CItemHolder citemHolder = ptr.runtime_holder.For(entity, out citemHolder2);
				CTakesDuration ctakesDuration2;
				CTakesDuration ctakesDuration = ptr.runtime_duration.For(entity, out ctakesDuration2);
				CDestroyHolderAfterDuration cdestroyHolderAfterDuration2;
				CDestroyHolderAfterDuration cdestroyHolderAfterDuration = ptr.runtime_empty.For(entity, out cdestroyHolderAfterDuration2);
				UnsafeUtility.AsRef<DestroyHolderAfterDuration.<>c__DisplayClass_OnUpdate_LambdaJob0>(jobStructPtr).OriginalLambdaBody(entity2, ref citemHolder, ref ctakesDuration, ref cdestroyHolderAfterDuration);
				ptr.runtime_holder.WriteBack(entity, ref citemHolder, ref citemHolder2);
			}

			// Token: 0x0600028C RID: 652 RVA: 0x0000DAF8 File Offset: 0x0000BCF8
			public unsafe void Execute(ComponentSystemBase componentSystem, EntityQuery query)
			{
				DestroyHolderAfterDuration.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes = this._lambdaParameterValueProviders.PrepareToExecuteWithStructuralChanges(componentSystem, query);
				this._runtimes = &runtimes;
				runtimes._entityProvider.IterateEntities((void*)(&this), (void*)this._runtimes, DestroyHolderAfterDuration.<>c__DisplayClass_OnUpdate_LambdaJob0._performLambdaDelegate);
			}

			// Token: 0x0600028D RID: 653 RVA: 0x0000DB41 File Offset: 0x0000BD41
			public void ScheduleTimeInitialize(DestroyHolderAfterDuration componentSystem)
			{
				this.hostInstance = componentSystem;
			}

			// Token: 0x04000285 RID: 645
			public DestroyHolderAfterDuration hostInstance;

			// Token: 0x04000286 RID: 646
			private DestroyHolderAfterDuration.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders _lambdaParameterValueProviders;

			// Token: 0x04000287 RID: 647
			[NativeDisableUnsafePtrRestriction]
			private unsafe DestroyHolderAfterDuration.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes* _runtimes;

			// Token: 0x04000288 RID: 648
			public static StructuralChangeEntityProvider.PerformLambdaDelegate _performLambdaDelegate = new StructuralChangeEntityProvider.PerformLambdaDelegate(DestroyHolderAfterDuration.<>c__DisplayClass_OnUpdate_LambdaJob0.PerformLambda);

			// Token: 0x02000127 RID: 295
			private struct LambdaParameterValueProviders
			{
				// Token: 0x0600028E RID: 654 RVA: 0x0000DB4A File Offset: 0x0000BD4A
				public void ScheduleTimeInitialize(DestroyHolderAfterDuration componentSystem)
				{
					this.forParameter_e.ScheduleTimeInitialize(componentSystem, true);
					this.forParameter_holder.ScheduleTimeInitialize(componentSystem, false);
					this.forParameter_duration.ScheduleTimeInitialize(componentSystem, true);
					this.forParameter_empty.ScheduleTimeInitialize(componentSystem, true);
				}

				// Token: 0x0600028F RID: 655 RVA: 0x0000DB80 File Offset: 0x0000BD80
				public DestroyHolderAfterDuration.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes PrepareToExecuteWithStructuralChanges(ComponentSystemBase p0, EntityQuery p1)
				{
					DestroyHolderAfterDuration.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes = default(DestroyHolderAfterDuration.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes);
					runtimes._entityProvider.PrepareToExecuteWithStructuralChanges(p0, p1);
					runtimes.runtime_e = this.forParameter_e.PrepareToExecuteWithStructuralChanges(p0, p1);
					runtimes.runtime_holder = this.forParameter_holder.PrepareToExecuteWithStructuralChanges(p0, p1);
					runtimes.runtime_duration = this.forParameter_duration.PrepareToExecuteWithStructuralChanges(p0, p1);
					runtimes.runtime_empty = this.forParameter_empty.PrepareToExecuteWithStructuralChanges(p0, p1);
					return runtimes;
				}

				// Token: 0x04000289 RID: 649
				[ReadOnly]
				private LambdaParameterValueProvider_Entity forParameter_e;

				// Token: 0x0400028A RID: 650
				private LambdaParameterValueProvider_IComponentData<CItemHolder> forParameter_holder;

				// Token: 0x0400028B RID: 651
				[ReadOnly]
				private LambdaParameterValueProvider_IComponentData<CTakesDuration> forParameter_duration;

				// Token: 0x0400028C RID: 652
				[ReadOnly]
				private LambdaParameterValueProvider_IComponentData_Tag<CDestroyHolderAfterDuration> forParameter_empty;

				// Token: 0x02000128 RID: 296
				public struct Runtimes
				{
					// Token: 0x0400028D RID: 653
					public StructuralChangeEntityProvider _entityProvider;

					// Token: 0x0400028E RID: 654
					public LambdaParameterValueProvider_Entity.StructuralChangeRuntime runtime_e;

					// Token: 0x0400028F RID: 655
					public LambdaParameterValueProvider_IComponentData<CItemHolder>.StructuralChangeRuntime runtime_holder;

					// Token: 0x04000290 RID: 656
					public LambdaParameterValueProvider_IComponentData<CTakesDuration>.StructuralChangeRuntime runtime_duration;

					// Token: 0x04000291 RID: 657
					public LambdaParameterValueProvider_IComponentData_Tag<CDestroyHolderAfterDuration>.StructuralChangeRuntime runtime_empty;
				}
			}
		}
	}
}
