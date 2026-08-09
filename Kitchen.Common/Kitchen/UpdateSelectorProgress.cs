using System;
using System.Runtime.CompilerServices;
using Unity.Burst;
using Unity.Collections;
using Unity.Collections.LowLevel.Unsafe;
using Unity.Entities;
using Unity.Entities.CodeGeneratedJobForEach;
using Unity.Jobs.LowLevel.Unsafe;
using Unity.Mathematics;
using Unity.Profiling;

namespace Kitchen
{
	// Token: 0x020000F5 RID: 245
	public class UpdateSelectorProgress : GenericSystemBase
	{
		// Token: 0x060002BF RID: 703 RVA: 0x0000BDBC File Offset: 0x00009FBC
		protected override void Initialise()
		{
			base.Initialise();
			this.Players = base.GetEntityQuery(new ComponentType[]
			{
				typeof(CPlayer),
				typeof(CPosition),
				typeof(CItemHolder)
			});
		}

		// Token: 0x060002C0 RID: 704 RVA: 0x0000BE24 File Offset: 0x0000A024
		protected override void OnUpdate()
		{
			UpdateSelectorProgress.<>c__DisplayClass2_0 CS$<>8__locals1 = default(UpdateSelectorProgress.<>c__DisplayClass2_0);
			CS$<>8__locals1.<>4__this = this;
			CS$<>8__locals1.ecb = base.GetCommandBuffer(ECB.End);
			CS$<>8__locals1.player_positions = this.Players.ToComponentDataArray<CPosition>(Allocator.TempJob);
			CS$<>8__locals1.player_held = this.Players.ToComponentDataArray<CItemHolder>(Allocator.TempJob);
			CS$<>8__locals1.dt = base.Time.DeltaTime;
			ForEachLambdaJobDescription entities = base.Entities;
			UpdateSelectorProgress.<>c__DisplayClass_OnUpdate_LambdaJob0 <>c__DisplayClass_OnUpdate_LambdaJob = default(UpdateSelectorProgress.<>c__DisplayClass_OnUpdate_LambdaJob0);
			<>c__DisplayClass_OnUpdate_LambdaJob.ScheduleTimeInitialize(this, ref CS$<>8__locals1);
			base.CompleteDependency();
			EntityQuery entityQuery = this.<>OnUpdate_LambdaJob0_entityQuery;
			InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate jobChunkRunWithoutJobSystemDelegate = (JobsUtility.JobCompilerEnabled ? UpdateSelectorProgress.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldBurst : UpdateSelectorProgress.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst);
			this.<>OnUpdate_LambdaJob0_profilerMarker.Begin();
			try
			{
				InternalCompilerInterface.RunJobChunk<UpdateSelectorProgress.<>c__DisplayClass_OnUpdate_LambdaJob0>(ref <>c__DisplayClass_OnUpdate_LambdaJob, entityQuery, jobChunkRunWithoutJobSystemDelegate);
			}
			finally
			{
				this.<>OnUpdate_LambdaJob0_profilerMarker.End();
			}
			<>c__DisplayClass_OnUpdate_LambdaJob.WriteToDisplayClass(ref CS$<>8__locals1);
			CS$<>8__locals1.player_held.Dispose();
			CS$<>8__locals1.player_positions.Dispose();
		}

		// Token: 0x060002C2 RID: 706 RVA: 0x0000BF60 File Offset: 0x0000A160
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
			this.<>OnUpdate_LambdaJob0_entityQuery = UpdateSelectorProgress.<>GetEntityQuery_ForOnUpdate_LambdaJob0_From(this);
			UpdateSelectorProgress.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst = new InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate(UpdateSelectorProgress.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem);
			UpdateSelectorProgress.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldBurst = InternalCompilerInterface.BurstCompile(UpdateSelectorProgress.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst);
			this.<>OnUpdate_LambdaJob0_profilerMarker = new ProfilerMarker("OnUpdate_LambdaJob0");
		}

