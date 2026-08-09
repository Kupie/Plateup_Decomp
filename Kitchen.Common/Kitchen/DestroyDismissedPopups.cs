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
	// Token: 0x020001AE RID: 430
	[UpdateBefore(typeof(ShowPriorityPopup))]
	public class DestroyDismissedPopups : GenericSystemBase
	{
		// Token: 0x0600058C RID: 1420 RVA: 0x00016D74 File Offset: 0x00014F74
		protected override void OnUpdate()
		{
			DestroyDismissedPopups.<>c__DisplayClass0_0 CS$<>8__locals1 = default(DestroyDismissedPopups.<>c__DisplayClass0_0);
			CS$<>8__locals1.ecb = base.GetCommandBuffer(ECB.End);
			ForEachLambdaJobDescription entities = base.Entities;
			DestroyDismissedPopups.<>c__DisplayClass_OnUpdate_LambdaJob0 <>c__DisplayClass_OnUpdate_LambdaJob = default(DestroyDismissedPopups.<>c__DisplayClass_OnUpdate_LambdaJob0);
			<>c__DisplayClass_OnUpdate_LambdaJob.ScheduleTimeInitialize(this, ref CS$<>8__locals1);
			base.CompleteDependency();
			EntityQuery entityQuery = this.<>OnUpdate_LambdaJob0_entityQuery;
			InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate jobChunkRunWithoutJobSystemDelegate = (JobsUtility.JobCompilerEnabled ? DestroyDismissedPopups.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldBurst : DestroyDismissedPopups.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst);
			this.<>OnUpdate_LambdaJob0_profilerMarker.Begin();
			try
			{
				InternalCompilerInterface.RunJobChunk<DestroyDismissedPopups.<>c__DisplayClass_OnUpdate_LambdaJob0>(ref <>c__DisplayClass_OnUpdate_LambdaJob, entityQuery, jobChunkRunWithoutJobSystemDelegate);
			}
			finally
			{
				this.<>OnUpdate_LambdaJob0_profilerMarker.End();
			}
			<>c__DisplayClass_OnUpdate_LambdaJob.WriteToDisplayClass(ref CS$<>8__locals1);
		}

		// Token: 0x0600058E RID: 1422 RVA: 0x00016E34 File Offset: 0x00015034
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
			this.<>OnUpdate_LambdaJob0_entityQuery = DestroyDismissedPopups.<>GetEntityQuery_ForOnUpdate_LambdaJob0_From(this);
			DestroyDismissedPopups.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst = new InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate(DestroyDismissedPopups.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem);
			DestroyDismissedPopups.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldBurst = InternalCompilerInterface.BurstCompile(DestroyDismissedPopups.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst);
			this.<>OnUpdate_LambdaJob0_profilerMarker = new ProfilerMarker("OnUpdate_LambdaJob0");
		}

		// Token: 0x0600058F RID: 1423 RVA: 0x00016E84 File Offset: 0x00015084
		public static EntityQuery <>GetEntityQuery_ForOnUpdate_LambdaJob0_From(ComponentSystemBase componentSystem)
		{
			EntityQueryDesc[] array = new EntityQueryDesc[1];
			EntityQueryDesc entityQueryDesc = new EntityQueryDesc();
			array[0] = entityQueryDesc;
			entityQueryDesc.All = new ComponentType[] { ComponentType.ReadOnly<CPopup>() };
			return componentSystem.GetEntityQuery(array);
		}

		// Token: 0x06000590 RID: 1424 RVA: 0x00016EE7 File Offset: 0x000150E7
		public static void Initialize$<>c__DisplayClass_OnUpdate_LambdaJob0_RunWithoutJobSystem_000004E4$BurstDirectCall()
		{
			DestroyDismissedPopups.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_000004E4$BurstDirectCall.Initialize();
		}

		// Token: 0x040004B4 RID: 1204
		private EntityQuery <>OnUpdate_LambdaJob0_entityQuery;

		// Token: 0x040004B5 RID: 1205
		private ProfilerMarker <>OnUpdate_LambdaJob0_profilerMarker;

		// Token: 0x020001B0 RID: 432
		[DOTSCompilerGenerated]
		[NoAlias]
		[BurstCompile]
		private struct <>c__DisplayClass_OnUpdate_LambdaJob0 : IJobChunk
		{
			// Token: 0x06000593 RID: 1427 RVA: 0x00016EEE File Offset: 0x000150EE
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			internal void OriginalLambdaBody(Entity e, in CPopup popup)
			{
				if (popup.Dismiss)
				{
					this.ecb.DestroyEntity(e);
				}
			}

			// Token: 0x06000594 RID: 1428 RVA: 0x00016F04 File Offset: 0x00015104
			public void ReadFromDisplayClass(ref DestroyDismissedPopups.<>c__DisplayClass0_0 displayClass)
			{
				this.ecb = displayClass.ecb;
			}

			// Token: 0x06000595 RID: 1429 RVA: 0x00016F12 File Offset: 0x00015112
			public void WriteToDisplayClass(ref DestroyDismissedPopups.<>c__DisplayClass0_0 displayClass)
			{
				displayClass.ecb = this.ecb;
			}

			// Token: 0x06000596 RID: 1430 RVA: 0x00016F20 File Offset: 0x00015120
			public unsafe void Execute(ArchetypeChunk chunk, int chunkIndex, int firstEntityIndex)
			{
				DestroyDismissedPopups.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes = this._lambdaParameterValueProviders.PrepareToExecuteOnEntitiesInMethod(ref chunk, chunkIndex, firstEntityIndex);
				this._runtimes = &runtimes;
				this.IterateEntities(ref chunk, ref *this._runtimes);
			}

			// Token: 0x06000597 RID: 1431 RVA: 0x00016F64 File Offset: 0x00015164
			[MethodImpl(MethodImplOptions.NoInlining)]
			public unsafe void IterateEntities(ref ArchetypeChunk chunk, [NoAlias] ref DestroyDismissedPopups.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes)
			{
				int count = chunk.Count;
				for (int i = 0; i < count; i++)
				{
					this.OriginalLambdaBody(*runtimes.runtime_e.For(i), runtimes.runtime_popup.For(i));
				}
			}

			// Token: 0x06000598 RID: 1432 RVA: 0x00016FC8 File Offset: 0x000151C8
			public void ScheduleTimeInitialize(DestroyDismissedPopups componentSystem, ref DestroyDismissedPopups.<>c__DisplayClass0_0 displayClass)
			{
				this._lambdaParameterValueProviders.ScheduleTimeInitialize(componentSystem);
				this.ReadFromDisplayClass(ref displayClass);
			}

			// Token: 0x06000599 RID: 1433 RVA: 0x00016FE0 File Offset: 0x000151E0
			[MonoPInvokeCallback(typeof(InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate))]
			[BurstCompile]
			public unsafe static void RunWithoutJobSystem(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
			{
				DestroyDismissedPopups.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_000004E4$BurstDirectCall.Invoke(archetypeChunkIterator, jobData);
			}

			// Token: 0x0600059A RID: 1434 RVA: 0x00016FEC File Offset: 0x000151EC
			[MonoPInvokeCallback(typeof(InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate))]
			[BurstCompile]
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			public unsafe static void RunWithoutJobSystem$BurstManaged(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
			{
				ref DestroyDismissedPopups.<>c__DisplayClass_OnUpdate_LambdaJob0 ptr = ref UnsafeUtility.AsRef<DestroyDismissedPopups.<>c__DisplayClass_OnUpdate_LambdaJob0>(jobData);
				(ref ptr).RunWithoutJobs(ref *archetypeChunkIterator);
			}

			// Token: 0x040004B7 RID: 1207
			public EntityCommandBuffer ecb;

			// Token: 0x040004B8 RID: 1208
			private DestroyDismissedPopups.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders _lambdaParameterValueProviders;

			// Token: 0x040004B9 RID: 1209
			[NativeDisableUnsafePtrRestriction]
			private unsafe DestroyDismissedPopups.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes* _runtimes;

			// Token: 0x040004BA RID: 1210
			static InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst;

			// Token: 0x040004BB RID: 1211
			static InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldBurst;

			// Token: 0x020001B1 RID: 433
			private struct LambdaParameterValueProviders
			{
				// Token: 0x0600059B RID: 1435 RVA: 0x0001700D File Offset: 0x0001520D
				public void ScheduleTimeInitialize(DestroyDismissedPopups componentSystem)
				{
					this.forParameter_e.ScheduleTimeInitialize(componentSystem, true);
					this.forParameter_popup.ScheduleTimeInitialize(componentSystem, true);
				}

				// Token: 0x0600059C RID: 1436 RVA: 0x0001702C File Offset: 0x0001522C
				public DestroyDismissedPopups.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes PrepareToExecuteOnEntitiesInMethod(ref ArchetypeChunk p0, int p1, int p2)
				{
					return new DestroyDismissedPopups.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes
					{
						runtime_e = this.forParameter_e.PrepareToExecuteOnEntitiesIn(ref p0),
						runtime_popup = this.forParameter_popup.PrepareToExecuteOnEntitiesIn(ref p0)
					};
				}

				// Token: 0x040004BC RID: 1212
				[ReadOnly]
				[NoAlias]
				private LambdaParameterValueProvider_Entity forParameter_e;

				// Token: 0x040004BD RID: 1213
				[NoAlias]
				[ReadOnly]
				private LambdaParameterValueProvider_IComponentData<CPopup> forParameter_popup;

				// Token: 0x020001B2 RID: 434
				[NoAlias]
				public struct Runtimes
				{
					// Token: 0x040004BE RID: 1214
					[NoAlias]
					public LambdaParameterValueProvider_Entity.Runtime runtime_e;

					// Token: 0x040004BF RID: 1215
					[NoAlias]
					public LambdaParameterValueProvider_IComponentData<CPopup>.Runtime runtime_popup;
				}
			}

			// Token: 0x020001B3 RID: 435
			// (Invoke) Token: 0x0600059E RID: 1438
			public unsafe delegate void RunWithoutJobSystem_000004E4$PostfixBurstDelegate(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData);

			// Token: 0x020001B4 RID: 436
			internal static class RunWithoutJobSystem_000004E4$BurstDirectCall
			{
				// Token: 0x060005A1 RID: 1441 RVA: 0x00017071 File Offset: 0x00015271
				[BurstDiscard]
				private unsafe static void GetFunctionPointerDiscard(ref IntPtr A_0)
				{
					if (DestroyDismissedPopups.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_000004E4$BurstDirectCall.Pointer == 0)
					{
						DestroyDismissedPopups.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_000004E4$BurstDirectCall.Pointer = BurstCompiler.GetILPPMethodFunctionPointer2(DestroyDismissedPopups.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_000004E4$BurstDirectCall.DeferredCompilation, methodof(DestroyDismissedPopups.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem$BurstManaged(ArchetypeChunkIterator*, void*)).MethodHandle, typeof(DestroyDismissedPopups.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_000004E4$PostfixBurstDelegate).TypeHandle);
					}
					A_0 = DestroyDismissedPopups.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_000004E4$BurstDirectCall.Pointer;
				}

				// Token: 0x060005A2 RID: 1442 RVA: 0x000170A0 File Offset: 0x000152A0
				private static IntPtr GetFunctionPointer()
				{
					IntPtr intPtr = (IntPtr)0;
					DestroyDismissedPopups.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_000004E4$BurstDirectCall.GetFunctionPointerDiscard(ref intPtr);
					return intPtr;
				}

				// Token: 0x060005A3 RID: 1443 RVA: 0x000170B8 File Offset: 0x000152B8
				public unsafe static void Constructor()
				{
					DestroyDismissedPopups.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_000004E4$BurstDirectCall.DeferredCompilation = BurstCompiler.CompileILPPMethod2(methodof(DestroyDismissedPopups.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem(ArchetypeChunkIterator*, void*)).MethodHandle);
				}

				// Token: 0x060005A4 RID: 1444 RVA: 0x000034D0 File Offset: 0x000016D0
				public static void Initialize()
				{
				}

				// Token: 0x060005A5 RID: 1445 RVA: 0x000170C9 File Offset: 0x000152C9
				// Note: this type is marked as 'beforefieldinit'.
				static RunWithoutJobSystem_000004E4$BurstDirectCall()
				{
					DestroyDismissedPopups.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_000004E4$BurstDirectCall.Constructor();
				}

				// Token: 0x060005A6 RID: 1446 RVA: 0x000170D0 File Offset: 0x000152D0
				public unsafe static void Invoke(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
				{
					if (BurstCompiler.IsEnabled)
					{
						IntPtr functionPointer = DestroyDismissedPopups.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_000004E4$BurstDirectCall.GetFunctionPointer();
						if (functionPointer != 0)
						{
							calli(System.Void(Unity.Entities.ArchetypeChunkIterator*,System.Void*), archetypeChunkIterator, jobData, functionPointer);
							return;
						}
					}
					DestroyDismissedPopups.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem$BurstManaged(archetypeChunkIterator, jobData);
				}

				// Token: 0x040004C0 RID: 1216
				private static IntPtr Pointer;

				// Token: 0x040004C1 RID: 1217
				private static IntPtr DeferredCompilation;
			}
		}
	}
}
