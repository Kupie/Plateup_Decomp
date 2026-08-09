using System;
using System.Runtime.InteropServices;
using Unity.Collections;
using Unity.Collections.LowLevel.Unsafe;
using Unity.Entities;
using Unity.Entities.CodeGeneratedJobForEach;
using Unity.Profiling;

namespace Kitchen
{
	// Token: 0x02000068 RID: 104
	public class ReturnOrphanedHeldAppliances : GameSystemBase
	{
		// Token: 0x0600013A RID: 314 RVA: 0x00007B4C File Offset: 0x00005D4C
		protected override void OnUpdate()
		{
			ForEachLambdaJobDescription entities = base.Entities;
			ReturnOrphanedHeldAppliances.<>c__DisplayClass_OnUpdate_LambdaJob0 <>c__DisplayClass_OnUpdate_LambdaJob = default(ReturnOrphanedHeldAppliances.<>c__DisplayClass_OnUpdate_LambdaJob0);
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

		// Token: 0x0600013D RID: 317 RVA: 0x00007BF5 File Offset: 0x00005DF5
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
			this.<>OnUpdate_LambdaJob0_entityQuery = ReturnOrphanedHeldAppliances.<>GetEntityQuery_ForOnUpdate_LambdaJob0_From(this);
			this.<>OnUpdate_LambdaJob0_profilerMarker = new ProfilerMarker("OnUpdate_LambdaJob0");
		}

		// Token: 0x0600013E RID: 318 RVA: 0x00007C1C File Offset: 0x00005E1C
		public static EntityQuery <>GetEntityQuery_ForOnUpdate_LambdaJob0_From(ComponentSystemBase componentSystem)
		{
			EntityQueryDesc[] array = new EntityQueryDesc[1];
			EntityQueryDesc entityQueryDesc = new EntityQueryDesc();
			array[0] = entityQueryDesc;
			entityQueryDesc.All = new ComponentType[]
			{
				ComponentType.ReadOnly<CHeldAppliance>(),
				ComponentType.ReadOnly<CHeldBy>()
			};
			entityQueryDesc.None = new ComponentType[] { ComponentType.ReadWrite<CReturnItem>() };
			return componentSystem.GetEntityQuery(array);
		}

		// Token: 0x0400010B RID: 267
		private EntityQuery <>OnUpdate_LambdaJob0_entityQuery;

		// Token: 0x0400010C RID: 268
		private ProfilerMarker <>OnUpdate_LambdaJob0_profilerMarker;

		// Token: 0x02000069 RID: 105
		[DOTSCompilerGenerated]
		private struct <>c__DisplayClass_OnUpdate_LambdaJob0
		{
			// Token: 0x0600013F RID: 319 RVA: 0x00007CB2 File Offset: 0x00005EB2
			public void OriginalLambdaBody(Entity e, [In] ref CHeldAppliance held, [In] ref CHeldBy holder)
			{
				this.hostInstance.<OnUpdate>b__0_0(e, in held, in holder);
			}

			// Token: 0x06000141 RID: 321 RVA: 0x00007CE0 File Offset: 0x00005EE0
			public unsafe static void PerformLambda(void* jobStructPtr, void* runtimesPtr, Entity entity)
			{
				ref ReturnOrphanedHeldAppliances.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes ptr = ref UnsafeUtility.AsRef<ReturnOrphanedHeldAppliances.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes>(runtimesPtr);
				Entity entity2 = ptr.runtime_e.For(entity);
				CHeldAppliance cheldAppliance2;
				CHeldAppliance cheldAppliance = ptr.runtime_held.For(entity, out cheldAppliance2);
				CHeldBy cheldBy2;
				CHeldBy cheldBy = ptr.runtime_holder.For(entity, out cheldBy2);
				UnsafeUtility.AsRef<ReturnOrphanedHeldAppliances.<>c__DisplayClass_OnUpdate_LambdaJob0>(jobStructPtr).OriginalLambdaBody(entity2, ref cheldAppliance, ref cheldBy);
			}

