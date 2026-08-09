using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Unity.Burst;
using Unity.Collections;
using Unity.Collections.LowLevel.Unsafe;
using Unity.Entities;
using Unity.Entities.CodeGeneratedJobForEach;
using Unity.Jobs.LowLevel.Unsafe;
using Unity.Profiling;

namespace Kitchen
{
	// Token: 0x02000534 RID: 1332
	[FilterModes(AllowedModes = GameSetupMode.All)]
	public class EntityViewManager : GenericSystemBase
	{
		// Token: 0x06000FBC RID: 4028 RVA: 0x0004210C File Offset: 0x0004030C
		protected override void Initialise()
		{
			base.Initialise();
			this.EntityViews = new Dictionary<ViewIdentifier, IObjectView>();
		}

		// Token: 0x06000FBD RID: 4029 RVA: 0x00042120 File Offset: 0x00040320
		public void PerformFullRefresh()
		{
			base.EntityManager.AddComponent<CRefreshView>(base.GetEntityQuery(new ComponentType[] { typeof(CLinkedView) }));
		}

		// Token: 0x06000FBE RID: 4030 RVA: 0x000034D0 File Offset: 0x000016D0
		protected override void OnUpdate()
		{
		}

		// Token: 0x06000FBF RID: 4031 RVA: 0x00042160 File Offset: 0x00040360
		public override void BeforeLoading(SaveSystemType system_type)
		{
			base.BeforeLoading(system_type);
			foreach (KeyValuePair<ViewIdentifier, IObjectView> keyValuePair in this.EntityViews)
			{
				if (keyValuePair.Value != null && keyValuePair.Value.GameObject != null)
				{
					keyValuePair.Value.Remove();
				}
			}
			this.EntityViews.Clear();
		}

		// Token: 0x06000FC0 RID: 4032 RVA: 0x000421E8 File Offset: 0x000403E8
		public override void AfterLoading(SaveSystemType system_type)
		{
			base.AfterLoading(system_type);
			EntityQuery entityQuery = base.GetEntityQuery(new ComponentType[] { typeof(CLinkedView) });
			base.EntityManager.RemoveComponent<CLinkedView>(entityQuery);
			ForEachLambdaJobDescription entities = base.Entities;
			EntityViewManager.<>c__DisplayClass_AfterLoading_LambdaJob0 <>c__DisplayClass_AfterLoading_LambdaJob = default(EntityViewManager.<>c__DisplayClass_AfterLoading_LambdaJob0);
			<>c__DisplayClass_AfterLoading_LambdaJob.ScheduleTimeInitialize(this);
			base.CompleteDependency();
			EntityQuery entityQuery2 = this.<>AfterLoading_LambdaJob0_entityQuery;
			InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate jobChunkRunWithoutJobSystemDelegate = (JobsUtility.JobCompilerEnabled ? EntityViewManager.<>c__DisplayClass_AfterLoading_LambdaJob0.s_RunWithoutJobSystemDelegateFieldBurst : EntityViewManager.<>c__DisplayClass_AfterLoading_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst);
			this.<>AfterLoading_LambdaJob0_profilerMarker.Begin();
			try
			{
				InternalCompilerInterface.RunJobChunk<EntityViewManager.<>c__DisplayClass_AfterLoading_LambdaJob0>(ref <>c__DisplayClass_AfterLoading_LambdaJob, entityQuery2, jobChunkRunWithoutJobSystemDelegate);
			}
			finally
			{
				this.<>AfterLoading_LambdaJob0_profilerMarker.End();
			}
		}

		// Token: 0x06000FC1 RID: 4033 RVA: 0x000422D4 File Offset: 0x000404D4
		protected override void OnDestroy()
		{
			foreach (KeyValuePair<ViewIdentifier, IObjectView> keyValuePair in this.EntityViews)
			{
				try
				{
					keyValuePair.Value.Remove();
				}
				catch
				{
				}
			}
			this.EntityViews.Clear();
		}

