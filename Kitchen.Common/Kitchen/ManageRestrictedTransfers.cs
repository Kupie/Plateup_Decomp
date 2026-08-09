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
	// Token: 0x02000072 RID: 114
	public class ManageRestrictedTransfers : GenericSystemBase
	{
		// Token: 0x060000CE RID: 206 RVA: 0x00004D6C File Offset: 0x00002F6C
		protected override void OnUpdate()
		{
			ManageRestrictedTransfers.<>c__DisplayClass0_0 CS$<>8__locals1 = default(ManageRestrictedTransfers.<>c__DisplayClass0_0);
			CS$<>8__locals1.<>4__this = this;
			CS$<>8__locals1.ecb = base.GetCommandBuffer(ECB.End);
			ForEachLambdaJobDescription entities = base.Entities;
			ManageRestrictedTransfers.<>c__DisplayClass_OnUpdate_LambdaJob0 <>c__DisplayClass_OnUpdate_LambdaJob = default(ManageRestrictedTransfers.<>c__DisplayClass_OnUpdate_LambdaJob0);
			<>c__DisplayClass_OnUpdate_LambdaJob.ScheduleTimeInitialize(this, ref CS$<>8__locals1);
			base.CompleteDependency();
			EntityQuery entityQuery = this.<>OnUpdate_LambdaJob0_entityQuery;
			InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate jobChunkRunWithoutJobSystemDelegate = (JobsUtility.JobCompilerEnabled ? ManageRestrictedTransfers.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldBurst : ManageRestrictedTransfers.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst);
			this.<>OnUpdate_LambdaJob0_profilerMarker.Begin();
			try
			{
				InternalCompilerInterface.RunJobChunk<ManageRestrictedTransfers.<>c__DisplayClass_OnUpdate_LambdaJob0>(ref <>c__DisplayClass_OnUpdate_LambdaJob, entityQuery, jobChunkRunWithoutJobSystemDelegate);
			}
			finally
			{
				this.<>OnUpdate_LambdaJob0_profilerMarker.End();
			}
			<>c__DisplayClass_OnUpdate_LambdaJob.WriteToDisplayClass(ref CS$<>8__locals1);
		}

		// Token: 0x060000D0 RID: 208 RVA: 0x00004E38 File Offset: 0x00003038
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
			this.<>OnUpdate_LambdaJob0_entityQuery = ManageRestrictedTransfers.<>GetEntityQuery_ForOnUpdate_LambdaJob0_From(this);
			ManageRestrictedTransfers.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst = new InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate(ManageRestrictedTransfers.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem);
			ManageRestrictedTransfers.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldBurst = InternalCompilerInterface.BurstCompile(ManageRestrictedTransfers.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst);
			this.<>OnUpdate_LambdaJob0_profilerMarker = new ProfilerMarker("OnUpdate_LambdaJob0");
		}

		// Token: 0x060000D1 RID: 209 RVA: 0x00004E88 File Offset: 0x00003088
		public static EntityQuery <>GetEntityQuery_ForOnUpdate_LambdaJob0_From(ComponentSystemBase componentSystem)
		{
			EntityQueryDesc[] array = new EntityQueryDesc[1];
			EntityQueryDesc entityQueryDesc = new EntityQueryDesc();
			array[0] = entityQueryDesc;
			entityQueryDesc.All = new ComponentType[] { ComponentType.ReadOnly<CItemTransferRestrictions>() };
			return componentSystem.GetEntityQuery(array);
		}

		// Token: 0x060000D2 RID: 210 RVA: 0x00004EEB File Offset: 0x000030EB
		public static void Initialize$<>c__DisplayClass_OnUpdate_LambdaJob0_RunWithoutJobSystem_000000C2$BurstDirectCall()
		{
			ManageRestrictedTransfers.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_000000C2$BurstDirectCall.Initialize();
		}

		// Token: 0x040000BF RID: 191
		private EntityQuery <>OnUpdate_LambdaJob0_entityQuery;

		// Token: 0x040000C0 RID: 192
		private ProfilerMarker <>OnUpdate_LambdaJob0_profilerMarker;

		// Token: 0x02000074 RID: 116
		[BurstCompile]
		[DOTSCompilerGenerated]
		[NoAlias]
		private struct <>c__DisplayClass_OnUpdate_LambdaJob0 : IJobChunk
		{
			// Token: 0x060000D5 RID: 213 RVA: 0x00004F08 File Offset: 0x00003108
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			internal void OriginalLambdaBody(Entity e, in CItemTransferRestrictions restrictions)
			{
				bool flag = this._ComponentDataFromEntity_CPreventItemTransfer_0.HasComponent(e);
				if ((!this._ComponentDataFromEntity_CIsInactive_1.HasComponent(e)) ? (!restrictions.AllowWhenActive) : (!restrictions.AllowWhenInactive))
				{
					if (!flag)
					{
						this.ecb.AddComponent<CPreventItemTransfer>(e, default(CPreventItemTransfer));
						return;
					}
				}
				else if (flag)
				{
					this.ecb.RemoveComponent<CPreventItemTransfer>(e);
				}
			}

			// Token: 0x060000D6 RID: 214 RVA: 0x00004F73 File Offset: 0x00003173
			public void ReadFromDisplayClass(ref ManageRestrictedTransfers.<>c__DisplayClass0_0 displayClass)
			{
				this.ecb = displayClass.ecb;
			}

			// Token: 0x060000D7 RID: 215 RVA: 0x00004F81 File Offset: 0x00003181
			public void WriteToDisplayClass(ref ManageRestrictedTransfers.<>c__DisplayClass0_0 displayClass)
			{
				displayClass.ecb = this.ecb;
			}

			// Token: 0x060000D8 RID: 216 RVA: 0x00004F90 File Offset: 0x00003190
			public unsafe void Execute(ArchetypeChunk chunk, int chunkIndex, int firstEntityIndex)
			{
				ManageRestrictedTransfers.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes = this._lambdaParameterValueProviders.PrepareToExecuteOnEntitiesInMethod(ref chunk, chunkIndex, firstEntityIndex);
				this._runtimes = &runtimes;
				this.IterateEntities(ref chunk, ref *this._runtimes);
			}

			// Token: 0x060000D9 RID: 217 RVA: 0x00004FD4 File Offset: 0x000031D4
			[MethodImpl(MethodImplOptions.NoInlining)]
			public unsafe void IterateEntities(ref ArchetypeChunk chunk, [NoAlias] ref ManageRestrictedTransfers.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes)
			{
				int count = chunk.Count;
				for (int i = 0; i < count; i++)
				{
					this.OriginalLambdaBody(*runtimes.runtime_e.For(i), runtimes.runtime_restrictions.For(i));
				}
			}

			// Token: 0x060000DA RID: 218 RVA: 0x00005038 File Offset: 0x00003238
			public void ScheduleTimeInitialize(ManageRestrictedTransfers componentSystem, ref ManageRestrictedTransfers.<>c__DisplayClass0_0 displayClass)
			{
				this._lambdaParameterValueProviders.ScheduleTimeInitialize(componentSystem);
				this.ReadFromDisplayClass(ref displayClass);
				this._ComponentDataFromEntity_CPreventItemTransfer_0 = componentSystem.GetComponentDataFromEntity<CPreventItemTransfer>(true);
				this._ComponentDataFromEntity_CIsInactive_1 = componentSystem.GetComponentDataFromEntity<CIsInactive>(true);
			}

			// Token: 0x060000DB RID: 219 RVA: 0x0000506A File Offset: 0x0000326A
			[BurstCompile]
			[MonoPInvokeCallback(typeof(InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate))]
			public unsafe static void RunWithoutJobSystem(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
			{
				ManageRestrictedTransfers.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_000000C2$BurstDirectCall.Invoke(archetypeChunkIterator, jobData);
			}

			// Token: 0x060000DC RID: 220 RVA: 0x00005074 File Offset: 0x00003274
			[BurstCompile]
			[MonoPInvokeCallback(typeof(InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate))]
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			public unsafe static void RunWithoutJobSystem$BurstManaged(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
			{
				ref ManageRestrictedTransfers.<>c__DisplayClass_OnUpdate_LambdaJob0 ptr = ref UnsafeUtility.AsRef<ManageRestrictedTransfers.<>c__DisplayClass_OnUpdate_LambdaJob0>(jobData);
				(ref ptr).RunWithoutJobs(ref *archetypeChunkIterator);
			}

			// Token: 0x040000C3 RID: 195
			public EntityCommandBuffer ecb;

			// Token: 0x040000C4 RID: 196
			[ReadOnly]
			[NoAlias]
			private ComponentDataFromEntity<CPreventItemTransfer> _ComponentDataFromEntity_CPreventItemTransfer_0;

			// Token: 0x040000C5 RID: 197
			[NoAlias]
			[ReadOnly]
			private ComponentDataFromEntity<CIsInactive> _ComponentDataFromEntity_CIsInactive_1;

			// Token: 0x040000C6 RID: 198
			private ManageRestrictedTransfers.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders _lambdaParameterValueProviders;

			// Token: 0x040000C7 RID: 199
			[NativeDisableUnsafePtrRestriction]
			private unsafe ManageRestrictedTransfers.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes* _runtimes;

			// Token: 0x040000C8 RID: 200
			static InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst;

			// Token: 0x040000C9 RID: 201
			static InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldBurst;

			// Token: 0x02000075 RID: 117
			private struct LambdaParameterValueProviders
			{
				// Token: 0x060000DD RID: 221 RVA: 0x00005095 File Offset: 0x00003295
				public void ScheduleTimeInitialize(ManageRestrictedTransfers componentSystem)
				{
					this.forParameter_e.ScheduleTimeInitialize(componentSystem, true);
					this.forParameter_restrictions.ScheduleTimeInitialize(componentSystem, true);
				}

				// Token: 0x060000DE RID: 222 RVA: 0x000050B4 File Offset: 0x000032B4
				public ManageRestrictedTransfers.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes PrepareToExecuteOnEntitiesInMethod(ref ArchetypeChunk p0, int p1, int p2)
				{
					return new ManageRestrictedTransfers.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes
					{
						runtime_e = this.forParameter_e.PrepareToExecuteOnEntitiesIn(ref p0),
						runtime_restrictions = this.forParameter_restrictions.PrepareToExecuteOnEntitiesIn(ref p0)
					};
				}

				// Token: 0x040000CA RID: 202
				[NoAlias]
				[ReadOnly]
				private LambdaParameterValueProvider_Entity forParameter_e;

				// Token: 0x040000CB RID: 203
				[ReadOnly]
				[NoAlias]
				private LambdaParameterValueProvider_IComponentData<CItemTransferRestrictions> forParameter_restrictions;

				// Token: 0x02000076 RID: 118
				[NoAlias]
				public struct Runtimes
				{
					// Token: 0x040000CC RID: 204
					[NoAlias]
					public LambdaParameterValueProvider_Entity.Runtime runtime_e;

					// Token: 0x040000CD RID: 205
					[NoAlias]
					public LambdaParameterValueProvider_IComponentData<CItemTransferRestrictions>.Runtime runtime_restrictions;
				}
			}

			// Token: 0x02000077 RID: 119
			// (Invoke) Token: 0x060000E0 RID: 224
			public unsafe delegate void RunWithoutJobSystem_000000C2$PostfixBurstDelegate(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData);

			// Token: 0x02000078 RID: 120
			internal static class RunWithoutJobSystem_000000C2$BurstDirectCall
			{
				// Token: 0x060000E3 RID: 227 RVA: 0x000050F9 File Offset: 0x000032F9
				[BurstDiscard]
				private unsafe static void GetFunctionPointerDiscard(ref IntPtr A_0)
				{
					if (ManageRestrictedTransfers.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_000000C2$BurstDirectCall.Pointer == 0)
					{
						ManageRestrictedTransfers.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_000000C2$BurstDirectCall.Pointer = BurstCompiler.GetILPPMethodFunctionPointer2(ManageRestrictedTransfers.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_000000C2$BurstDirectCall.DeferredCompilation, methodof(ManageRestrictedTransfers.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem$BurstManaged(ArchetypeChunkIterator*, void*)).MethodHandle, typeof(ManageRestrictedTransfers.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_000000C2$PostfixBurstDelegate).TypeHandle);
					}
					A_0 = ManageRestrictedTransfers.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_000000C2$BurstDirectCall.Pointer;
				}

				// Token: 0x060000E4 RID: 228 RVA: 0x00005128 File Offset: 0x00003328
				private static IntPtr GetFunctionPointer()
				{
					IntPtr intPtr = (IntPtr)0;
					ManageRestrictedTransfers.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_000000C2$BurstDirectCall.GetFunctionPointerDiscard(ref intPtr);
					return intPtr;
				}

				// Token: 0x060000E5 RID: 229 RVA: 0x00005140 File Offset: 0x00003340
				public unsafe static void Constructor()
				{
					ManageRestrictedTransfers.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_000000C2$BurstDirectCall.DeferredCompilation = BurstCompiler.CompileILPPMethod2(methodof(ManageRestrictedTransfers.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem(ArchetypeChunkIterator*, void*)).MethodHandle);
				}

				// Token: 0x060000E6 RID: 230 RVA: 0x000034D0 File Offset: 0x000016D0
				public static void Initialize()
				{
				}

				// Token: 0x060000E7 RID: 231 RVA: 0x00005151 File Offset: 0x00003351
				// Note: this type is marked as 'beforefieldinit'.
				static RunWithoutJobSystem_000000C2$BurstDirectCall()
				{
					ManageRestrictedTransfers.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_000000C2$BurstDirectCall.Constructor();
				}

				// Token: 0x060000E8 RID: 232 RVA: 0x00005158 File Offset: 0x00003358
				public unsafe static void Invoke(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
				{
					if (BurstCompiler.IsEnabled)
					{
						IntPtr functionPointer = ManageRestrictedTransfers.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_000000C2$BurstDirectCall.GetFunctionPointer();
						if (functionPointer != 0)
						{
							calli(System.Void(Unity.Entities.ArchetypeChunkIterator*,System.Void*), archetypeChunkIterator, jobData, functionPointer);
							return;
						}
					}
					ManageRestrictedTransfers.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem$BurstManaged(archetypeChunkIterator, jobData);
				}

				// Token: 0x040000CE RID: 206
				private static IntPtr Pointer;

				// Token: 0x040000CF RID: 207
				private static IntPtr DeferredCompilation;
			}
		}
	}
}
