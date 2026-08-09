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
	// Token: 0x02000170 RID: 368
	public class ManageContractInfoPanels : GameSystemBase
	{
		// Token: 0x06000423 RID: 1059 RVA: 0x00018094 File Offset: 0x00016294
		protected override void OnUpdate()
		{
			ManageContractInfoPanels.<>c__DisplayClass0_0 CS$<>8__locals1 = default(ManageContractInfoPanels.<>c__DisplayClass0_0);
			CS$<>8__locals1.<>4__this = this;
			CS$<>8__locals1.ecb = base.GetCommandBuffer(ECB.End);
			ForEachLambdaJobDescription entities = base.Entities;
			ManageContractInfoPanels.<>c__DisplayClass_OnUpdate_LambdaJob0 <>c__DisplayClass_OnUpdate_LambdaJob = default(ManageContractInfoPanels.<>c__DisplayClass_OnUpdate_LambdaJob0);
			<>c__DisplayClass_OnUpdate_LambdaJob.ScheduleTimeInitialize(this, ref CS$<>8__locals1);
			base.CompleteDependency();
			EntityQuery entityQuery = this.<>OnUpdate_LambdaJob0_entityQuery;
			InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate jobChunkRunWithoutJobSystemDelegate = (JobsUtility.JobCompilerEnabled ? ManageContractInfoPanels.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldBurst : ManageContractInfoPanels.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst);
			this.<>OnUpdate_LambdaJob0_profilerMarker.Begin();
			try
			{
				InternalCompilerInterface.RunJobChunk<ManageContractInfoPanels.<>c__DisplayClass_OnUpdate_LambdaJob0>(ref <>c__DisplayClass_OnUpdate_LambdaJob, entityQuery, jobChunkRunWithoutJobSystemDelegate);
			}
			finally
			{
				this.<>OnUpdate_LambdaJob0_profilerMarker.End();
			}
			<>c__DisplayClass_OnUpdate_LambdaJob.WriteToDisplayClass(ref CS$<>8__locals1);
			ForEachLambdaJobDescription entities2 = base.Entities;
			ManageContractInfoPanels.<>c__DisplayClass_OnUpdate_LambdaJob1 <>c__DisplayClass_OnUpdate_LambdaJob2 = default(ManageContractInfoPanels.<>c__DisplayClass_OnUpdate_LambdaJob1);
			<>c__DisplayClass_OnUpdate_LambdaJob2.ScheduleTimeInitialize(this, ref CS$<>8__locals1);
			base.CompleteDependency();
			EntityQuery entityQuery2 = this.<>OnUpdate_LambdaJob1_entityQuery;
			InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate jobChunkRunWithoutJobSystemDelegate2 = (JobsUtility.JobCompilerEnabled ? ManageContractInfoPanels.<>c__DisplayClass_OnUpdate_LambdaJob1.s_RunWithoutJobSystemDelegateFieldBurst : ManageContractInfoPanels.<>c__DisplayClass_OnUpdate_LambdaJob1.s_RunWithoutJobSystemDelegateFieldNoBurst);
			this.<>OnUpdate_LambdaJob1_profilerMarker.Begin();
			try
			{
				InternalCompilerInterface.RunJobChunk<ManageContractInfoPanels.<>c__DisplayClass_OnUpdate_LambdaJob1>(ref <>c__DisplayClass_OnUpdate_LambdaJob2, entityQuery2, jobChunkRunWithoutJobSystemDelegate2);
			}
			finally
			{
				this.<>OnUpdate_LambdaJob1_profilerMarker.End();
			}
			<>c__DisplayClass_OnUpdate_LambdaJob2.WriteToDisplayClass(ref CS$<>8__locals1);
		}

		// Token: 0x06000425 RID: 1061 RVA: 0x000181FC File Offset: 0x000163FC
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
			this.<>OnUpdate_LambdaJob0_entityQuery = ManageContractInfoPanels.<>GetEntityQuery_ForOnUpdate_LambdaJob0_From(this);
			ManageContractInfoPanels.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst = new InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate(ManageContractInfoPanels.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem);
			ManageContractInfoPanels.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldBurst = InternalCompilerInterface.BurstCompile(ManageContractInfoPanels.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst);
			this.<>OnUpdate_LambdaJob0_profilerMarker = new ProfilerMarker("OnUpdate_LambdaJob0");
			this.<>OnUpdate_LambdaJob1_entityQuery = ManageContractInfoPanels.<>GetEntityQuery_ForOnUpdate_LambdaJob1_From(this);
			ManageContractInfoPanels.<>c__DisplayClass_OnUpdate_LambdaJob1.s_RunWithoutJobSystemDelegateFieldNoBurst = new InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate(ManageContractInfoPanels.<>c__DisplayClass_OnUpdate_LambdaJob1.RunWithoutJobSystem);
			ManageContractInfoPanels.<>c__DisplayClass_OnUpdate_LambdaJob1.s_RunWithoutJobSystemDelegateFieldBurst = InternalCompilerInterface.BurstCompile(ManageContractInfoPanels.<>c__DisplayClass_OnUpdate_LambdaJob1.s_RunWithoutJobSystemDelegateFieldNoBurst);
			this.<>OnUpdate_LambdaJob1_profilerMarker = new ProfilerMarker("OnUpdate_LambdaJob1");
		}

		// Token: 0x06000426 RID: 1062 RVA: 0x00018288 File Offset: 0x00016488
		public static EntityQuery <>GetEntityQuery_ForOnUpdate_LambdaJob0_From(ComponentSystemBase componentSystem)
		{
			EntityQueryDesc[] array = new EntityQueryDesc[1];
			EntityQueryDesc entityQueryDesc = new EntityQueryDesc();
			array[0] = entityQueryDesc;
			entityQueryDesc.All = new ComponentType[]
			{
				ComponentType.ReadOnly<CContractChoice>(),
				ComponentType.ReadOnly<CHeldBy>()
			};
			entityQueryDesc.None = new ComponentType[] { ComponentType.ReadWrite<CHasAssociatedBubble>() };
			return componentSystem.GetEntityQuery(array);
		}

		// Token: 0x06000427 RID: 1063 RVA: 0x00018320 File Offset: 0x00016520
		public static EntityQuery <>GetEntityQuery_ForOnUpdate_LambdaJob1_From(ComponentSystemBase componentSystem)
		{
			EntityQueryDesc[] array = new EntityQueryDesc[1];
			EntityQueryDesc entityQueryDesc = new EntityQueryDesc();
			array[0] = entityQueryDesc;
			entityQueryDesc.All = new ComponentType[]
			{
				ComponentType.ReadOnly<CInterfaceOf>(),
				ComponentType.ReadOnly<CContractBubble>()
			};
			return componentSystem.GetEntityQuery(array);
		}

		// Token: 0x06000428 RID: 1064 RVA: 0x00018393 File Offset: 0x00016593
		public static void Initialize$<>c__DisplayClass_OnUpdate_LambdaJob0_RunWithoutJobSystem_000003F5$BurstDirectCall()
		{
			ManageContractInfoPanels.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_000003F5$BurstDirectCall.Initialize();
		}

		// Token: 0x06000429 RID: 1065 RVA: 0x0001839A File Offset: 0x0001659A
		public static void Initialize$<>c__DisplayClass_OnUpdate_LambdaJob1_RunWithoutJobSystem_000003FE$BurstDirectCall()
		{
			ManageContractInfoPanels.<>c__DisplayClass_OnUpdate_LambdaJob1.RunWithoutJobSystem_000003FE$BurstDirectCall.Initialize();
		}

		// Token: 0x04000404 RID: 1028
		private EntityQuery <>OnUpdate_LambdaJob0_entityQuery;

		// Token: 0x04000405 RID: 1029
		private ProfilerMarker <>OnUpdate_LambdaJob0_profilerMarker;

		// Token: 0x04000406 RID: 1030
		private EntityQuery <>OnUpdate_LambdaJob1_entityQuery;

		// Token: 0x04000407 RID: 1031
		private ProfilerMarker <>OnUpdate_LambdaJob1_profilerMarker;

		// Token: 0x02000172 RID: 370
		[NoAlias]
		[BurstCompile]
		[DOTSCompilerGenerated]
		private struct <>c__DisplayClass_OnUpdate_LambdaJob0 : IJobChunk
		{
			// Token: 0x0600042D RID: 1069 RVA: 0x000183CC File Offset: 0x000165CC
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			internal void OriginalLambdaBody(Entity e, in CContractChoice bp, in CHeldBy holder)
			{
				if (!this._ComponentDataFromEntity_CBeingLookedAt_0.HasComponent(holder) || !this._ComponentDataFromEntity_CPosition_1.HasComponent(holder) || this._ComponentDataFromEntity_CStoredBy_2.HasComponent(holder))
				{
					return;
				}
				CPosition cposition = this._ComponentDataFromEntity_CPosition_1[holder];
				Entity entity = this.ecb.CreateEntity();
				this.ecb.AddComponent<CRequiresView>(entity, new CRequiresView
				{
					Type = ViewType.ContractInfo,
					ViewMode = ViewMode.WorldToScreen
				});
				this.ecb.AddComponent<CInterfaceOf>(entity, new CInterfaceOf
				{
					Entity = e
				});
				this.ecb.AddComponent<CContractBubble>(entity, new CContractBubble
				{
					Contract = bp.Contract
				});
				this.ecb.AddComponent<CPosition>(entity, new CPosition(cposition));
				this.ecb.AddComponent<CHasAssociatedBubble>(e, entity);
			}

			// Token: 0x0600042E RID: 1070 RVA: 0x000184D8 File Offset: 0x000166D8
			public void ReadFromDisplayClass(ref ManageContractInfoPanels.<>c__DisplayClass0_0 displayClass)
			{
				this.ecb = displayClass.ecb;
			}

			// Token: 0x0600042F RID: 1071 RVA: 0x000184E6 File Offset: 0x000166E6
			public void WriteToDisplayClass(ref ManageContractInfoPanels.<>c__DisplayClass0_0 displayClass)
			{
				displayClass.ecb = this.ecb;
			}

			// Token: 0x06000430 RID: 1072 RVA: 0x000184F4 File Offset: 0x000166F4
			public unsafe void Execute(ArchetypeChunk chunk, int chunkIndex, int firstEntityIndex)
			{
				ManageContractInfoPanels.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes = this._lambdaParameterValueProviders.PrepareToExecuteOnEntitiesInMethod(ref chunk, chunkIndex, firstEntityIndex);
				this._runtimes = &runtimes;
				this.IterateEntities(ref chunk, ref *this._runtimes);
			}

			// Token: 0x06000431 RID: 1073 RVA: 0x00018538 File Offset: 0x00016738
			[MethodImpl(MethodImplOptions.NoInlining)]
			public unsafe void IterateEntities(ref ArchetypeChunk chunk, [NoAlias] ref ManageContractInfoPanels.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes)
			{
				int count = chunk.Count;
				for (int i = 0; i < count; i++)
				{
					this.OriginalLambdaBody(*runtimes.runtime_e.For(i), runtimes.runtime_bp.For(i), runtimes.runtime_holder.For(i));
				}
			}

			// Token: 0x06000432 RID: 1074 RVA: 0x000185AB File Offset: 0x000167AB
			public void ScheduleTimeInitialize(ManageContractInfoPanels componentSystem, ref ManageContractInfoPanels.<>c__DisplayClass0_0 displayClass)
			{
				this._lambdaParameterValueProviders.ScheduleTimeInitialize(componentSystem);
				this.ReadFromDisplayClass(ref displayClass);
				this._ComponentDataFromEntity_CBeingLookedAt_0 = componentSystem.GetComponentDataFromEntity<CBeingLookedAt>(true);
				this._ComponentDataFromEntity_CPosition_1 = componentSystem.GetComponentDataFromEntity<CPosition>(true);
				this._ComponentDataFromEntity_CStoredBy_2 = componentSystem.GetComponentDataFromEntity<CStoredBy>(true);
			}

			// Token: 0x06000433 RID: 1075 RVA: 0x000185EA File Offset: 0x000167EA
			[BurstCompile]
			[MonoPInvokeCallback(typeof(InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate))]
			public unsafe static void RunWithoutJobSystem(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
			{
				ManageContractInfoPanels.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_000003F5$BurstDirectCall.Invoke(archetypeChunkIterator, jobData);
			}

			// Token: 0x06000434 RID: 1076 RVA: 0x000185F4 File Offset: 0x000167F4
			[BurstCompile]
			[MonoPInvokeCallback(typeof(InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate))]
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			public unsafe static void RunWithoutJobSystem$BurstManaged(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
			{
				ref ManageContractInfoPanels.<>c__DisplayClass_OnUpdate_LambdaJob0 ptr = ref UnsafeUtility.AsRef<ManageContractInfoPanels.<>c__DisplayClass_OnUpdate_LambdaJob0>(jobData);
				(ref ptr).RunWithoutJobs(ref *archetypeChunkIterator);
			}

			// Token: 0x0400040A RID: 1034
			public EntityCommandBuffer ecb;

			// Token: 0x0400040B RID: 1035
			[NoAlias]
			[ReadOnly]
			private ComponentDataFromEntity<CBeingLookedAt> _ComponentDataFromEntity_CBeingLookedAt_0;

			// Token: 0x0400040C RID: 1036
			[ReadOnly]
			[NoAlias]
			private ComponentDataFromEntity<CPosition> _ComponentDataFromEntity_CPosition_1;

			// Token: 0x0400040D RID: 1037
			[ReadOnly]
			[NoAlias]
			private ComponentDataFromEntity<CStoredBy> _ComponentDataFromEntity_CStoredBy_2;

			// Token: 0x0400040E RID: 1038
			private ManageContractInfoPanels.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders _lambdaParameterValueProviders;

			// Token: 0x0400040F RID: 1039
			[NativeDisableUnsafePtrRestriction]
			private unsafe ManageContractInfoPanels.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes* _runtimes;

			// Token: 0x04000410 RID: 1040
			static InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst;

			// Token: 0x04000411 RID: 1041
			static InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldBurst;

			// Token: 0x02000173 RID: 371
			private struct LambdaParameterValueProviders
			{
				// Token: 0x06000435 RID: 1077 RVA: 0x00018615 File Offset: 0x00016815
				public void ScheduleTimeInitialize(ManageContractInfoPanels componentSystem)
				{
					this.forParameter_e.ScheduleTimeInitialize(componentSystem, true);
					this.forParameter_bp.ScheduleTimeInitialize(componentSystem, true);
					this.forParameter_holder.ScheduleTimeInitialize(componentSystem, true);
				}

				// Token: 0x06000436 RID: 1078 RVA: 0x00018640 File Offset: 0x00016840
				public ManageContractInfoPanels.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes PrepareToExecuteOnEntitiesInMethod(ref ArchetypeChunk p0, int p1, int p2)
				{
					return new ManageContractInfoPanels.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes
					{
						runtime_e = this.forParameter_e.PrepareToExecuteOnEntitiesIn(ref p0),
						runtime_bp = this.forParameter_bp.PrepareToExecuteOnEntitiesIn(ref p0),
						runtime_holder = this.forParameter_holder.PrepareToExecuteOnEntitiesIn(ref p0)
					};
				}

				// Token: 0x04000412 RID: 1042
				[NoAlias]
				[ReadOnly]
				private LambdaParameterValueProvider_Entity forParameter_e;

				// Token: 0x04000413 RID: 1043
				[NoAlias]
				[ReadOnly]
				private LambdaParameterValueProvider_IComponentData<CContractChoice> forParameter_bp;

				// Token: 0x04000414 RID: 1044
				[ReadOnly]
				[NoAlias]
				private LambdaParameterValueProvider_IComponentData<CHeldBy> forParameter_holder;

				// Token: 0x02000174 RID: 372
				[NoAlias]
				public struct Runtimes
				{
					// Token: 0x04000415 RID: 1045
					[NoAlias]
					public LambdaParameterValueProvider_Entity.Runtime runtime_e;

					// Token: 0x04000416 RID: 1046
					[NoAlias]
					public LambdaParameterValueProvider_IComponentData<CContractChoice>.Runtime runtime_bp;

					// Token: 0x04000417 RID: 1047
					[NoAlias]
					public LambdaParameterValueProvider_IComponentData<CHeldBy>.Runtime runtime_holder;
				}
			}

			// Token: 0x02000175 RID: 373
			// (Invoke) Token: 0x06000438 RID: 1080
			public unsafe delegate void RunWithoutJobSystem_000003F5$PostfixBurstDelegate(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData);

			// Token: 0x02000176 RID: 374
			internal static class RunWithoutJobSystem_000003F5$BurstDirectCall
			{
				// Token: 0x0600043B RID: 1083 RVA: 0x0001869A File Offset: 0x0001689A
				[BurstDiscard]
				private unsafe static void GetFunctionPointerDiscard(ref IntPtr A_0)
				{
					if (ManageContractInfoPanels.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_000003F5$BurstDirectCall.Pointer == 0)
					{
						ManageContractInfoPanels.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_000003F5$BurstDirectCall.Pointer = BurstCompiler.GetILPPMethodFunctionPointer2(ManageContractInfoPanels.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_000003F5$BurstDirectCall.DeferredCompilation, methodof(ManageContractInfoPanels.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem$BurstManaged(ArchetypeChunkIterator*, void*)).MethodHandle, typeof(ManageContractInfoPanels.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_000003F5$PostfixBurstDelegate).TypeHandle);
					}
					A_0 = ManageContractInfoPanels.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_000003F5$BurstDirectCall.Pointer;
				}

				// Token: 0x0600043C RID: 1084 RVA: 0x000186C8 File Offset: 0x000168C8
				private static IntPtr GetFunctionPointer()
				{
					IntPtr intPtr = (IntPtr)0;
					ManageContractInfoPanels.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_000003F5$BurstDirectCall.GetFunctionPointerDiscard(ref intPtr);
					return intPtr;
				}

				// Token: 0x0600043D RID: 1085 RVA: 0x000186E0 File Offset: 0x000168E0
				public unsafe static void Constructor()
				{
					ManageContractInfoPanels.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_000003F5$BurstDirectCall.DeferredCompilation = BurstCompiler.CompileILPPMethod2(methodof(ManageContractInfoPanels.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem(ArchetypeChunkIterator*, void*)).MethodHandle);
				}

				// Token: 0x0600043E RID: 1086 RVA: 0x00002B13 File Offset: 0x00000D13
				public static void Initialize()
				{
				}

				// Token: 0x0600043F RID: 1087 RVA: 0x000186F1 File Offset: 0x000168F1
				// Note: this type is marked as 'beforefieldinit'.
				static RunWithoutJobSystem_000003F5$BurstDirectCall()
				{
					ManageContractInfoPanels.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_000003F5$BurstDirectCall.Constructor();
				}

				// Token: 0x06000440 RID: 1088 RVA: 0x000186F8 File Offset: 0x000168F8
				public unsafe static void Invoke(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
				{
					if (BurstCompiler.IsEnabled)
					{
						IntPtr functionPointer = ManageContractInfoPanels.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_000003F5$BurstDirectCall.GetFunctionPointer();
						if (functionPointer != 0)
						{
							calli(System.Void(Unity.Entities.ArchetypeChunkIterator*,System.Void*), archetypeChunkIterator, jobData, functionPointer);
							return;
						}
					}
					ManageContractInfoPanels.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem$BurstManaged(archetypeChunkIterator, jobData);
				}

				// Token: 0x04000418 RID: 1048
				private static IntPtr Pointer;

				// Token: 0x04000419 RID: 1049
				private static IntPtr DeferredCompilation;
			}
		}

		// Token: 0x02000177 RID: 375
		[BurstCompile]
		[NoAlias]
		[DOTSCompilerGenerated]
		private struct <>c__DisplayClass_OnUpdate_LambdaJob1 : IJobChunk
		{
			// Token: 0x06000441 RID: 1089 RVA: 0x0001872C File Offset: 0x0001692C
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			internal void OriginalLambdaBody(Entity e, in CInterfaceOf app, in CContractBubble info)
			{
				CHeldBy cheldBy;
				if (!this._ComponentDataFromEntity_CHeldBy_0.HasComponent(app.Entity) || !this._ComponentDataFromEntity_CBeingLookedAt_1.HasComponent(cheldBy = this._ComponentDataFromEntity_CHeldBy_0[app.Entity]) || this._ComponentDataFromEntity_CStoredBy_2.HasComponent(app.Entity))
				{
					this.ecb.DestroyEntity(e);
					if (this._ComponentDataFromEntity_CHasAssociatedBubble_3.HasComponent(app))
					{
						this.ecb.RemoveComponent<CHasAssociatedBubble>(app);
						return;
					}
				}
				else
				{
					if (!this._ComponentDataFromEntity_CPosition_4.HasComponent(cheldBy))
					{
						return;
					}
					CPosition cposition = this._ComponentDataFromEntity_CPosition_4[cheldBy];
					this._ComponentDataFromEntity_CPosition_4[e] = new CPosition(cposition);
				}
			}

			// Token: 0x06000442 RID: 1090 RVA: 0x00018804 File Offset: 0x00016A04
			public void ReadFromDisplayClass(ref ManageContractInfoPanels.<>c__DisplayClass0_0 displayClass)
			{
				this.ecb = displayClass.ecb;
			}

			// Token: 0x06000443 RID: 1091 RVA: 0x00018812 File Offset: 0x00016A12
			public void WriteToDisplayClass(ref ManageContractInfoPanels.<>c__DisplayClass0_0 displayClass)
			{
				displayClass.ecb = this.ecb;
			}

			// Token: 0x06000444 RID: 1092 RVA: 0x00018820 File Offset: 0x00016A20
			public unsafe void Execute(ArchetypeChunk chunk, int chunkIndex, int firstEntityIndex)
			{
				ManageContractInfoPanels.<>c__DisplayClass_OnUpdate_LambdaJob1.LambdaParameterValueProviders.Runtimes runtimes = this._lambdaParameterValueProviders.PrepareToExecuteOnEntitiesInMethod(ref chunk, chunkIndex, firstEntityIndex);
				this._runtimes = &runtimes;
				this.IterateEntities(ref chunk, ref *this._runtimes);
			}

			// Token: 0x06000445 RID: 1093 RVA: 0x00018864 File Offset: 0x00016A64
			[MethodImpl(MethodImplOptions.NoInlining)]
			public unsafe void IterateEntities(ref ArchetypeChunk chunk, [NoAlias] ref ManageContractInfoPanels.<>c__DisplayClass_OnUpdate_LambdaJob1.LambdaParameterValueProviders.Runtimes runtimes)
			{
				int count = chunk.Count;
				for (int i = 0; i < count; i++)
				{
					this.OriginalLambdaBody(*runtimes.runtime_e.For(i), runtimes.runtime_app.For(i), runtimes.runtime_info.For(i));
				}
			}

			// Token: 0x06000446 RID: 1094 RVA: 0x000188D8 File Offset: 0x00016AD8
			public void ScheduleTimeInitialize(ManageContractInfoPanels componentSystem, ref ManageContractInfoPanels.<>c__DisplayClass0_0 displayClass)
			{
				this._lambdaParameterValueProviders.ScheduleTimeInitialize(componentSystem);
				this.ReadFromDisplayClass(ref displayClass);
				this._ComponentDataFromEntity_CHeldBy_0 = componentSystem.GetComponentDataFromEntity<CHeldBy>(true);
				this._ComponentDataFromEntity_CBeingLookedAt_1 = componentSystem.GetComponentDataFromEntity<CBeingLookedAt>(true);
				this._ComponentDataFromEntity_CStoredBy_2 = componentSystem.GetComponentDataFromEntity<CStoredBy>(true);
				this._ComponentDataFromEntity_CHasAssociatedBubble_3 = componentSystem.GetComponentDataFromEntity<CHasAssociatedBubble>(true);
				this._ComponentDataFromEntity_CPosition_4 = componentSystem.GetComponentDataFromEntity<CPosition>(false);
			}

			// Token: 0x06000447 RID: 1095 RVA: 0x0001893C File Offset: 0x00016B3C
			[MonoPInvokeCallback(typeof(InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate))]
			[BurstCompile]
			public unsafe static void RunWithoutJobSystem(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
			{
				ManageContractInfoPanels.<>c__DisplayClass_OnUpdate_LambdaJob1.RunWithoutJobSystem_000003FE$BurstDirectCall.Invoke(archetypeChunkIterator, jobData);
			}

			// Token: 0x06000448 RID: 1096 RVA: 0x00018948 File Offset: 0x00016B48
			[MonoPInvokeCallback(typeof(InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate))]
			[BurstCompile]
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			public unsafe static void RunWithoutJobSystem$BurstManaged(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
			{
				ref ManageContractInfoPanels.<>c__DisplayClass_OnUpdate_LambdaJob1 ptr = ref UnsafeUtility.AsRef<ManageContractInfoPanels.<>c__DisplayClass_OnUpdate_LambdaJob1>(jobData);
				(ref ptr).RunWithoutJobs(ref *archetypeChunkIterator);
			}

			// Token: 0x0400041A RID: 1050
			public EntityCommandBuffer ecb;

			// Token: 0x0400041B RID: 1051
			[ReadOnly]
			[NoAlias]
			private ComponentDataFromEntity<CHeldBy> _ComponentDataFromEntity_CHeldBy_0;

			// Token: 0x0400041C RID: 1052
			[NoAlias]
			[ReadOnly]
			private ComponentDataFromEntity<CBeingLookedAt> _ComponentDataFromEntity_CBeingLookedAt_1;

			// Token: 0x0400041D RID: 1053
			[ReadOnly]
			[NoAlias]
			private ComponentDataFromEntity<CStoredBy> _ComponentDataFromEntity_CStoredBy_2;

			// Token: 0x0400041E RID: 1054
			[ReadOnly]
			[NoAlias]
			private ComponentDataFromEntity<CHasAssociatedBubble> _ComponentDataFromEntity_CHasAssociatedBubble_3;

			// Token: 0x0400041F RID: 1055
			[NoAlias]
			private ComponentDataFromEntity<CPosition> _ComponentDataFromEntity_CPosition_4;

			// Token: 0x04000420 RID: 1056
			private ManageContractInfoPanels.<>c__DisplayClass_OnUpdate_LambdaJob1.LambdaParameterValueProviders _lambdaParameterValueProviders;

			// Token: 0x04000421 RID: 1057
			[NativeDisableUnsafePtrRestriction]
			private unsafe ManageContractInfoPanels.<>c__DisplayClass_OnUpdate_LambdaJob1.LambdaParameterValueProviders.Runtimes* _runtimes;

			// Token: 0x04000422 RID: 1058
			static InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst;

			// Token: 0x04000423 RID: 1059
			static InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldBurst;

			// Token: 0x02000178 RID: 376
			private struct LambdaParameterValueProviders
			{
				// Token: 0x06000449 RID: 1097 RVA: 0x00018969 File Offset: 0x00016B69
				public void ScheduleTimeInitialize(ManageContractInfoPanels componentSystem)
				{
					this.forParameter_e.ScheduleTimeInitialize(componentSystem, true);
					this.forParameter_app.ScheduleTimeInitialize(componentSystem, true);
					this.forParameter_info.ScheduleTimeInitialize(componentSystem, true);
				}

				// Token: 0x0600044A RID: 1098 RVA: 0x00018994 File Offset: 0x00016B94
				public ManageContractInfoPanels.<>c__DisplayClass_OnUpdate_LambdaJob1.LambdaParameterValueProviders.Runtimes PrepareToExecuteOnEntitiesInMethod(ref ArchetypeChunk p0, int p1, int p2)
				{
					return new ManageContractInfoPanels.<>c__DisplayClass_OnUpdate_LambdaJob1.LambdaParameterValueProviders.Runtimes
					{
						runtime_e = this.forParameter_e.PrepareToExecuteOnEntitiesIn(ref p0),
						runtime_app = this.forParameter_app.PrepareToExecuteOnEntitiesIn(ref p0),
						runtime_info = this.forParameter_info.PrepareToExecuteOnEntitiesIn(ref p0)
					};
				}

				// Token: 0x04000424 RID: 1060
				[ReadOnly]
				[NoAlias]
				private LambdaParameterValueProvider_Entity forParameter_e;

				// Token: 0x04000425 RID: 1061
				[ReadOnly]
				[NoAlias]
				private LambdaParameterValueProvider_IComponentData<CInterfaceOf> forParameter_app;

				// Token: 0x04000426 RID: 1062
				[ReadOnly]
				[NoAlias]
				private LambdaParameterValueProvider_IComponentData<CContractBubble> forParameter_info;

				// Token: 0x02000179 RID: 377
				[NoAlias]
				public struct Runtimes
				{
					// Token: 0x04000427 RID: 1063
					[NoAlias]
					public LambdaParameterValueProvider_Entity.Runtime runtime_e;

					// Token: 0x04000428 RID: 1064
					[NoAlias]
					public LambdaParameterValueProvider_IComponentData<CInterfaceOf>.Runtime runtime_app;

					// Token: 0x04000429 RID: 1065
					[NoAlias]
					public LambdaParameterValueProvider_IComponentData<CContractBubble>.Runtime runtime_info;
				}
			}

			// Token: 0x0200017A RID: 378
			// (Invoke) Token: 0x0600044C RID: 1100
			public unsafe delegate void RunWithoutJobSystem_000003FE$PostfixBurstDelegate(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData);

			// Token: 0x0200017B RID: 379
			internal static class RunWithoutJobSystem_000003FE$BurstDirectCall
			{
				// Token: 0x0600044F RID: 1103 RVA: 0x000189EE File Offset: 0x00016BEE
				[BurstDiscard]
				private unsafe static void GetFunctionPointerDiscard(ref IntPtr A_0)
				{
					if (ManageContractInfoPanels.<>c__DisplayClass_OnUpdate_LambdaJob1.RunWithoutJobSystem_000003FE$BurstDirectCall.Pointer == 0)
					{
						ManageContractInfoPanels.<>c__DisplayClass_OnUpdate_LambdaJob1.RunWithoutJobSystem_000003FE$BurstDirectCall.Pointer = BurstCompiler.GetILPPMethodFunctionPointer2(ManageContractInfoPanels.<>c__DisplayClass_OnUpdate_LambdaJob1.RunWithoutJobSystem_000003FE$BurstDirectCall.DeferredCompilation, methodof(ManageContractInfoPanels.<>c__DisplayClass_OnUpdate_LambdaJob1.RunWithoutJobSystem$BurstManaged(ArchetypeChunkIterator*, void*)).MethodHandle, typeof(ManageContractInfoPanels.<>c__DisplayClass_OnUpdate_LambdaJob1.RunWithoutJobSystem_000003FE$PostfixBurstDelegate).TypeHandle);
					}
					A_0 = ManageContractInfoPanels.<>c__DisplayClass_OnUpdate_LambdaJob1.RunWithoutJobSystem_000003FE$BurstDirectCall.Pointer;
				}

				// Token: 0x06000450 RID: 1104 RVA: 0x00018A1C File Offset: 0x00016C1C
				private static IntPtr GetFunctionPointer()
				{
					IntPtr intPtr = (IntPtr)0;
					ManageContractInfoPanels.<>c__DisplayClass_OnUpdate_LambdaJob1.RunWithoutJobSystem_000003FE$BurstDirectCall.GetFunctionPointerDiscard(ref intPtr);
					return intPtr;
				}

				// Token: 0x06000451 RID: 1105 RVA: 0x00018A34 File Offset: 0x00016C34
				public unsafe static void Constructor()
				{
					ManageContractInfoPanels.<>c__DisplayClass_OnUpdate_LambdaJob1.RunWithoutJobSystem_000003FE$BurstDirectCall.DeferredCompilation = BurstCompiler.CompileILPPMethod2(methodof(ManageContractInfoPanels.<>c__DisplayClass_OnUpdate_LambdaJob1.RunWithoutJobSystem(ArchetypeChunkIterator*, void*)).MethodHandle);
				}

				// Token: 0x06000452 RID: 1106 RVA: 0x00002B13 File Offset: 0x00000D13
				public static void Initialize()
				{
				}

				// Token: 0x06000453 RID: 1107 RVA: 0x00018A45 File Offset: 0x00016C45
				// Note: this type is marked as 'beforefieldinit'.
				static RunWithoutJobSystem_000003FE$BurstDirectCall()
				{
					ManageContractInfoPanels.<>c__DisplayClass_OnUpdate_LambdaJob1.RunWithoutJobSystem_000003FE$BurstDirectCall.Constructor();
				}

				// Token: 0x06000454 RID: 1108 RVA: 0x00018A4C File Offset: 0x00016C4C
				public unsafe static void Invoke(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
				{
					if (BurstCompiler.IsEnabled)
					{
						IntPtr functionPointer = ManageContractInfoPanels.<>c__DisplayClass_OnUpdate_LambdaJob1.RunWithoutJobSystem_000003FE$BurstDirectCall.GetFunctionPointer();
						if (functionPointer != 0)
						{
							calli(System.Void(Unity.Entities.ArchetypeChunkIterator*,System.Void*), archetypeChunkIterator, jobData, functionPointer);
							return;
						}
					}
					ManageContractInfoPanels.<>c__DisplayClass_OnUpdate_LambdaJob1.RunWithoutJobSystem$BurstManaged(archetypeChunkIterator, jobData);
				}

				// Token: 0x0400042A RID: 1066
				private static IntPtr Pointer;

				// Token: 0x0400042B RID: 1067
				private static IntPtr DeferredCompilation;
			}
		}
	}
}