			// Token: 0x06000142 RID: 322 RVA: 0x00007D58 File Offset: 0x00005F58
			public unsafe void Execute(ComponentSystemBase componentSystem, EntityQuery query)
			{
				ReturnOrphanedHeldAppliances.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes = this._lambdaParameterValueProviders.PrepareToExecuteWithStructuralChanges(componentSystem, query);
				this._runtimes = &runtimes;
				runtimes._entityProvider.IterateEntities((void*)(&this), (void*)this._runtimes, ReturnOrphanedHeldAppliances.<>c__DisplayClass_OnUpdate_LambdaJob0._performLambdaDelegate);
			}

			// Token: 0x06000143 RID: 323 RVA: 0x00007DA1 File Offset: 0x00005FA1
			public void ScheduleTimeInitialize(ReturnOrphanedHeldAppliances componentSystem)
			{
				this.hostInstance = componentSystem;
			}

			// Token: 0x0400010D RID: 269
			public ReturnOrphanedHeldAppliances hostInstance;

			// Token: 0x0400010E RID: 270
			private ReturnOrphanedHeldAppliances.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders _lambdaParameterValueProviders;

			// Token: 0x0400010F RID: 271
			[NativeDisableUnsafePtrRestriction]
			private unsafe ReturnOrphanedHeldAppliances.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes* _runtimes;

			// Token: 0x04000110 RID: 272
			public static StructuralChangeEntityProvider.PerformLambdaDelegate _performLambdaDelegate = new StructuralChangeEntityProvider.PerformLambdaDelegate(ReturnOrphanedHeldAppliances.<>c__DisplayClass_OnUpdate_LambdaJob0.PerformLambda);

			// Token: 0x0200006A RID: 106
			private struct LambdaParameterValueProviders
			{
				// Token: 0x06000144 RID: 324 RVA: 0x00007DAA File Offset: 0x00005FAA
				public void ScheduleTimeInitialize(ReturnOrphanedHeldAppliances componentSystem)
				{
					this.forParameter_e.ScheduleTimeInitialize(componentSystem, true);
					this.forParameter_held.ScheduleTimeInitialize(componentSystem, true);
					this.forParameter_holder.ScheduleTimeInitialize(componentSystem, true);
				}

				// Token: 0x06000145 RID: 325 RVA: 0x00007DD4 File Offset: 0x00005FD4
				public ReturnOrphanedHeldAppliances.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes PrepareToExecuteWithStructuralChanges(ComponentSystemBase p0, EntityQuery p1)
				{
					ReturnOrphanedHeldAppliances.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes = default(ReturnOrphanedHeldAppliances.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes);
					runtimes._entityProvider.PrepareToExecuteWithStructuralChanges(p0, p1);
					runtimes.runtime_e = this.forParameter_e.PrepareToExecuteWithStructuralChanges(p0, p1);
					runtimes.runtime_held = this.forParameter_held.PrepareToExecuteWithStructuralChanges(p0, p1);
					runtimes.runtime_holder = this.forParameter_holder.PrepareToExecuteWithStructuralChanges(p0, p1);
					return runtimes;
				}

				// Token: 0x04000111 RID: 273
				[ReadOnly]
				private LambdaParameterValueProvider_Entity forParameter_e;

				// Token: 0x04000112 RID: 274
				[ReadOnly]
				private LambdaParameterValueProvider_IComponentData_Tag<CHeldAppliance> forParameter_held;

				// Token: 0x04000113 RID: 275
				[ReadOnly]
				private LambdaParameterValueProvider_IComponentData<CHeldBy> forParameter_holder;

				// Token: 0x0200006B RID: 107
				public struct Runtimes
				{
					// Token: 0x04000114 RID: 276
					public StructuralChangeEntityProvider _entityProvider;

					// Token: 0x04000115 RID: 277
					public LambdaParameterValueProvider_Entity.StructuralChangeRuntime runtime_e;

					// Token: 0x04000116 RID: 278
					public LambdaParameterValueProvider_IComponentData_Tag<CHeldAppliance>.StructuralChangeRuntime runtime_held;

					// Token: 0x04000117 RID: 279
					public LambdaParameterValueProvider_IComponentData<CHeldBy>.StructuralChangeRuntime runtime_holder;
				}
			}
		}
	}
}