		// Token: 0x06000FC3 RID: 4035 RVA: 0x00042348 File Offset: 0x00040548
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
			this.<>AfterLoading_LambdaJob0_entityQuery = EntityViewManager.<>GetEntityQuery_ForAfterLoading_LambdaJob0_From(this);
			EntityViewManager.<>c__DisplayClass_AfterLoading_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst = new InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate(EntityViewManager.<>c__DisplayClass_AfterLoading_LambdaJob0.RunWithoutJobSystem);
			EntityViewManager.<>c__DisplayClass_AfterLoading_LambdaJob0.s_RunWithoutJobSystemDelegateFieldBurst = InternalCompilerInterface.BurstCompile(EntityViewManager.<>c__DisplayClass_AfterLoading_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst);
			this.<>AfterLoading_LambdaJob0_profilerMarker = new ProfilerMarker("AfterLoading_LambdaJob0");
		}

		// Token: 0x06000FC4 RID: 4036 RVA: 0x00042398 File Offset: 0x00040598
		public static EntityQuery <>GetEntityQuery_ForAfterLoading_LambdaJob0_From(ComponentSystemBase componentSystem)
		{
			EntityQueryDesc[] array = new EntityQueryDesc[1];
			EntityQueryDesc entityQueryDesc = new EntityQueryDesc();
			array[0] = entityQueryDesc;
			entityQueryDesc.All = new ComponentType[] { ComponentType.ReadWrite<CPosition>() };
			return componentSystem.GetEntityQuery(array);
		}

		// Token: 0x06000FC5 RID: 4037 RVA: 0x000423FB File Offset: 0x000405FB
		public static void Initialize$<>c__DisplayClass_AfterLoading_LambdaJob0_RunWithoutJobSystem_00000EAC$BurstDirectCall()
		{
			EntityViewManager.<>c__DisplayClass_AfterLoading_LambdaJob0.RunWithoutJobSystem_00000EAC$BurstDirectCall.Initialize();
		}

		// Token: 0x04000D55 RID: 3413
		public Dictionary<ViewIdentifier, IObjectView> EntityViews;

		// Token: 0x04000D56 RID: 3414
		private EntityQuery <>AfterLoading_LambdaJob0_entityQuery;

		// Token: 0x04000D57 RID: 3415
		private ProfilerMarker <>AfterLoading_LambdaJob0_profilerMarker;

		// Token: 0x02000536 RID: 1334
		[NoAlias]
		[BurstCompile]
		[DOTSCompilerGenerated]
		private struct <>c__DisplayClass_AfterLoading_LambdaJob0 : IJobChunk
		{
			// Token: 0x06000FC9 RID: 4041 RVA: 0x0004240E File Offset: 0x0004060E
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			internal void OriginalLambdaBody(Entity entity, ref CPosition pos)
			{
				pos.ForceSnap = true;
			}

			// Token: 0x06000FCA RID: 4042 RVA: 0x00042418 File Offset: 0x00040618
			public unsafe void Execute(ArchetypeChunk chunk, int chunkIndex, int firstEntityIndex)
			{
				EntityViewManager.<>c__DisplayClass_AfterLoading_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes = this._lambdaParameterValueProviders.PrepareToExecuteOnEntitiesInMethod(ref chunk, chunkIndex, firstEntityIndex);
				this._runtimes = &runtimes;
				this.IterateEntities(ref chunk, ref *this._runtimes);
			}

			// Token: 0x06000FCB RID: 4043 RVA: 0x0004245C File Offset: 0x0004065C
			[MethodImpl(MethodImplOptions.NoInlining)]
			public unsafe void IterateEntities(ref ArchetypeChunk chunk, [NoAlias] ref EntityViewManager.<>c__DisplayClass_AfterLoading_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes)
			{
				int count = chunk.Count;
				for (int i = 0; i < count; i++)
				{
					this.OriginalLambdaBody(*runtimes.runtime_entity.For(i), runtimes.runtime_pos.For(i));
				}
			}

			// Token: 0x06000FCC RID: 4044 RVA: 0x000424C0 File Offset: 0x000406C0
			public void ScheduleTimeInitialize(EntityViewManager componentSystem)
			{
				this._lambdaParameterValueProviders.ScheduleTimeInitialize(componentSystem);
			}

