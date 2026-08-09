using System;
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
	// Token: 0x02000455 RID: 1109
	public class RemoveCompletedMenuRequests : GameSystemBase
	{
		// Token: 0x06000C44 RID: 3140 RVA: 0x00033CE8 File Offset: 0x00031EE8
		protected override void OnUpdate()
		{
			RemoveCompletedMenuRequests.<>c__DisplayClass0_0 CS$<>8__locals1 = default(RemoveCompletedMenuRequests.<>c__DisplayClass0_0);
			CS$<>8__locals1.<>4__this = this;
			CS$<>8__locals1.ecb = base.GetCommandBuffer(ECB.End);
			ForEachLambdaJobDescription entities = base.Entities;
			RemoveCompletedMenuRequests.<>c__DisplayClass_OnUpdate_LambdaJob0 <>c__DisplayClass_OnUpdate_LambdaJob = default(RemoveCompletedMenuRequests.<>c__DisplayClass_OnUpdate_LambdaJob0);
			<>c__DisplayClass_OnUpdate_LambdaJob.ScheduleTimeInitialize(this, ref CS$<>8__locals1);
			base.CompleteDependency();
			EntityQuery entityQuery = this.<>OnUpdate_LambdaJob0_entityQuery;
			InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate jobChunkRunWithoutJobSystemDelegate = (JobsUtility.JobCompilerEnabled ? RemoveCompletedMenuRequests.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldBurst : RemoveCompletedMenuRequests.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst);
			this.<>OnUpdate_LambdaJob0_profilerMarker.Begin();
			try
			{
				InternalCompilerInterface.RunJobChunk<RemoveCompletedMenuRequests.<>c__DisplayClass_OnUpdate_LambdaJob0>(ref <>c__DisplayClass_OnUpdate_LambdaJob, entityQuery, jobChunkRunWithoutJobSystemDelegate);
			}
			finally
			{
				this.<>OnUpdate_LambdaJob0_profilerMarker.End();
			}
			<>c__DisplayClass_OnUpdate_LambdaJob.WriteToDisplayClass(ref CS$<>8__locals1);
		}

		// Token: 0x06000C46 RID: 3142 RVA: 0x00033DB4 File Offset: 0x00031FB4
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
			this.<>OnUpdate_LambdaJob0_entityQuery = RemoveCompletedMenuRequests.<>GetEntityQuery_ForOnUpdate_LambdaJob0_From(this);
			RemoveCompletedMenuRequests.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst = new InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate(RemoveCompletedMenuRequests.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem);
			RemoveCompletedMenuRequests.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldBurst = InternalCompilerInterface.BurstCompile(RemoveCompletedMenuRequests.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst);
			this.<>OnUpdate_LambdaJob0_profilerMarker = new ProfilerMarker("OnUpdate_LambdaJob0");
		}

		// Token: 0x06000C47 RID: 3143 RVA: 0x00033E04 File Offset: 0x00032004
		public static EntityQuery <>GetEntityQuery_ForOnUpdate_LambdaJob0_From(ComponentSystemBase componentSystem)
		{
			EntityQueryDesc[] array = new EntityQueryDesc[1];
			EntityQueryDesc entityQueryDesc = new EntityQueryDesc();
			array[0] = entityQueryDesc;
			entityQueryDesc.All = new ComponentType[] { ComponentType.ReadOnly<CRequestItemOf>() };
			return componentSystem.GetEntityQuery(array);
		}

		// Token: 0x06000C48 RID: 3144 RVA: 0x00033E67 File Offset: 0x00032067
		public static void Initialize$<>c__DisplayClass_OnUpdate_LambdaJob0_RunWithoutJobSystem_000009D4$BurstDirectCall()
		{
			RemoveCompletedMenuRequests.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_000009D4$BurstDirectCall.Initialize();
		}

		// Token: 0x04000B8C RID: 2956
		private EntityQuery <>OnUpdate_LambdaJob0_entityQuery;

		// Token: 0x04000B8D RID: 2957
		private ProfilerMarker <>OnUpdate_LambdaJob0_profilerMarker;

		// Token: 0x02000457 RID: 1111
		[NoAlias]
		[BurstCompile]
		[DOTSCompilerGenerated]
		private struct <>c__DisplayClass_OnUpdate_LambdaJob0 : IJobChunk
		{
			// Token: 0x06000C4B RID: 3147 RVA: 0x00033E6E File Offset: 0x0003206E
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			internal void OriginalLambdaBody(Entity e, in CRequestItemOf requester)
			{
				if (!this._ComponentDataFromEntity_Marker_0.HasComponent(requester.Group))
				{
					this.ecb.DestroyEntity(e);
				}
			}

			// Token: 0x06000C4C RID: 3148 RVA: 0x00033E90 File Offset: 0x00032090
			public void ReadFromDisplayClass(ref RemoveCompletedMenuRequests.<>c__DisplayClass0_0 displayClass)
			{
				this.ecb = displayClass.ecb;
			}

			// Token: 0x06000C4D RID: 3149 RVA: 0x00033E9E File Offset: 0x0003209E
			public void WriteToDisplayClass(ref RemoveCompletedMenuRequests.<>c__DisplayClass0_0 displayClass)
			{
				displayClass.ecb = this.ecb;
			}

			// Token: 0x06000C4E RID: 3150 RVA: 0x00033EAC File Offset: 0x000320AC
			public unsafe void Execute(ArchetypeChunk chunk, int chunkIndex, int firstEntityIndex)
			{
				RemoveCompletedMenuRequests.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes = this._lambdaParameterValueProviders.PrepareToExecuteOnEntitiesInMethod(ref chunk, chunkIndex, firstEntityIndex);
				this._runtimes = &runtimes;
				this.IterateEntities(ref chunk, ref *this._runtimes);
			}

			// Token: 0x06000C4F RID: 3151 RVA: 0x00033EF0 File Offset: 0x000320F0
			[MethodImpl(MethodImplOptions.NoInlining)]
			public unsafe void IterateEntities(ref ArchetypeChunk chunk, [NoAlias] ref RemoveCompletedMenuRequests.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes)
			{
				int count = chunk.Count;
				for (int i = 0; i < count; i++)
				{
					this.OriginalLambdaBody(*runtimes.runtime_e.For(i), runtimes.runtime_requester.For(i));
				}
			}

			// Token: 0x06000C50 RID: 3152 RVA: 0x00033F54 File Offset: 0x00032154
			public void ScheduleTimeInitialize(RemoveCompletedMenuRequests componentSystem, ref RemoveCompletedMenuRequests.<>c__DisplayClass0_0 displayClass)
			{
				this._lambdaParameterValueProviders.ScheduleTimeInitialize(componentSystem);
				this.ReadFromDisplayClass(ref displayClass);
				this._ComponentDataFromEntity_Marker_0 = componentSystem.GetComponentDataFromEntity<CWaitingForItem.Marker>(true);
			}

			// Token: 0x06000C51 RID: 3153 RVA: 0x00033F79 File Offset: 0x00032179
			[MonoPInvokeCallback(typeof(InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate))]
			[BurstCompile]
			public unsafe static void RunWithoutJobSystem(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
			{
				RemoveCompletedMenuRequests.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_000009D4$BurstDirectCall.Invoke(archetypeChunkIterator, jobData);
			}

			// Token: 0x06000C52 RID: 3154 RVA: 0x00033F84 File Offset: 0x00032184
			[MonoPInvokeCallback(typeof(InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate))]
			[BurstCompile]
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			public unsafe static void RunWithoutJobSystem$BurstManaged(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
			{
				ref RemoveCompletedMenuRequests.<>c__DisplayClass_OnUpdate_LambdaJob0 ptr = ref UnsafeUtility.AsRef<RemoveCompletedMenuRequests.<>c__DisplayClass_OnUpdate_LambdaJob0>(jobData);
				(ref ptr).RunWithoutJobs(ref *archetypeChunkIterator);
			}

			// Token: 0x04000B90 RID: 2960
			public EntityCommandBuffer ecb;

			// Token: 0x04000B91 RID: 2961
			[ReadOnly]
			[NoAlias]
			private ComponentDataFromEntity<CWaitingForItem.Marker> _ComponentDataFromEntity_Marker_0;

			// Token: 0x04000B92 RID: 2962
			private RemoveCompletedMenuRequests.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders _lambdaParameterValueProviders;

			// Token: 0x04000B93 RID: 2963
			[NativeDisableUnsafePtrRestriction]
			private unsafe RemoveCompletedMenuRequests.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes* _runtimes;

			// Token: 0x04000B94 RID: 2964
			static InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst;

			// Token: 0x04000B95 RID: 2965
			static InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldBurst;

			// Token: 0x02000458 RID: 1112
			private struct LambdaParameterValueProviders
			{
				// Token: 0x06000C53 RID: 3155 RVA: 0x00033FA5 File Offset: 0x000321A5
				public void ScheduleTimeInitialize(RemoveCompletedMenuRequests componentSystem)
				{
					this.forParameter_e.ScheduleTimeInitialize(componentSystem, true);
					this.forParameter_requester.ScheduleTimeInitialize(componentSystem, true);
				}

				// Token: 0x06000C54 RID: 3156 RVA: 0x00033FC4 File Offset: 0x000321C4
				public RemoveCompletedMenuRequests.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes PrepareToExecuteOnEntitiesInMethod(ref ArchetypeChunk p0, int p1, int p2)
				{
					return new RemoveCompletedMenuRequests.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes
					{
						runtime_e = this.forParameter_e.PrepareToExecuteOnEntitiesIn(ref p0),
						runtime_requester = this.forParameter_requester.PrepareToExecuteOnEntitiesIn(ref p0)
					};
				}

				// Token: 0x04000B96 RID: 2966
				[ReadOnly]
				[NoAlias]
				private LambdaParameterValueProvider_Entity forParameter_e;

				// Token: 0x04000B97 RID: 2967
				[ReadOnly]
				[NoAlias]
				private LambdaParameterValueProvider_IComponentData<CRequestItemOf> forParameter_requester;

				// Token: 0x02000459 RID: 1113
				[NoAlias]
				public struct Runtimes
				{
					// Token: 0x04000B98 RID: 2968
					[NoAlias]
					public LambdaParameterValueProvider_Entity.Runtime runtime_e;

					// Token: 0x04000B99 RID: 2969
					[NoAlias]
					public LambdaParameterValueProvider_IComponentData<CRequestItemOf>.Runtime runtime_requester;
				}
			}

			// Token: 0x0200045A RID: 1114
			// (Invoke) Token: 0x06000C56 RID: 3158
			public unsafe delegate void RunWithoutJobSystem_000009D4$PostfixBurstDelegate(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData);

			// Token: 0x0200045B RID: 1115
			internal static class RunWithoutJobSystem_000009D4$BurstDirectCall
			{
				// Token: 0x06000C59 RID: 3161 RVA: 0x00034009 File Offset: 0x00032209
				[BurstDiscard]
				private unsafe static void GetFunctionPointerDiscard(ref IntPtr A_0)
				{
					if (RemoveCompletedMenuRequests.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_000009D4$BurstDirectCall.Pointer == 0)
					{
						RemoveCompletedMenuRequests.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_000009D4$BurstDirectCall.Pointer = BurstCompiler.GetILPPMethodFunctionPointer2(RemoveCompletedMenuRequests.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_000009D4$BurstDirectCall.DeferredCompilation, methodof(RemoveCompletedMenuRequests.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem$BurstManaged(ArchetypeChunkIterator*, void*)).MethodHandle, typeof(RemoveCompletedMenuRequests.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_000009D4$PostfixBurstDelegate).TypeHandle);
					}
					A_0 = RemoveCompletedMenuRequests.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_000009D4$BurstDirectCall.Pointer;
				}

				// Token: 0x06000C5A RID: 3162 RVA: 0x00034038 File Offset: 0x00032238
				private static IntPtr GetFunctionPointer()
				{
					IntPtr intPtr = (IntPtr)0;
					RemoveCompletedMenuRequests.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_000009D4$BurstDirectCall.GetFunctionPointerDiscard(ref intPtr);
					return intPtr;
				}

				// Token: 0x06000C5B RID: 3163 RVA: 0x00034050 File Offset: 0x00032250
				public unsafe static void Constructor()
				{
					RemoveCompletedMenuRequests.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_000009D4$BurstDirectCall.DeferredCompilation = BurstCompiler.CompileILPPMethod2(methodof(RemoveCompletedMenuRequests.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem(ArchetypeChunkIterator*, void*)).MethodHandle);
				}

				// Token: 0x06000C5C RID: 3164 RVA: 0x0000224F File Offset: 0x0000044F
				public static void Initialize()
				{
				}

				// Token: 0x06000C5D RID: 3165 RVA: 0x00034061 File Offset: 0x00032261
				// Note: this type is marked as 'beforefieldinit'.
				static RunWithoutJobSystem_000009D4$BurstDirectCall()
				{
					RemoveCompletedMenuRequests.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_000009D4$BurstDirectCall.Constructor();
				}

				// Token: 0x06000C5E RID: 3166 RVA: 0x00034068 File Offset: 0x00032268
				public unsafe static void Invoke(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
				{
					if (BurstCompiler.IsEnabled)
					{
						IntPtr functionPointer = RemoveCompletedMenuRequests.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_000009D4$BurstDirectCall.GetFunctionPointer();
						if (functionPointer != 0)
						{
							calli(System.Void(Unity.Entities.ArchetypeChunkIterator*,System.Void*), archetypeChunkIterator, jobData, functionPointer);
							return;
						}
					}
					RemoveCompletedMenuRequests.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem$BurstManaged(archetypeChunkIterator, jobData);
				}

				// Token: 0x04000B9A RID: 2970
				private static IntPtr Pointer;

				// Token: 0x04000B9B RID: 2971
				private static IntPtr DeferredCompilation;
			}
		}
	}
}