		// Token: 0x060002C3 RID: 707 RVA: 0x0000BFB0 File Offset: 0x0000A1B0
		public static EntityQuery <>GetEntityQuery_ForOnUpdate_LambdaJob0_From(ComponentSystemBase componentSystem)
		{
			EntityQueryDesc[] array = new EntityQueryDesc[1];
			EntityQueryDesc entityQueryDesc = new EntityQueryDesc();
			array[0] = entityQueryDesc;
			entityQueryDesc.All = new ComponentType[] { ComponentType.ReadWrite<CGroupSelector>() };
			entityQueryDesc.None = new ComponentType[] { ComponentType.ReadWrite<CSelectorActivated>() };
			return componentSystem.GetEntityQuery(array);
		}

		// Token: 0x060002C4 RID: 708 RVA: 0x0000C036 File Offset: 0x0000A236
		public static void Initialize$<>c__DisplayClass_OnUpdate_LambdaJob0_RunWithoutJobSystem_0000023C$BurstDirectCall()
		{
			UpdateSelectorProgress.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_0000023C$BurstDirectCall.Initialize();
		}

		// Token: 0x0400025B RID: 603
		private EntityQuery Players;

		// Token: 0x0400025C RID: 604
		private EntityQuery <>OnUpdate_LambdaJob0_entityQuery;

		// Token: 0x0400025D RID: 605
		private ProfilerMarker <>OnUpdate_LambdaJob0_profilerMarker;

		// Token: 0x020000F7 RID: 247
		[BurstCompile]
		[NoAlias]
		[DOTSCompilerGenerated]
		private struct <>c__DisplayClass_OnUpdate_LambdaJob0 : IJobChunk
		{
			// Token: 0x060002C7 RID: 711 RVA: 0x0000C054 File Offset: 0x0000A254
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			internal void OriginalLambdaBody(Entity e, ref CGroupSelector selector)
			{
				bool flag = this._ComponentDataFromEntity_CSelectorEnabled_0.HasComponent(e);
				bool flag2 = this.player_positions.Length > 0;
				for (int i = 0; i < this.player_positions.Length; i++)
				{
					if (!selector.Bounds.Contains(this.player_positions[i]) || this.player_held[i].HeldItem != default(Entity))
					{
						flag2 = false;
						break;
					}
				}
				if (flag2 && flag)
				{
					selector.Progress += this.dt * 0.5f;
				}
				else
				{
					selector.Progress -= this.dt * 3f;
				}
				if (selector.Progress >= 1f && flag)
				{
					this.ecb.AddComponent<CSelectorActivated>(e);
					selector.Progress = 1f;
					return;
				}
				selector.Progress = math.max(selector.Progress, 0f);
				selector.Progress = math.min(selector.Progress, 1f);
			}

			// Token: 0x060002C8 RID: 712 RVA: 0x0000C162 File Offset: 0x0000A362
			public void ReadFromDisplayClass(ref UpdateSelectorProgress.<>c__DisplayClass2_0 displayClass)
			{
				this.player_positions = displayClass.player_positions;
				this.player_held = displayClass.player_held;
				this.dt = displayClass.dt;
				this.ecb = displayClass.ecb;
			}

			// Token: 0x060002C9 RID: 713 RVA: 0x0000C194 File Offset: 0x0000A394
			public void WriteToDisplayClass(ref UpdateSelectorProgress.<>c__DisplayClass2_0 displayClass)
			{
				displayClass.player_positions = this.player_positions;
				displayClass.player_held = this.player_held;
				displayClass.dt = this.dt;
				displayClass.ecb = this.ecb;
			}

			// Token: 0x060002CA RID: 714 RVA: 0x0000C1C8 File Offset: 0x0000A3C8
			public unsafe void Execute(ArchetypeChunk chunk, int chunkIndex, int firstEntityIndex)
			{
				UpdateSelectorProgress.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes = this._lambdaParameterValueProviders.PrepareToExecuteOnEntitiesInMethod(ref chunk, chunkIndex, firstEntityIndex);
				this._runtimes = &runtimes;
				this.IterateEntities(ref chunk, ref *this._runtimes);
			}

