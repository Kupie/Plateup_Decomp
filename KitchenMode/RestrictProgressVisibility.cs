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
	// Token: 0x0200027D RID: 637
	public class RestrictProgressVisibility : GameSystemBase
	{
		// Token: 0x060006EB RID: 1771 RVA: 0x0001CBAC File Offset: 0x0001ADAC
		protected override void OnUpdate()
		{
			RestrictProgressVisibility.<>c__DisplayClass0_0 CS$<>8__locals1 = default(RestrictProgressVisibility.<>c__DisplayClass0_0);
			CS$<>8__locals1.<>4__this = this;
			CS$<>8__locals1.ecb = base.GetCommandBuffer(ECB.End);
			ForEachLambdaJobDescription entities = base.Entities;
			RestrictProgressVisibility.<>c__DisplayClass_OnUpdate_LambdaJob0 <>c__DisplayClass_OnUpdate_LambdaJob = default(RestrictProgressVisibility.<>c__DisplayClass_OnUpdate_LambdaJob0);
			<>c__DisplayClass_OnUpdate_LambdaJob.ScheduleTimeInitialize(this, ref CS$<>8__locals1);
			base.CompleteDependency();
			EntityQuery entityQuery = this.<>OnUpdate_LambdaJob0_entityQuery;
			InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate jobChunkRunWithoutJobSystemDelegate = (JobsUtility.JobCompilerEnabled ? RestrictProgressVisibility.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldBurst : RestrictProgressVisibility.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst);
			this.<>OnUpdate_LambdaJob0_profilerMarker.Begin();
			try
			{
				InternalCompilerInterface.RunJobChunk<RestrictProgressVisibility.<>c__DisplayClass_OnUpdate_LambdaJob0>(ref <>c__DisplayClass_OnUpdate_LambdaJob, entityQuery, jobChunkRunWithoutJobSystemDelegate);
			}
			finally
			{
				this.<>OnUpdate_LambdaJob0_profilerMarker.End();
			}
			<>c__DisplayClass_OnUpdate_LambdaJob.WriteToDisplayClass(ref CS$<>8__locals1);
		}

		// Token: 0x060006ED RID: 1773 RVA: 0x0001CC78 File Offset: 0x0001AE78
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
			this.<>OnUpdate_LambdaJob0_entityQuery = RestrictProgressVisibility.<>GetEntityQuery_ForOnUpdate_LambdaJob0_From(this);
			RestrictProgressVisibility.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst = new InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate(RestrictProgressVisibility.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem);
			RestrictProgressVisibility.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldBurst = InternalCompilerInterface.BurstCompile(RestrictProgressVisibility.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst);
			this.<>OnUpdate_LambdaJob0_profilerMarker = new ProfilerMarker("OnUpdate_LambdaJob0");
		}

		// Token: 0x060006EE RID: 1774 RVA: 0x0001CCC8 File Offset: 0x0001AEC8
		public static EntityQuery <>GetEntityQuery_ForOnUpdate_LambdaJob0_From(ComponentSystemBase componentSystem)
		{
			EntityQueryDesc[] array = new EntityQueryDesc[1];
			EntityQueryDesc entityQueryDesc = new EntityQueryDesc();
			array[0] = entityQueryDesc;
			entityQueryDesc.All = new ComponentType[] { ComponentType.ReadOnly<CHeldBy>() };
			return componentSystem.GetEntityQuery(array);
		}

		// Token: 0x060006EF RID: 1775 RVA: 0x0001CD2B File Offset: 0x0001AF2B
		public static void Initialize$<>c__DisplayClass_OnUpdate_LambdaJob0_RunWithoutJobSystem_0000058F$BurstDirectCall()
		{
			RestrictProgressVisibility.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_0000058F$BurstDirectCall.Initialize();
		}

		// Token: 0x04000626 RID: 1574
		private EntityQuery <>OnUpdate_LambdaJob0_entityQuery;

		// Token: 0x04000627 RID: 1575
		private ProfilerMarker <>OnUpdate_LambdaJob0_profilerMarker;

		// Token: 0x0200027F RID: 639
		[DOTSCompilerGenerated]
		[BurstCompile]
		[NoAlias]
		private struct <>c__DisplayClass_OnUpdate_LambdaJob0 : IJobChunk
		{
			// Token: 0x060006F2 RID: 1778 RVA: 0x0001CD48 File Offset: 0x0001AF48
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			internal void OriginalLambdaBody(Entity e, in CHeldBy held_by)
			{
				Entity holder = held_by.Holder;
				if (!this._ComponentDataFromEntity_CRestrictProgressVisibility_0.HasComponent(holder))
				{
					if (this._ComponentDataFromEntity_CHideProgressIndicator_1.HasComponent(e))
					{
						this.ecb.RemoveComponent<CHideProgressIndicator>(e);
					}
					return;
				}
				CRestrictProgressVisibility crestrictProgressVisibility = this._ComponentDataFromEntity_CRestrictProgressVisibility_0[holder];
				bool flag = this._ComponentDataFromEntity_CHideProgressIndicator_1.HasComponent(e);
				bool flag2 = this._ComponentDataFromEntity_CObfuscateProgressIndicator_2.HasComponent(e);
				bool flag3 = !this._ComponentDataFromEntity_CIsInactive_3.HasComponent(holder);
				if (flag3 ? crestrictProgressVisibility.HideWhenActive : crestrictProgressVisibility.HideWhenInactive)
				{
					if (!flag)
					{
						this.ecb.AddComponent<CHideProgressIndicator>(e, default(CHideProgressIndicator));
					}
				}
				else if (flag)
				{
					this.ecb.RemoveComponent<CHideProgressIndicator>(e);
				}
				if (flag3 ? crestrictProgressVisibility.ObfuscateWhenActive : crestrictProgressVisibility.ObfuscateWhenInactive)
				{
					if (!flag2)
					{
						this.ecb.AddComponent<CObfuscateProgressIndicator>(e, default(CObfuscateProgressIndicator));
						return;
					}
				}
				else if (flag2)
				{
					this.ecb.RemoveComponent<CObfuscateProgressIndicator>(e);
				}
			}

			// Token: 0x060006F3 RID: 1779 RVA: 0x0001CE39 File Offset: 0x0001B039
			public void ReadFromDisplayClass(ref RestrictProgressVisibility.<>c__DisplayClass0_0 displayClass)
			{
				this.ecb = displayClass.ecb;
			}

			// Token: 0x060006F4 RID: 1780 RVA: 0x0001CE47 File Offset: 0x0001B047
			public void WriteToDisplayClass(ref RestrictProgressVisibility.<>c__DisplayClass0_0 displayClass)
			{
				displayClass.ecb = this.ecb;
			}

			// Token: 0x060006F5 RID: 1781 RVA: 0x0001CE58 File Offset: 0x0001B058
			public unsafe void Execute(ArchetypeChunk chunk, int chunkIndex, int firstEntityIndex)
			{
				RestrictProgressVisibility.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes = this._lambdaParameterValueProviders.PrepareToExecuteOnEntitiesInMethod(ref chunk, chunkIndex, firstEntityIndex);
				this._runtimes = &runtimes;
				this.IterateEntities(ref chunk, ref *this._runtimes);
			}

			// Token: 0x060006F6 RID: 1782 RVA: 0x0001CE9C File Offset: 0x0001B09C
			[MethodImpl(MethodImplOptions.NoInlining)]
			public unsafe void IterateEntities(ref ArchetypeChunk chunk, [NoAlias] ref RestrictProgressVisibility.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes)
			{
				int count = chunk.Count;
				for (int i = 0; i < count; i++)
				{
					this.OriginalLambdaBody(*runtimes.runtime_e.For(i), runtimes.runtime_held_by.For(i));
				}
			}

			// Token: 0x060006F7 RID: 1783 RVA: 0x0001CF00 File Offset: 0x0001B100
			public void ScheduleTimeInitialize(RestrictProgressVisibility componentSystem, ref RestrictProgressVisibility.<>c__DisplayClass0_0 displayClass)
			{
				this._lambdaParameterValueProviders.ScheduleTimeInitialize(componentSystem);
				this.ReadFromDisplayClass(ref displayClass);
				this._ComponentDataFromEntity_CRestrictProgressVisibility_0 = componentSystem.GetComponentDataFromEntity<CRestrictProgressVisibility>(true);
				this._ComponentDataFromEntity_CHideProgressIndicator_1 = componentSystem.GetComponentDataFromEntity<CHideProgressIndicator>(true);
				this._ComponentDataFromEntity_CObfuscateProgressIndicator_2 = componentSystem.GetComponentDataFromEntity<CObfuscateProgressIndicator>(true);
				this._ComponentDataFromEntity_CIsInactive_3 = componentSystem.GetComponentDataFromEntity<CIsInactive>(true);
			}

			// Token: 0x060006F8 RID: 1784 RVA: 0x0001CF57 File Offset: 0x0001B157
			[MonoPInvokeCallback(typeof(InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate))]
			[BurstCompile]
			public unsafe static void RunWithoutJobSystem(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
			{
				RestrictProgressVisibility.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_0000058F$BurstDirectCall.Invoke(archetypeChunkIterator, jobData);
			}

			// Token: 0x060006F9 RID: 1785 RVA: 0x0001CF60 File Offset: 0x0001B160
			[MonoPInvokeCallback(typeof(InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate))]
			[BurstCompile]
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			public unsafe static void RunWithoutJobSystem$BurstManaged(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
			{
				ref RestrictProgressVisibility.<>c__DisplayClass_OnUpdate_LambdaJob0 ptr = ref UnsafeUtility.AsRef<RestrictProgressVisibility.<>c__DisplayClass_OnUpdate_LambdaJob0>(jobData);
				(ref ptr).RunWithoutJobs(ref *archetypeChunkIterator);
			}

			// Token: 0x0400062A RID: 1578
			public EntityCommandBuffer ecb;

			// Token: 0x0400062B RID: 1579
			[ReadOnly]
			[NoAlias]
			private ComponentDataFromEntity<CRestrictProgressVisibility> _ComponentDataFromEntity_CRestrictProgressVisibility_0;

			// Token: 0x0400062C RID: 1580
			[NoAlias]
			[ReadOnly]
			private ComponentDataFromEntity<CHideProgressIndicator> _ComponentDataFromEntity_CHideProgressIndicator_1;

			// Token: 0x0400062D RID: 1581
			[NoAlias]
			[ReadOnly]
			private ComponentDataFromEntity<CObfuscateProgressIndicator> _ComponentDataFromEntity_CObfuscateProgressIndicator_2;

			// Token: 0x0400062E RID: 1582
			[ReadOnly]
			[NoAlias]
			private ComponentDataFromEntity<CIsInactive> _ComponentDataFromEntity_CIsInactive_3;

			// Token: 0x0400062F RID: 1583
			private RestrictProgressVisibility.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders _lambdaParameterValueProviders;

			// Token: 0x04000630 RID: 1584
			[NativeDisableUnsafePtrRestriction]
			private unsafe RestrictProgressVisibility.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes* _runtimes;

			// Token: 0x04000631 RID: 1585
			static InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst;

			// Token: 0x04000632 RID: 1586
			static InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldBurst;

			// Token: 0x02000280 RID: 640
			private struct LambdaParameterValueProviders
			{
				// Token: 0x060006FA RID: 1786 RVA: 0x0001CF81 File Offset: 0x0001B181
				public void ScheduleTimeInitialize(RestrictProgressVisibility componentSystem)
				{
					this.forParameter_e.ScheduleTimeInitialize(componentSystem, true);
					this.forParameter_held_by.ScheduleTimeInitialize(componentSystem, true);
				}

				// Token: 0x060006FB RID: 1787 RVA: 0x0001CFA0 File Offset: 0x0001B1A0
				public RestrictProgressVisibility.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes PrepareToExecuteOnEntitiesInMethod(ref ArchetypeChunk p0, int p1, int p2)
				{
					return new RestrictProgressVisibility.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes
					{
						runtime_e = this.forParameter_e.PrepareToExecuteOnEntitiesIn(ref p0),
						runtime_held_by = this.forParameter_held_by.PrepareToExecuteOnEntitiesIn(ref p0)
					};
				}

				// Token: 0x04000633 RID: 1587
				[ReadOnly]
				[NoAlias]
				private LambdaParameterValueProvider_Entity forParameter_e;

				// Token: 0x04000634 RID: 1588
				[ReadOnly]
				[NoAlias]
				private LambdaParameterValueProvider_IComponentData<CHeldBy> forParameter_held_by;

				// Token: 0x02000281 RID: 641
				[NoAlias]
				public struct Runtimes
				{
					// Token: 0x04000635 RID: 1589
					[NoAlias]
					public LambdaParameterValueProvider_Entity.Runtime runtime_e;

					// Token: 0x04000636 RID: 1590
					[NoAlias]
					public LambdaParameterValueProvider_IComponentData<CHeldBy>.Runtime runtime_held_by;
				}
			}

			// Token: 0x02000282 RID: 642
			// (Invoke) Token: 0x060006FD RID: 1789
			public unsafe delegate void RunWithoutJobSystem_0000058F$PostfixBurstDelegate(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData);

			// Token: 0x02000283 RID: 643
			internal static class RunWithoutJobSystem_0000058F$BurstDirectCall
			{
				// Token: 0x06000700 RID: 1792 RVA: 0x0001CFE5 File Offset: 0x0001B1E5
				[BurstDiscard]
				private unsafe static void GetFunctionPointerDiscard(ref IntPtr A_0)
				{
					if (RestrictProgressVisibility.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_0000058F$BurstDirectCall.Pointer == 0)
					{
						RestrictProgressVisibility.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_0000058F$BurstDirectCall.Pointer = BurstCompiler.GetILPPMethodFunctionPointer2(RestrictProgressVisibility.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_0000058F$BurstDirectCall.DeferredCompilation, methodof(RestrictProgressVisibility.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem$BurstManaged(ArchetypeChunkIterator*, void*)).MethodHandle, typeof(RestrictProgressVisibility.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_0000058F$PostfixBurstDelegate).TypeHandle);
					}
					A_0 = RestrictProgressVisibility.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_0000058F$BurstDirectCall.Pointer;
				}

				// Token: 0x06000701 RID: 1793 RVA: 0x0001D014 File Offset: 0x0001B214
				private static IntPtr GetFunctionPointer()
				{
					IntPtr intPtr = (IntPtr)0;
					RestrictProgressVisibility.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_0000058F$BurstDirectCall.GetFunctionPointerDiscard(ref intPtr);
					return intPtr;
				}

				// Token: 0x06000702 RID: 1794 RVA: 0x0001D02C File Offset: 0x0001B22C
				public unsafe static void Constructor()
				{
					RestrictProgressVisibility.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_0000058F$BurstDirectCall.DeferredCompilation = BurstCompiler.CompileILPPMethod2(methodof(RestrictProgressVisibility.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem(ArchetypeChunkIterator*, void*)).MethodHandle);
				}

				// Token: 0x06000703 RID: 1795 RVA: 0x0000224F File Offset: 0x0000044F
				public static void Initialize()
				{
				}

				// Token: 0x06000704 RID: 1796 RVA: 0x0001D03D File Offset: 0x0001B23D
				// Note: this type is marked as 'beforefieldinit'.
				static RunWithoutJobSystem_0000058F$BurstDirectCall()
				{
					RestrictProgressVisibility.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_0000058F$BurstDirectCall.Constructor();
				}

				// Token: 0x06000705 RID: 1797 RVA: 0x0001D044 File Offset: 0x0001B244
				public unsafe static void Invoke(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
				{
					if (BurstCompiler.IsEnabled)
					{
						IntPtr functionPointer = RestrictProgressVisibility.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_0000058F$BurstDirectCall.GetFunctionPointer();
						if (functionPointer != 0)
						{
							calli(System.Void(Unity.Entities.ArchetypeChunkIterator*,System.Void*), archetypeChunkIterator, jobData, functionPointer);
							return;
						}
					}
					RestrictProgressVisibility.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem$BurstManaged(archetypeChunkIterator, jobData);
				}

				// Token: 0x04000637 RID: 1591
				private static IntPtr Pointer;

				// Token: 0x04000638 RID: 1592
				private static IntPtr DeferredCompilation;
			}
		}
	}
}
