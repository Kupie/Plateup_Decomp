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
	// Token: 0x02000194 RID: 404
	public class CleanAttachmentBuffer : GameSystemBase
	{
		// Token: 0x0600040F RID: 1039 RVA: 0x00012100 File Offset: 0x00010300
		protected override void OnUpdate()
		{
			base.GetCommandBuffer(ECB.End);
			ForEachLambdaJobDescription entities = base.Entities;
			CleanAttachmentBuffer.<>c__DisplayClass_OnUpdate_LambdaJob0 <>c__DisplayClass_OnUpdate_LambdaJob = default(CleanAttachmentBuffer.<>c__DisplayClass_OnUpdate_LambdaJob0);
			<>c__DisplayClass_OnUpdate_LambdaJob.ScheduleTimeInitialize(this);
			base.CompleteDependency();
			EntityQuery entityQuery = this.<>OnUpdate_LambdaJob0_entityQuery;
			InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate jobChunkRunWithoutJobSystemDelegate = (JobsUtility.JobCompilerEnabled ? CleanAttachmentBuffer.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldBurst : CleanAttachmentBuffer.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst);
			this.<>OnUpdate_LambdaJob0_profilerMarker.Begin();
			try
			{
				InternalCompilerInterface.RunJobChunk<CleanAttachmentBuffer.<>c__DisplayClass_OnUpdate_LambdaJob0>(ref <>c__DisplayClass_OnUpdate_LambdaJob, entityQuery, jobChunkRunWithoutJobSystemDelegate);
			}
			finally
			{
				this.<>OnUpdate_LambdaJob0_profilerMarker.End();
			}
		}

		// Token: 0x06000412 RID: 1042 RVA: 0x000121B0 File Offset: 0x000103B0
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
			this.<>OnUpdate_LambdaJob0_entityQuery = CleanAttachmentBuffer.<>GetEntityQuery_ForOnUpdate_LambdaJob0_From(this);
			CleanAttachmentBuffer.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst = new InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate(CleanAttachmentBuffer.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem);
			CleanAttachmentBuffer.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldBurst = InternalCompilerInterface.BurstCompile(CleanAttachmentBuffer.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst);
			this.<>OnUpdate_LambdaJob0_profilerMarker = new ProfilerMarker("OnUpdate_LambdaJob0");
		}

		// Token: 0x06000413 RID: 1043 RVA: 0x00012200 File Offset: 0x00010400
		public static EntityQuery <>GetEntityQuery_ForOnUpdate_LambdaJob0_From(ComponentSystemBase componentSystem)
		{
			EntityQueryDesc[] array = new EntityQueryDesc[1];
			EntityQueryDesc entityQueryDesc = new EntityQueryDesc();
			array[0] = entityQueryDesc;
			entityQueryDesc.All = new ComponentType[] { ComponentType.ReadWrite<CAttachments>() };
			return componentSystem.GetEntityQuery(array);
		}

		// Token: 0x06000414 RID: 1044 RVA: 0x00012263 File Offset: 0x00010463
		public static void Initialize$<>c__DisplayClass_OnUpdate_LambdaJob0_RunWithoutJobSystem_00000334$BurstDirectCall()
		{
			CleanAttachmentBuffer.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_00000334$BurstDirectCall.Initialize();
		}

		// Token: 0x0400039F RID: 927
		private EntityQuery <>OnUpdate_LambdaJob0_entityQuery;

		// Token: 0x040003A0 RID: 928
		private ProfilerMarker <>OnUpdate_LambdaJob0_profilerMarker;

		// Token: 0x02000195 RID: 405
		[BurstCompile]
		[NoAlias]
		[DOTSCompilerGenerated]
		private struct <>c__DisplayClass_OnUpdate_LambdaJob0 : IJobChunk
		{
			// Token: 0x06000415 RID: 1045 RVA: 0x0001226C File Offset: 0x0001046C
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			private void OriginalLambdaBody(Entity e, ref DynamicBuffer<CAttachments> attachments)
			{
				for (int i = attachments.Length - 1; i >= 0; i--)
				{
					CAttachments cattachments = attachments[i];
					if (!this._ComponentDataFromEntity_CAttachedEffect_0.HasComponent(cattachments))
					{
						attachments.RemoveAt(i);
					}
				}
			}

			// Token: 0x06000416 RID: 1046 RVA: 0x000122B0 File Offset: 0x000104B0
			public unsafe void Execute(ArchetypeChunk chunk, int chunkIndex, int firstEntityIndex)
			{
				CleanAttachmentBuffer.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes = this._lambdaParameterValueProviders.PrepareToExecuteOnEntitiesInMethod(ref chunk, chunkIndex, firstEntityIndex);
				this._runtimes = &runtimes;
				this.IterateEntities(ref chunk, ref *this._runtimes);
			}

			// Token: 0x06000417 RID: 1047 RVA: 0x000122F4 File Offset: 0x000104F4
			[MethodImpl(MethodImplOptions.NoInlining)]
			public unsafe void IterateEntities(ref ArchetypeChunk chunk, [NoAlias] ref CleanAttachmentBuffer.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes)
			{
				int count = chunk.Count;
				for (int i = 0; i < count; i++)
				{
					Entity entity = *runtimes.runtime_e.For(i);
					DynamicBuffer<CAttachments> dynamicBuffer = runtimes.runtime_attachments.For(i);
					this.OriginalLambdaBody(entity, ref dynamicBuffer);
				}
			}

			// Token: 0x06000418 RID: 1048 RVA: 0x00012360 File Offset: 0x00010560
			public void ScheduleTimeInitialize(CleanAttachmentBuffer componentSystem)
			{
				this._lambdaParameterValueProviders.ScheduleTimeInitialize(componentSystem);
				this._ComponentDataFromEntity_CAttachedEffect_0 = componentSystem.GetComponentDataFromEntity<CAttachedEffect>(true);
			}

			// Token: 0x06000419 RID: 1049 RVA: 0x0001237E File Offset: 0x0001057E
			[BurstCompile]
			[MonoPInvokeCallback(typeof(InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate))]
			public unsafe static void RunWithoutJobSystem(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
			{
				CleanAttachmentBuffer.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_00000334$BurstDirectCall.Invoke(archetypeChunkIterator, jobData);
			}

			// Token: 0x0600041A RID: 1050 RVA: 0x00012388 File Offset: 0x00010588
			[BurstCompile]
			[MonoPInvokeCallback(typeof(InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate))]
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			public unsafe static void RunWithoutJobSystem$BurstManaged(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
			{
				ref CleanAttachmentBuffer.<>c__DisplayClass_OnUpdate_LambdaJob0 ptr = ref UnsafeUtility.AsRef<CleanAttachmentBuffer.<>c__DisplayClass_OnUpdate_LambdaJob0>(jobData);
				(ref ptr).RunWithoutJobs(ref *archetypeChunkIterator);
			}

			// Token: 0x040003A1 RID: 929
			[NoAlias]
			[ReadOnly]
			private ComponentDataFromEntity<CAttachedEffect> _ComponentDataFromEntity_CAttachedEffect_0;

			// Token: 0x040003A2 RID: 930
			private CleanAttachmentBuffer.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders _lambdaParameterValueProviders;

			// Token: 0x040003A3 RID: 931
			[NativeDisableUnsafePtrRestriction]
			private unsafe CleanAttachmentBuffer.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes* _runtimes;

			// Token: 0x040003A4 RID: 932
			static InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst;

			// Token: 0x040003A5 RID: 933
			static InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldBurst;

			// Token: 0x02000196 RID: 406
			private struct LambdaParameterValueProviders
			{
				// Token: 0x0600041B RID: 1051 RVA: 0x000123A9 File Offset: 0x000105A9
				public void ScheduleTimeInitialize(CleanAttachmentBuffer componentSystem)
				{
					this.forParameter_e.ScheduleTimeInitialize(componentSystem, true);
					this.forParameter_attachments.ScheduleTimeInitialize(componentSystem, false);
				}

				// Token: 0x0600041C RID: 1052 RVA: 0x000123C8 File Offset: 0x000105C8
				public CleanAttachmentBuffer.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes PrepareToExecuteOnEntitiesInMethod(ref ArchetypeChunk p0, int p1, int p2)
				{
					return new CleanAttachmentBuffer.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes
					{
						runtime_e = this.forParameter_e.PrepareToExecuteOnEntitiesIn(ref p0),
						runtime_attachments = this.forParameter_attachments.PrepareToExecuteOnEntitiesIn(ref p0)
					};
				}

				// Token: 0x040003A6 RID: 934
				[NoAlias]
				[ReadOnly]
				private LambdaParameterValueProvider_Entity forParameter_e;

				// Token: 0x040003A7 RID: 935
				[NoAlias]
				private LambdaParameterValueProvider_DynamicBuffer<CAttachments> forParameter_attachments;

				// Token: 0x02000197 RID: 407
				[NoAlias]
				public struct Runtimes
				{
					// Token: 0x040003A8 RID: 936
					[NoAlias]
					public LambdaParameterValueProvider_Entity.Runtime runtime_e;

					// Token: 0x040003A9 RID: 937
					[NoAlias]
					public LambdaParameterValueProvider_DynamicBuffer<CAttachments>.Runtime runtime_attachments;
				}
			}

			// Token: 0x02000198 RID: 408
			// (Invoke) Token: 0x0600041E RID: 1054
			public unsafe delegate void RunWithoutJobSystem_00000334$PostfixBurstDelegate(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData);

			// Token: 0x02000199 RID: 409
			internal static class RunWithoutJobSystem_00000334$BurstDirectCall
			{
				// Token: 0x06000421 RID: 1057 RVA: 0x0001240D File Offset: 0x0001060D
				[BurstDiscard]
				private unsafe static void GetFunctionPointerDiscard(ref IntPtr A_0)
				{
					if (CleanAttachmentBuffer.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_00000334$BurstDirectCall.Pointer == 0)
					{
						CleanAttachmentBuffer.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_00000334$BurstDirectCall.Pointer = BurstCompiler.GetILPPMethodFunctionPointer2(CleanAttachmentBuffer.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_00000334$BurstDirectCall.DeferredCompilation, methodof(CleanAttachmentBuffer.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem$BurstManaged(ArchetypeChunkIterator*, void*)).MethodHandle, typeof(CleanAttachmentBuffer.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_00000334$PostfixBurstDelegate).TypeHandle);
					}
					A_0 = CleanAttachmentBuffer.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_00000334$BurstDirectCall.Pointer;
				}

				// Token: 0x06000422 RID: 1058 RVA: 0x0001243C File Offset: 0x0001063C
				private static IntPtr GetFunctionPointer()
				{
					IntPtr intPtr = (IntPtr)0;
					CleanAttachmentBuffer.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_00000334$BurstDirectCall.GetFunctionPointerDiscard(ref intPtr);
					return intPtr;
				}

				// Token: 0x06000423 RID: 1059 RVA: 0x00012454 File Offset: 0x00010654
				public unsafe static void Constructor()
				{
					CleanAttachmentBuffer.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_00000334$BurstDirectCall.DeferredCompilation = BurstCompiler.CompileILPPMethod2(methodof(CleanAttachmentBuffer.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem(ArchetypeChunkIterator*, void*)).MethodHandle);
				}

				// Token: 0x06000424 RID: 1060 RVA: 0x0000224F File Offset: 0x0000044F
				public static void Initialize()
				{
				}

				// Token: 0x06000425 RID: 1061 RVA: 0x00012465 File Offset: 0x00010665
				// Note: this type is marked as 'beforefieldinit'.
				static RunWithoutJobSystem_00000334$BurstDirectCall()
				{
					CleanAttachmentBuffer.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_00000334$BurstDirectCall.Constructor();
				}

				// Token: 0x06000426 RID: 1062 RVA: 0x0001246C File Offset: 0x0001066C
				public unsafe static void Invoke(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
				{
					if (BurstCompiler.IsEnabled)
					{
						IntPtr functionPointer = CleanAttachmentBuffer.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_00000334$BurstDirectCall.GetFunctionPointer();
						if (functionPointer != 0)
						{
							calli(System.Void(Unity.Entities.ArchetypeChunkIterator*,System.Void*), archetypeChunkIterator, jobData, functionPointer);
							return;
						}
					}
					CleanAttachmentBuffer.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem$BurstManaged(archetypeChunkIterator, jobData);
				}

				// Token: 0x040003AA RID: 938
				private static IntPtr Pointer;

				// Token: 0x040003AB RID: 939
				private static IntPtr DeferredCompilation;
			}
		}
	}
}