			// Token: 0x060002CB RID: 715 RVA: 0x0000C20C File Offset: 0x0000A40C
			[MethodImpl(MethodImplOptions.NoInlining)]
			public unsafe void IterateEntities(ref ArchetypeChunk chunk, [NoAlias] ref UpdateSelectorProgress.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes)
			{
				int count = chunk.Count;
				for (int i = 0; i < count; i++)
				{
					this.OriginalLambdaBody(*runtimes.runtime_e.For(i), runtimes.runtime_selector.For(i));
				}
			}

			// Token: 0x060002CC RID: 716 RVA: 0x0000C270 File Offset: 0x0000A470
			public void ScheduleTimeInitialize(UpdateSelectorProgress componentSystem, ref UpdateSelectorProgress.<>c__DisplayClass2_0 displayClass)
			{
				this._lambdaParameterValueProviders.ScheduleTimeInitialize(componentSystem);
				this.ReadFromDisplayClass(ref displayClass);
				this._ComponentDataFromEntity_CSelectorEnabled_0 = componentSystem.GetComponentDataFromEntity<CSelectorEnabled>(true);
			}

			// Token: 0x060002CD RID: 717 RVA: 0x0000C295 File Offset: 0x0000A495
			[BurstCompile]
			[MonoPInvokeCallback(typeof(InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate))]
			public unsafe static void RunWithoutJobSystem(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
			{
				UpdateSelectorProgress.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_0000023C$BurstDirectCall.Invoke(archetypeChunkIterator, jobData);
			}

			// Token: 0x060002CE RID: 718 RVA: 0x0000C2A0 File Offset: 0x0000A4A0
			[BurstCompile]
			[MonoPInvokeCallback(typeof(InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate))]
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			public unsafe static void RunWithoutJobSystem$BurstManaged(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
			{
				ref UpdateSelectorProgress.<>c__DisplayClass_OnUpdate_LambdaJob0 ptr = ref UnsafeUtility.AsRef<UpdateSelectorProgress.<>c__DisplayClass_OnUpdate_LambdaJob0>(jobData);
				(ref ptr).RunWithoutJobs(ref *archetypeChunkIterator);
			}

			// Token: 0x04000263 RID: 611
			public NativeArray<CPosition> player_positions;

			// Token: 0x04000264 RID: 612
			public NativeArray<CItemHolder> player_held;

			// Token: 0x04000265 RID: 613
			public float dt;

			// Token: 0x04000266 RID: 614
			public EntityCommandBuffer ecb;

			// Token: 0x04000267 RID: 615
			[NoAlias]
			[ReadOnly]
			private ComponentDataFromEntity<CSelectorEnabled> _ComponentDataFromEntity_CSelectorEnabled_0;

			// Token: 0x04000268 RID: 616
			private UpdateSelectorProgress.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders _lambdaParameterValueProviders;

			// Token: 0x04000269 RID: 617
			[NativeDisableUnsafePtrRestriction]
			private unsafe UpdateSelectorProgress.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes* _runtimes;

			// Token: 0x0400026A RID: 618
			static InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst;

			// Token: 0x0400026B RID: 619
			static InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldBurst;

			// Token: 0x020000F8 RID: 248
			private struct LambdaParameterValueProviders
			{
				// Token: 0x060002CF RID: 719 RVA: 0x0000C2C1 File Offset: 0x0000A4C1
				public void ScheduleTimeInitialize(UpdateSelectorProgress componentSystem)
				{
					this.forParameter_e.ScheduleTimeInitialize(componentSystem, true);
					this.forParameter_selector.ScheduleTimeInitialize(componentSystem, false);
				}

				// Token: 0x060002D0 RID: 720 RVA: 0x0000C2E0 File Offset: 0x0000A4E0
				public UpdateSelectorProgress.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes PrepareToExecuteOnEntitiesInMethod(ref ArchetypeChunk p0, int p1, int p2)
				{
					return new UpdateSelectorProgress.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes
					{
						runtime_e = this.forParameter_e.PrepareToExecuteOnEntitiesIn(ref p0),
						runtime_selector = this.forParameter_selector.PrepareToExecuteOnEntitiesIn(ref p0)
					};
				}

				// Token: 0x0400026C RID: 620
				[NoAlias]
				[ReadOnly]
				private LambdaParameterValueProvider_Entity forParameter_e;

				// Token: 0x0400026D RID: 621
				[NoAlias]
				private LambdaParameterValueProvider_IComponentData<CGroupSelector> forParameter_selector;

				// Token: 0x020000F9 RID: 249
				[NoAlias]
				public struct Runtimes
				{
					// Token: 0x0400026E RID: 622
					[NoAlias]
					public LambdaParameterValueProvider_Entity.Runtime runtime_e;

					// Token: 0x0400026F RID: 623
					[NoAlias]
					public LambdaParameterValueProvider_IComponentData<CGroupSelector>.Runtime runtime_selector;
				}
			}

			// Token: 0x020000FA RID: 250
			// (Invoke) Token: 0x060002D2 RID: 722
			public unsafe delegate void RunWithoutJobSystem_0000023C$PostfixBurstDelegate(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData);

			// Token: 0x020000FB RID: 251
			internal static class RunWithoutJobSystem_0000023C$BurstDirectCall
			{
				// Token: 0x060002D5 RID: 725 RVA: 0x0000C325 File Offset: 0x0000A525
				[BurstDiscard]
				private unsafe static void GetFunctionPointerDiscard(ref IntPtr A_0)
				{
					if (UpdateSelectorProgress.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_0000023C$BurstDirectCall.Pointer == 0)
					{
						UpdateSelectorProgress.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_0000023C$BurstDirectCall.Pointer = BurstCompiler.GetILPPMethodFunctionPointer2(UpdateSelectorProgress.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_0000023C$BurstDirectCall.DeferredCompilation, methodof(UpdateSelectorProgress.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem$BurstManaged(ArchetypeChunkIterator*, void*)).MethodHandle, typeof(UpdateSelectorProgress.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_0000023C$PostfixBurstDelegate).TypeHandle);
					}
					A_0 = UpdateSelectorProgress.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_0000023C$BurstDirectCall.Pointer;
				}

				// Token: 0x060002D6 RID: 726 RVA: 0x0000C354 File Offset: 0x0000A554
				private static IntPtr GetFunctionPointer()
				{
					IntPtr intPtr = (IntPtr)0;
					UpdateSelectorProgress.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_0000023C$BurstDirectCall.GetFunctionPointerDiscard(ref intPtr);
					return intPtr;
				}

				// Token: 0x060002D7 RID: 727 RVA: 0x0000C36C File Offset: 0x0000A56C
				public unsafe static void Constructor()
				{
					UpdateSelectorProgress.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_0000023C$BurstDirectCall.DeferredCompilation = BurstCompiler.CompileILPPMethod2(methodof(UpdateSelectorProgress.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem(ArchetypeChunkIterator*, void*)).MethodHandle);
				}

				// Token: 0x060002D8 RID: 728 RVA: 0x000034D0 File Offset: 0x000016D0
				public static void Initialize()
				{
				}

				// Token: 0x060002D9 RID: 729 RVA: 0x0000C37D File Offset: 0x0000A57D
				// Note: this type is marked as 'beforefieldinit'.
				static RunWithoutJobSystem_0000023C$BurstDirectCall()
				{
					UpdateSelectorProgress.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_0000023C$BurstDirectCall.Constructor();
				}

				// Token: 0x060002DA RID: 730 RVA: 0x0000C384 File Offset: 0x0000A584
				public unsafe static void Invoke(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
				{
					if (BurstCompiler.IsEnabled)
					{
						IntPtr functionPointer = UpdateSelectorProgress.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_0000023C$BurstDirectCall.GetFunctionPointer();
						if (functionPointer != 0)
						{
							calli(System.Void(Unity.Entities.ArchetypeChunkIterator*,System.Void*), archetypeChunkIterator, jobData, functionPointer);
							return;
						}
					}
					UpdateSelectorProgress.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem$BurstManaged(archetypeChunkIterator, jobData);
				}

				// Token: 0x04000270 RID: 624
				private static IntPtr Pointer;

				// Token: 0x04000271 RID: 625
				private static IntPtr DeferredCompilation;
			}
		}
	}
}
