using System;
using System.Runtime.InteropServices;
using Unity.Collections;
using Unity.Collections.LowLevel.Unsafe;
using Unity.Entities;
using Unity.Entities.CodeGeneratedJobForEach;
using Unity.Profiling;

namespace Kitchen
{
	// Token: 0x020003C6 RID: 966
	public class CleanOrphanedMenus : GameSystemBase
	{
		// Token: 0x06000A78 RID: 2680 RVA: 0x0002AF24 File Offset: 0x00029124
		protected override void OnUpdate()
		{
			ForEachLambdaJobDescription entities = base.Entities;
			CleanOrphanedMenus.<>c__DisplayClass_OnUpdate_LambdaJob0 <>c__DisplayClass_OnUpdate_LambdaJob = default(CleanOrphanedMenus.<>c__DisplayClass_OnUpdate_LambdaJob0);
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

		// Token: 0x06000A7B RID: 2683 RVA: 0x0002AFC2 File Offset: 0x000291C2
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
			this.<>OnUpdate_LambdaJob0_entityQuery = CleanOrphanedMenus.<>GetEntityQuery_ForOnUpdate_LambdaJob0_From(this);
			this.<>OnUpdate_LambdaJob0_profilerMarker = new ProfilerMarker("OnUpdate_LambdaJob0");
		}

		// Token: 0x06000A7C RID: 2684 RVA: 0x0002AFE8 File Offset: 0x000291E8
		public static EntityQuery <>GetEntityQuery_ForOnUpdate_LambdaJob0_From(ComponentSystemBase componentSystem)
		{
			EntityQueryDesc[] array = new EntityQueryDesc[1];
			EntityQueryDesc entityQueryDesc = new EntityQueryDesc();
			array[0] = entityQueryDesc;
			entityQueryDesc.All = new ComponentType[] { ComponentType.ReadOnly<CMenu>() };
			return componentSystem.GetEntityQuery(array);
		}

		// Token: 0x040009F8 RID: 2552
		private EntityQuery <>OnUpdate_LambdaJob0_entityQuery;

		// Token: 0x040009F9 RID: 2553
		private ProfilerMarker <>OnUpdate_LambdaJob0_profilerMarker;

		// Token: 0x020003C7 RID: 967
		[DOTSCompilerGenerated]
		private struct <>c__DisplayClass_OnUpdate_LambdaJob0
		{
			// Token: 0x06000A7D RID: 2685 RVA: 0x0002B04B File Offset: 0x0002924B
			public void OriginalLambdaBody(Entity e, [In] ref CMenu menu)
			{
				this.hostInstance.<OnUpdate>b__0_0(e, in menu);
			}

			// Token: 0x06000A7F RID: 2687 RVA: 0x0002B074 File Offset: 0x00029274
			public unsafe static void PerformLambda(void* jobStructPtr, void* runtimesPtr, Entity entity)
			{
				ref CleanOrphanedMenus.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes ptr = ref UnsafeUtility.AsRef<CleanOrphanedMenus.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes>(runtimesPtr);
				Entity entity2 = ptr.runtime_e.For(entity);
				CMenu cmenu2;
				CMenu cmenu = ptr.runtime_menu.For(entity, out cmenu2);
				UnsafeUtility.AsRef<CleanOrphanedMenus.<>c__DisplayClass_OnUpdate_LambdaJob0>(jobStructPtr).OriginalLambdaBody(entity2, ref cmenu);
			}

			// Token: 0x06000A80 RID: 2688 RVA: 0x0002B0D0 File Offset: 0x000292D0
			public unsafe void Execute(ComponentSystemBase componentSystem, EntityQuery query)
			{
				CleanOrphanedMenus.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes = this._lambdaParameterValueProviders.PrepareToExecuteWithStructuralChanges(componentSystem, query);
				this._runtimes = &runtimes;
				runtimes._entityProvider.IterateEntities((void*)(&this), (void*)this._runtimes, CleanOrphanedMenus.<>c__DisplayClass_OnUpdate_LambdaJob0._performLambdaDelegate);
			}

			// Token: 0x06000A81 RID: 2689 RVA: 0x0002B119 File Offset: 0x00029319
			public void ScheduleTimeInitialize(CleanOrphanedMenus componentSystem)
			{
				this.hostInstance = componentSystem;
			}

			// Token: 0x040009FA RID: 2554
			public CleanOrphanedMenus hostInstance;

			// Token: 0x040009FB RID: 2555
			private CleanOrphanedMenus.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders _lambdaParameterValueProviders;

			// Token: 0x040009FC RID: 2556
			[NativeDisableUnsafePtrRestriction]
			private unsafe CleanOrphanedMenus.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes* _runtimes;

			// Token: 0x040009FD RID: 2557
			public static StructuralChangeEntityProvider.PerformLambdaDelegate _performLambdaDelegate = new StructuralChangeEntityProvider.PerformLambdaDelegate(CleanOrphanedMenus.<>c__DisplayClass_OnUpdate_LambdaJob0.PerformLambda);

			// Token: 0x020003C8 RID: 968
			private struct LambdaParameterValueProviders
			{
				// Token: 0x06000A82 RID: 2690 RVA: 0x0002B122 File Offset: 0x00029322
				public void ScheduleTimeInitialize(CleanOrphanedMenus componentSystem)
				{
					this.forParameter_e.ScheduleTimeInitialize(componentSystem, true);
					this.forParameter_menu.ScheduleTimeInitialize(componentSystem, true);
				}

				// Token: 0x06000A83 RID: 2691 RVA: 0x0002B140 File Offset: 0x00029340
				public CleanOrphanedMenus.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes PrepareToExecuteWithStructuralChanges(ComponentSystemBase p0, EntityQuery p1)
				{
					CleanOrphanedMenus.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes = default(CleanOrphanedMenus.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes);
					runtimes._entityProvider.PrepareToExecuteWithStructuralChanges(p0, p1);
					runtimes.runtime_e = this.forParameter_e.PrepareToExecuteWithStructuralChanges(p0, p1);
					runtimes.runtime_menu = this.forParameter_menu.PrepareToExecuteWithStructuralChanges(p0, p1);
					return runtimes;
				}

				// Token: 0x040009FE RID: 2558
				[ReadOnly]
				private LambdaParameterValueProvider_Entity forParameter_e;

				// Token: 0x040009FF RID: 2559
				[ReadOnly]
				private LambdaParameterValueProvider_IComponentData<CMenu> forParameter_menu;

				// Token: 0x020003C9 RID: 969
				public struct Runtimes
				{
					// Token: 0x04000A00 RID: 2560
					public StructuralChangeEntityProvider _entityProvider;

					// Token: 0x04000A01 RID: 2561
					public LambdaParameterValueProvider_Entity.StructuralChangeRuntime runtime_e;

					// Token: 0x04000A02 RID: 2562
					public LambdaParameterValueProvider_IComponentData<CMenu>.StructuralChangeRuntime runtime_menu;
				}
			}
		}
	}
}