			// Token: 0x06000FCD RID: 4045 RVA: 0x000424D1 File Offset: 0x000406D1
			[BurstCompile]
			[MonoPInvokeCallback(typeof(InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate))]
			public unsafe static void RunWithoutJobSystem(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
			{
				EntityViewManager.<>c__DisplayClass_AfterLoading_LambdaJob0.RunWithoutJobSystem_00000EAC$BurstDirectCall.Invoke(archetypeChunkIterator, jobData);
			}

			// Token: 0x06000FCE RID: 4046 RVA: 0x000424DC File Offset: 0x000406DC
			[BurstCompile]
			[MonoPInvokeCallback(typeof(InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate))]
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			public unsafe static void RunWithoutJobSystem$BurstManaged(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
			{
				ref EntityViewManager.<>c__DisplayClass_AfterLoading_LambdaJob0 ptr = ref UnsafeUtility.AsRef<EntityViewManager.<>c__DisplayClass_AfterLoading_LambdaJob0>(jobData);
				(ref ptr).RunWithoutJobs(ref *archetypeChunkIterator);
			}

			// Token: 0x04000D5A RID: 3418
			private EntityViewManager.<>c__DisplayClass_AfterLoading_LambdaJob0.LambdaParameterValueProviders _lambdaParameterValueProviders;

			// Token: 0x04000D5B RID: 3419
			[NativeDisableUnsafePtrRestriction]
			private unsafe EntityViewManager.<>c__DisplayClass_AfterLoading_LambdaJob0.LambdaParameterValueProviders.Runtimes* _runtimes;

			// Token: 0x04000D5C RID: 3420
			static InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst;

			// Token: 0x04000D5D RID: 3421
			static InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldBurst;

			// Token: 0x02000537 RID: 1335
			private struct LambdaParameterValueProviders
			{
				// Token: 0x06000FCF RID: 4047 RVA: 0x000424FD File Offset: 0x000406FD
				public void ScheduleTimeInitialize(EntityViewManager componentSystem)
				{
					this.forParameter_entity.ScheduleTimeInitialize(componentSystem, true);
					this.forParameter_pos.ScheduleTimeInitialize(componentSystem, false);
				}

				// Token: 0x06000FD0 RID: 4048 RVA: 0x0004251C File Offset: 0x0004071C
				public EntityViewManager.<>c__DisplayClass_AfterLoading_LambdaJob0.LambdaParameterValueProviders.Runtimes PrepareToExecuteOnEntitiesInMethod(ref ArchetypeChunk p0, int p1, int p2)
				{
					return new EntityViewManager.<>c__DisplayClass_AfterLoading_LambdaJob0.LambdaParameterValueProviders.Runtimes
					{
						runtime_entity = this.forParameter_entity.PrepareToExecuteOnEntitiesIn(ref p0),
						runtime_pos = this.forParameter_pos.PrepareToExecuteOnEntitiesIn(ref p0)
					};
				}

				// Token: 0x04000D5E RID: 3422
				[NoAlias]
				[ReadOnly]
				private LambdaParameterValueProvider_Entity forParameter_entity;

				// Token: 0x04000D5F RID: 3423
				[NoAlias]
				private LambdaParameterValueProvider_IComponentData<CPosition> forParameter_pos;

				// Token: 0x02000538 RID: 1336
				[NoAlias]
				public struct Runtimes
				{
					// Token: 0x04000D60 RID: 3424
					[NoAlias]
					public LambdaParameterValueProvider_Entity.Runtime runtime_entity;

					// Token: 0x04000D61 RID: 3425
					[NoAlias]
					public LambdaParameterValueProvider_IComponentData<CPosition>.Runtime runtime_pos;
				}
			}

			// Token: 0x02000539 RID: 1337
			// (Invoke) Token: 0x06000FD2 RID: 4050
			public unsafe delegate void RunWithoutJobSystem_00000EAC$PostfixBurstDelegate(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData);

			// Token: 0x0200053A RID: 1338
			internal static class RunWithoutJobSystem_00000EAC$BurstDirectCall
			{
				// Token: 0x06000FD5 RID: 4053 RVA: 0x00042561 File Offset: 0x00040761
				[BurstDiscard]
				private unsafe static void GetFunctionPointerDiscard(ref IntPtr A_0)
				{
					if (EntityViewManager.<>c__DisplayClass_AfterLoading_LambdaJob0.RunWithoutJobSystem_00000EAC$BurstDirectCall.Pointer == 0)
					{
						EntityViewManager.<>c__DisplayClass_AfterLoading_LambdaJob0.RunWithoutJobSystem_00000EAC$BurstDirectCall.Pointer = BurstCompiler.GetILPPMethodFunctionPointer2(EntityViewManager.<>c__DisplayClass_AfterLoading_LambdaJob0.RunWithoutJobSystem_00000EAC$BurstDirectCall.DeferredCompilation, methodof(EntityViewManager.<>c__DisplayClass_AfterLoading_LambdaJob0.RunWithoutJobSystem$BurstManaged(ArchetypeChunkIterator*, void*)).MethodHandle, typeof(EntityViewManager.<>c__DisplayClass_AfterLoading_LambdaJob0.RunWithoutJobSystem_00000EAC$PostfixBurstDelegate).TypeHandle);
					}
					A_0 = EntityViewManager.<>c__DisplayClass_AfterLoading_LambdaJob0.RunWithoutJobSystem_00000EAC$BurstDirectCall.Pointer;
				}

				// Token: 0x06000FD6 RID: 4054 RVA: 0x00042590 File Offset: 0x00040790
				private static IntPtr GetFunctionPointer()
				{
					IntPtr intPtr = (IntPtr)0;
					EntityViewManager.<>c__DisplayClass_AfterLoading_LambdaJob0.RunWithoutJobSystem_00000EAC$BurstDirectCall.GetFunctionPointerDiscard(ref intPtr);
					return intPtr;
				}

				// Token: 0x06000FD7 RID: 4055 RVA: 0x000425A8 File Offset: 0x000407A8
				public unsafe static void Constructor()
				{
					EntityViewManager.<>c__DisplayClass_AfterLoading_LambdaJob0.RunWithoutJobSystem_00000EAC$BurstDirectCall.DeferredCompilation = BurstCompiler.CompileILPPMethod2(methodof(EntityViewManager.<>c__DisplayClass_AfterLoading_LambdaJob0.RunWithoutJobSystem(ArchetypeChunkIterator*, void*)).MethodHandle);
				}

				// Token: 0x06000FD8 RID: 4056 RVA: 0x000034D0 File Offset: 0x000016D0
				public static void Initialize()
				{
				}

				// Token: 0x06000FD9 RID: 4057 RVA: 0x000425B9 File Offset: 0x000407B9
				// Note: this type is marked as 'beforefieldinit'.
				static RunWithoutJobSystem_00000EAC$BurstDirectCall()
				{
					EntityViewManager.<>c__DisplayClass_AfterLoading_LambdaJob0.RunWithoutJobSystem_00000EAC$BurstDirectCall.Constructor();
				}

				// Token: 0x06000FDA RID: 4058 RVA: 0x000425C0 File Offset: 0x000407C0
				public unsafe static void Invoke(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
				{
					if (BurstCompiler.IsEnabled)
					{
						IntPtr functionPointer = EntityViewManager.<>c__DisplayClass_AfterLoading_LambdaJob0.RunWithoutJobSystem_00000EAC$BurstDirectCall.GetFunctionPointer();
						if (functionPointer != 0)
						{
							calli(System.Void(Unity.Entities.ArchetypeChunkIterator*,System.Void*), archetypeChunkIterator, jobData, functionPointer);
							return;
						}
					}
					EntityViewManager.<>c__DisplayClass_AfterLoading_LambdaJob0.RunWithoutJobSystem$BurstManaged(archetypeChunkIterator, jobData);
				}

				// Token: 0x04000D62 RID: 3426
				private static IntPtr Pointer;

				// Token: 0x04000D63 RID: 3427
				private static IntPtr DeferredCompilation;
			}
		}
	}
}
