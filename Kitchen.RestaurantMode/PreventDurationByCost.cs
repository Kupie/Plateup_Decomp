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
	// Token: 0x0200020D RID: 525
	public class PreventDurationByCost : RestaurantSystem
	{
		// Token: 0x06000642 RID: 1602 RVA: 0x0001F6FC File Offset: 0x0001D8FC
		protected override void OnUpdate()
		{
			PreventDurationByCost.<>c__DisplayClass0_0 CS$<>8__locals1 = default(PreventDurationByCost.<>c__DisplayClass0_0);
			CS$<>8__locals1.<>4__this = this;
			CS$<>8__locals1.ecb = base.GetCommandBuffer(ECB.End);
			CS$<>8__locals1.player_money = this._SingletonEntityQuery_SMoney_53.GetSingleton<SMoney>();
			CS$<>8__locals1.cost = base.GetOrDefault<SRerollCost>().Cost;
			ForEachLambdaJobDescription entities = base.Entities;
			PreventDurationByCost.<>c__DisplayClass_OnUpdate_LambdaJob0 <>c__DisplayClass_OnUpdate_LambdaJob = default(PreventDurationByCost.<>c__DisplayClass_OnUpdate_LambdaJob0);
			<>c__DisplayClass_OnUpdate_LambdaJob.ScheduleTimeInitialize(this, ref CS$<>8__locals1);
			base.CompleteDependency();
			EntityQuery entityQuery = this.<>OnUpdate_LambdaJob0_entityQuery;
			InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate jobChunkRunWithoutJobSystemDelegate = (JobsUtility.JobCompilerEnabled ? PreventDurationByCost.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldBurst : PreventDurationByCost.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst);
			this.<>OnUpdate_LambdaJob0_profilerMarker.Begin();
			try
			{
				InternalCompilerInterface.RunJobChunk<PreventDurationByCost.<>c__DisplayClass_OnUpdate_LambdaJob0>(ref <>c__DisplayClass_OnUpdate_LambdaJob, entityQuery, jobChunkRunWithoutJobSystemDelegate);
			}
			finally
			{
				this.<>OnUpdate_LambdaJob0_profilerMarker.End();
			}
			<>c__DisplayClass_OnUpdate_LambdaJob.WriteToDisplayClass(ref CS$<>8__locals1);
			ForEachLambdaJobDescription entities2 = base.Entities;
			PreventDurationByCost.<>c__DisplayClass_OnUpdate_LambdaJob1 <>c__DisplayClass_OnUpdate_LambdaJob2 = default(PreventDurationByCost.<>c__DisplayClass_OnUpdate_LambdaJob1);
			<>c__DisplayClass_OnUpdate_LambdaJob2.ScheduleTimeInitialize(this, ref CS$<>8__locals1);
			base.CompleteDependency();
			EntityQuery entityQuery2 = this.<>OnUpdate_LambdaJob1_entityQuery;
			InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate jobChunkRunWithoutJobSystemDelegate2 = (JobsUtility.JobCompilerEnabled ? PreventDurationByCost.<>c__DisplayClass_OnUpdate_LambdaJob1.s_RunWithoutJobSystemDelegateFieldBurst : PreventDurationByCost.<>c__DisplayClass_OnUpdate_LambdaJob1.s_RunWithoutJobSystemDelegateFieldNoBurst);
			this.<>OnUpdate_LambdaJob1_profilerMarker.Begin();
			try
			{
				InternalCompilerInterface.RunJobChunk<PreventDurationByCost.<>c__DisplayClass_OnUpdate_LambdaJob1>(ref <>c__DisplayClass_OnUpdate_LambdaJob2, entityQuery2, jobChunkRunWithoutJobSystemDelegate2);
			}
			finally
			{
				this.<>OnUpdate_LambdaJob1_profilerMarker.End();
			}
			<>c__DisplayClass_OnUpdate_LambdaJob2.WriteToDisplayClass(ref CS$<>8__locals1);
		}

		// Token: 0x06000644 RID: 1604 RVA: 0x0001F8A4 File Offset: 0x0001DAA4
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
			this.<>OnUpdate_LambdaJob0_entityQuery = PreventDurationByCost.<>GetEntityQuery_ForOnUpdate_LambdaJob0_From(this);
			PreventDurationByCost.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst = new InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate(PreventDurationByCost.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem);
			PreventDurationByCost.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldBurst = InternalCompilerInterface.BurstCompile(PreventDurationByCost.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst);
			this.<>OnUpdate_LambdaJob0_profilerMarker = new ProfilerMarker("OnUpdate_LambdaJob0");
			this.<>OnUpdate_LambdaJob1_entityQuery = PreventDurationByCost.<>GetEntityQuery_ForOnUpdate_LambdaJob1_From(this);
			PreventDurationByCost.<>c__DisplayClass_OnUpdate_LambdaJob1.s_RunWithoutJobSystemDelegateFieldNoBurst = new InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate(PreventDurationByCost.<>c__DisplayClass_OnUpdate_LambdaJob1.RunWithoutJobSystem);
			PreventDurationByCost.<>c__DisplayClass_OnUpdate_LambdaJob1.s_RunWithoutJobSystemDelegateFieldBurst = InternalCompilerInterface.BurstCompile(PreventDurationByCost.<>c__DisplayClass_OnUpdate_LambdaJob1.s_RunWithoutJobSystemDelegateFieldNoBurst);
			this.<>OnUpdate_LambdaJob1_profilerMarker = new ProfilerMarker("OnUpdate_LambdaJob1");
			this._SingletonEntityQuery_SMoney_53 = base.GetEntityQuery(new ComponentType[] { ComponentType.ReadOnly<SMoney>() });
		}

		// Token: 0x06000645 RID: 1605 RVA: 0x0001F958 File Offset: 0x0001DB58
		public static EntityQuery <>GetEntityQuery_ForOnUpdate_LambdaJob0_From(ComponentSystemBase componentSystem)
		{
			EntityQueryDesc[] array = new EntityQueryDesc[1];
			EntityQueryDesc entityQueryDesc = new EntityQueryDesc();
			array[0] = entityQueryDesc;
			entityQueryDesc.All = new ComponentType[] { ComponentType.ReadOnly<CRerollShopAfterDuration>() };
			return componentSystem.GetEntityQuery(array);
		}

		// Token: 0x06000646 RID: 1606 RVA: 0x0001F9BC File Offset: 0x0001DBBC
		public static EntityQuery <>GetEntityQuery_ForOnUpdate_LambdaJob1_From(ComponentSystemBase componentSystem)
		{
			EntityQueryDesc[] array = new EntityQueryDesc[1];
			EntityQueryDesc entityQueryDesc = new EntityQueryDesc();
			array[0] = entityQueryDesc;
			entityQueryDesc.All = new ComponentType[]
			{
				ComponentType.ReadOnly<CPurchaseAfterDuration>(),
				ComponentType.ReadOnly<CForSale>()
			};
			return componentSystem.GetEntityQuery(array);
		}

		// Token: 0x06000647 RID: 1607 RVA: 0x0001FA2F File Offset: 0x0001DC2F
		public static void Initialize$<>c__DisplayClass_OnUpdate_LambdaJob0_RunWithoutJobSystem_00000530$BurstDirectCall()
		{
			PreventDurationByCost.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_00000530$BurstDirectCall.Initialize();
		}

		// Token: 0x06000648 RID: 1608 RVA: 0x0001FA36 File Offset: 0x0001DC36
		public static void Initialize$<>c__DisplayClass_OnUpdate_LambdaJob1_RunWithoutJobSystem_00000539$BurstDirectCall()
		{
			PreventDurationByCost.<>c__DisplayClass_OnUpdate_LambdaJob1.RunWithoutJobSystem_00000539$BurstDirectCall.Initialize();
		}

		// Token: 0x040004D7 RID: 1239
		private EntityQuery <>OnUpdate_LambdaJob0_entityQuery;

		// Token: 0x040004D8 RID: 1240
		private ProfilerMarker <>OnUpdate_LambdaJob0_profilerMarker;

		// Token: 0x040004D9 RID: 1241
		private EntityQuery <>OnUpdate_LambdaJob1_entityQuery;

		// Token: 0x040004DA RID: 1242
		private ProfilerMarker <>OnUpdate_LambdaJob1_profilerMarker;

		// Token: 0x040004DB RID: 1243
		[ReadOnly]
		private EntityQuery _SingletonEntityQuery_SMoney_53;

		// Token: 0x0200020F RID: 527
		[DOTSCompilerGenerated]
		[BurstCompile]
		[NoAlias]
		private struct <>c__DisplayClass_OnUpdate_LambdaJob0 : IJobChunk
		{
			// Token: 0x0600064C RID: 1612 RVA: 0x0001FA68 File Offset: 0x0001DC68
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			internal void OriginalLambdaBody(Entity e, in CRerollShopAfterDuration request)
			{
				bool flag = this._ComponentDataFromEntity_CIsInactive_0.HasComponent(e);
				if (this.cost <= this.player_money)
				{
					if (flag)
					{
						this.ecb.RemoveComponent<CIsInactive>(e);
						return;
					}
				}
				else if (!flag)
				{
					this.ecb.AddComponent<CIsInactive>(e);
				}
			}

			// Token: 0x0600064D RID: 1613 RVA: 0x0001FAB5 File Offset: 0x0001DCB5
			public void ReadFromDisplayClass(ref PreventDurationByCost.<>c__DisplayClass0_0 displayClass)
			{
				this.cost = displayClass.cost;
				this.player_money = displayClass.player_money;
				this.ecb = displayClass.ecb;
			}

			// Token: 0x0600064E RID: 1614 RVA: 0x0001FADB File Offset: 0x0001DCDB
			public void WriteToDisplayClass(ref PreventDurationByCost.<>c__DisplayClass0_0 displayClass)
			{
				displayClass.cost = this.cost;
				displayClass.player_money = this.player_money;
				displayClass.ecb = this.ecb;
			}

			// Token: 0x0600064F RID: 1615 RVA: 0x0001FB04 File Offset: 0x0001DD04
			public unsafe void Execute(ArchetypeChunk chunk, int chunkIndex, int firstEntityIndex)
			{
				PreventDurationByCost.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes = this._lambdaParameterValueProviders.PrepareToExecuteOnEntitiesInMethod(ref chunk, chunkIndex, firstEntityIndex);
				this._runtimes = &runtimes;
				this.IterateEntities(ref chunk, ref *this._runtimes);
			}

			// Token: 0x06000650 RID: 1616 RVA: 0x0001FB48 File Offset: 0x0001DD48
			[MethodImpl(MethodImplOptions.NoInlining)]
			public unsafe void IterateEntities(ref ArchetypeChunk chunk, [NoAlias] ref PreventDurationByCost.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes)
			{
				int count = chunk.Count;
				for (int i = 0; i < count; i++)
				{
					Entity entity = *runtimes.runtime_e.For(i);
					CRerollShopAfterDuration crerollShopAfterDuration = runtimes.runtime_request.For(i);
					this.OriginalLambdaBody(entity, in crerollShopAfterDuration);
				}
			}

			// Token: 0x06000651 RID: 1617 RVA: 0x0001FBB4 File Offset: 0x0001DDB4
			public void ScheduleTimeInitialize(PreventDurationByCost componentSystem, ref PreventDurationByCost.<>c__DisplayClass0_0 displayClass)
			{
				this._lambdaParameterValueProviders.ScheduleTimeInitialize(componentSystem);
				this.ReadFromDisplayClass(ref displayClass);
				this._ComponentDataFromEntity_CIsInactive_0 = componentSystem.GetComponentDataFromEntity<CIsInactive>(true);
			}

			// Token: 0x06000652 RID: 1618 RVA: 0x0001FBD9 File Offset: 0x0001DDD9
			[BurstCompile]
			[MonoPInvokeCallback(typeof(InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate))]
			public unsafe static void RunWithoutJobSystem(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
			{
				PreventDurationByCost.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_00000530$BurstDirectCall.Invoke(archetypeChunkIterator, jobData);
			}

			// Token: 0x06000653 RID: 1619 RVA: 0x0001FBE4 File Offset: 0x0001DDE4
			[BurstCompile]
			[MonoPInvokeCallback(typeof(InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate))]
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			public unsafe static void RunWithoutJobSystem$BurstManaged(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
			{
				ref PreventDurationByCost.<>c__DisplayClass_OnUpdate_LambdaJob0 ptr = ref UnsafeUtility.AsRef<PreventDurationByCost.<>c__DisplayClass_OnUpdate_LambdaJob0>(jobData);
				(ref ptr).RunWithoutJobs(ref *archetypeChunkIterator);
			}

			// Token: 0x040004E0 RID: 1248
			public int cost;

			// Token: 0x040004E1 RID: 1249
			public SMoney player_money;

			// Token: 0x040004E2 RID: 1250
			public EntityCommandBuffer ecb;

			// Token: 0x040004E3 RID: 1251
			[ReadOnly]
			[NoAlias]
			private ComponentDataFromEntity<CIsInactive> _ComponentDataFromEntity_CIsInactive_0;

			// Token: 0x040004E4 RID: 1252
			private PreventDurationByCost.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders _lambdaParameterValueProviders;

			// Token: 0x040004E5 RID: 1253
			[NativeDisableUnsafePtrRestriction]
			private unsafe PreventDurationByCost.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes* _runtimes;

			// Token: 0x040004E6 RID: 1254
			static InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst;

			// Token: 0x040004E7 RID: 1255
			static InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldBurst;

			// Token: 0x02000210 RID: 528
			private struct LambdaParameterValueProviders
			{
				// Token: 0x06000654 RID: 1620 RVA: 0x0001FC05 File Offset: 0x0001DE05
				public void ScheduleTimeInitialize(PreventDurationByCost componentSystem)
				{
					this.forParameter_e.ScheduleTimeInitialize(componentSystem, true);
					this.forParameter_request.ScheduleTimeInitialize(componentSystem, true);
				}

				// Token: 0x06000655 RID: 1621 RVA: 0x0001FC24 File Offset: 0x0001DE24
				public PreventDurationByCost.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes PrepareToExecuteOnEntitiesInMethod(ref ArchetypeChunk p0, int p1, int p2)
				{
					return new PreventDurationByCost.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes
					{
						runtime_e = this.forParameter_e.PrepareToExecuteOnEntitiesIn(ref p0),
						runtime_request = this.forParameter_request.PrepareToExecuteOnEntitiesIn(ref p0)
					};
				}

				// Token: 0x040004E8 RID: 1256
				[ReadOnly]
				[NoAlias]
				private LambdaParameterValueProvider_Entity forParameter_e;

				// Token: 0x040004E9 RID: 1257
				[NoAlias]
				[ReadOnly]
				private LambdaParameterValueProvider_IComponentData_Tag<CRerollShopAfterDuration> forParameter_request;

				// Token: 0x02000211 RID: 529
				[NoAlias]
				public struct Runtimes
				{
					// Token: 0x040004EA RID: 1258
					[NoAlias]
					public LambdaParameterValueProvider_Entity.Runtime runtime_e;

					// Token: 0x040004EB RID: 1259
					[NoAlias]
					public LambdaParameterValueProvider_IComponentData_Tag<CRerollShopAfterDuration>.Runtime runtime_request;
				}
			}

			// Token: 0x02000212 RID: 530
			// (Invoke) Token: 0x06000657 RID: 1623
			public unsafe delegate void RunWithoutJobSystem_00000530$PostfixBurstDelegate(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData);

			// Token: 0x02000213 RID: 531
			internal static class RunWithoutJobSystem_00000530$BurstDirectCall
			{
				// Token: 0x0600065A RID: 1626 RVA: 0x0001FC69 File Offset: 0x0001DE69
				[BurstDiscard]
				private unsafe static void GetFunctionPointerDiscard(ref IntPtr A_0)
				{
					if (PreventDurationByCost.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_00000530$BurstDirectCall.Pointer == 0)
					{
						PreventDurationByCost.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_00000530$BurstDirectCall.Pointer = BurstCompiler.GetILPPMethodFunctionPointer2(PreventDurationByCost.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_00000530$BurstDirectCall.DeferredCompilation, methodof(PreventDurationByCost.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem$BurstManaged(ArchetypeChunkIterator*, void*)).MethodHandle, typeof(PreventDurationByCost.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_00000530$PostfixBurstDelegate).TypeHandle);
					}
					A_0 = PreventDurationByCost.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_00000530$BurstDirectCall.Pointer;
				}

				// Token: 0x0600065B RID: 1627 RVA: 0x0001FC98 File Offset: 0x0001DE98
				private static IntPtr GetFunctionPointer()
				{
					IntPtr intPtr = (IntPtr)0;
					PreventDurationByCost.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_00000530$BurstDirectCall.GetFunctionPointerDiscard(ref intPtr);
					return intPtr;
				}

				// Token: 0x0600065C RID: 1628 RVA: 0x0001FCB0 File Offset: 0x0001DEB0
				public unsafe static void Constructor()
				{
					PreventDurationByCost.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_00000530$BurstDirectCall.DeferredCompilation = BurstCompiler.CompileILPPMethod2(methodof(PreventDurationByCost.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem(ArchetypeChunkIterator*, void*)).MethodHandle);
				}

				// Token: 0x0600065D RID: 1629 RVA: 0x00003832 File Offset: 0x00001A32
				public static void Initialize()
				{
				}

				// Token: 0x0600065E RID: 1630 RVA: 0x0001FCC1 File Offset: 0x0001DEC1
				// Note: this type is marked as 'beforefieldinit'.
				static RunWithoutJobSystem_00000530$BurstDirectCall()
				{
					PreventDurationByCost.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_00000530$BurstDirectCall.Constructor();
				}

				// Token: 0x0600065F RID: 1631 RVA: 0x0001FCC8 File Offset: 0x0001DEC8
				public unsafe static void Invoke(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
				{
					if (BurstCompiler.IsEnabled)
					{
						IntPtr functionPointer = PreventDurationByCost.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_00000530$BurstDirectCall.GetFunctionPointer();
						if (functionPointer != 0)
						{
							calli(System.Void(Unity.Entities.ArchetypeChunkIterator*,System.Void*), archetypeChunkIterator, jobData, functionPointer);
							return;
						}
					}
					PreventDurationByCost.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem$BurstManaged(archetypeChunkIterator, jobData);
				}

				// Token: 0x040004EC RID: 1260
				private static IntPtr Pointer;

				// Token: 0x040004ED RID: 1261
				private static IntPtr DeferredCompilation;
			}
		}

		// Token: 0x02000214 RID: 532
		[DOTSCompilerGenerated]
		[NoAlias]
		[BurstCompile]
		private struct <>c__DisplayClass_OnUpdate_LambdaJob1 : IJobChunk
		{
			// Token: 0x06000660 RID: 1632 RVA: 0x0001FCFC File Offset: 0x0001DEFC
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			internal void OriginalLambdaBody(Entity e, in CForSale sale)
			{
				bool flag = this._ComponentDataFromEntity_CIsInactive_0.HasComponent(e);
				if (sale.Price <= this.player_money)
				{
					if (flag)
					{
						this.ecb.RemoveComponent<CIsInactive>(e);
						return;
					}
				}
				else if (!flag)
				{
					this.ecb.AddComponent<CIsInactive>(e);
				}
			}

			// Token: 0x06000661 RID: 1633 RVA: 0x0001FD49 File Offset: 0x0001DF49
			public void ReadFromDisplayClass(ref PreventDurationByCost.<>c__DisplayClass0_0 displayClass)
			{
				this.player_money = displayClass.player_money;
				this.ecb = displayClass.ecb;
			}

			// Token: 0x06000662 RID: 1634 RVA: 0x0001FD63 File Offset: 0x0001DF63
			public void WriteToDisplayClass(ref PreventDurationByCost.<>c__DisplayClass0_0 displayClass)
			{
				displayClass.player_money = this.player_money;
				displayClass.ecb = this.ecb;
			}

			// Token: 0x06000663 RID: 1635 RVA: 0x0001FD80 File Offset: 0x0001DF80
			public unsafe void Execute(ArchetypeChunk chunk, int chunkIndex, int firstEntityIndex)
			{
				PreventDurationByCost.<>c__DisplayClass_OnUpdate_LambdaJob1.LambdaParameterValueProviders.Runtimes runtimes = this._lambdaParameterValueProviders.PrepareToExecuteOnEntitiesInMethod(ref chunk, chunkIndex, firstEntityIndex);
				this._runtimes = &runtimes;
				this.IterateEntities(ref chunk, ref *this._runtimes);
			}

			// Token: 0x06000664 RID: 1636 RVA: 0x0001FDC4 File Offset: 0x0001DFC4
			[MethodImpl(MethodImplOptions.NoInlining)]
			public unsafe void IterateEntities(ref ArchetypeChunk chunk, [NoAlias] ref PreventDurationByCost.<>c__DisplayClass_OnUpdate_LambdaJob1.LambdaParameterValueProviders.Runtimes runtimes)
			{
				int count = chunk.Count;
				for (int i = 0; i < count; i++)
				{
					this.OriginalLambdaBody(*runtimes.runtime_e.For(i), runtimes.runtime_sale.For(i));
				}
			}

			// Token: 0x06000665 RID: 1637 RVA: 0x0001FE28 File Offset: 0x0001E028
			public void ScheduleTimeInitialize(PreventDurationByCost componentSystem, ref PreventDurationByCost.<>c__DisplayClass0_0 displayClass)
			{
				this._lambdaParameterValueProviders.ScheduleTimeInitialize(componentSystem);
				this.ReadFromDisplayClass(ref displayClass);
				this._ComponentDataFromEntity_CIsInactive_0 = componentSystem.GetComponentDataFromEntity<CIsInactive>(true);
			}

			// Token: 0x06000666 RID: 1638 RVA: 0x0001FE4D File Offset: 0x0001E04D
			[MonoPInvokeCallback(typeof(InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate))]
			[BurstCompile]
			public unsafe static void RunWithoutJobSystem(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
			{
				PreventDurationByCost.<>c__DisplayClass_OnUpdate_LambdaJob1.RunWithoutJobSystem_00000539$BurstDirectCall.Invoke(archetypeChunkIterator, jobData);
			}

			// Token: 0x06000667 RID: 1639 RVA: 0x0001FE58 File Offset: 0x0001E058
			[MonoPInvokeCallback(typeof(InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate))]
			[BurstCompile]
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			public unsafe static void RunWithoutJobSystem$BurstManaged(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
			{
				ref PreventDurationByCost.<>c__DisplayClass_OnUpdate_LambdaJob1 ptr = ref UnsafeUtility.AsRef<PreventDurationByCost.<>c__DisplayClass_OnUpdate_LambdaJob1>(jobData);
				(ref ptr).RunWithoutJobs(ref *archetypeChunkIterator);
			}

			// Token: 0x040004EE RID: 1262
			public SMoney player_money;

			// Token: 0x040004EF RID: 1263
			public EntityCommandBuffer ecb;

			// Token: 0x040004F0 RID: 1264
			[NoAlias]
			[ReadOnly]
			private ComponentDataFromEntity<CIsInactive> _ComponentDataFromEntity_CIsInactive_0;

			// Token: 0x040004F1 RID: 1265
			private PreventDurationByCost.<>c__DisplayClass_OnUpdate_LambdaJob1.LambdaParameterValueProviders _lambdaParameterValueProviders;

			// Token: 0x040004F2 RID: 1266
			[NativeDisableUnsafePtrRestriction]
			private unsafe PreventDurationByCost.<>c__DisplayClass_OnUpdate_LambdaJob1.LambdaParameterValueProviders.Runtimes* _runtimes;

			// Token: 0x040004F3 RID: 1267
			static InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst;

			// Token: 0x040004F4 RID: 1268
			static InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldBurst;

			// Token: 0x02000215 RID: 533
			private struct LambdaParameterValueProviders
			{
				// Token: 0x06000668 RID: 1640 RVA: 0x0001FE79 File Offset: 0x0001E079
				public void ScheduleTimeInitialize(PreventDurationByCost componentSystem)
				{
					this.forParameter_e.ScheduleTimeInitialize(componentSystem, true);
					this.forParameter_sale.ScheduleTimeInitialize(componentSystem, true);
				}

				// Token: 0x06000669 RID: 1641 RVA: 0x0001FE98 File Offset: 0x0001E098
				public PreventDurationByCost.<>c__DisplayClass_OnUpdate_LambdaJob1.LambdaParameterValueProviders.Runtimes PrepareToExecuteOnEntitiesInMethod(ref ArchetypeChunk p0, int p1, int p2)
				{
					return new PreventDurationByCost.<>c__DisplayClass_OnUpdate_LambdaJob1.LambdaParameterValueProviders.Runtimes
					{
						runtime_e = this.forParameter_e.PrepareToExecuteOnEntitiesIn(ref p0),
						runtime_sale = this.forParameter_sale.PrepareToExecuteOnEntitiesIn(ref p0)
					};
				}

				// Token: 0x040004F5 RID: 1269
				[ReadOnly]
				[NoAlias]
				private LambdaParameterValueProvider_Entity forParameter_e;

				// Token: 0x040004F6 RID: 1270
				[ReadOnly]
				[NoAlias]
				private LambdaParameterValueProvider_IComponentData<CForSale> forParameter_sale;

				// Token: 0x02000216 RID: 534
				[NoAlias]
				public struct Runtimes
				{
					// Token: 0x040004F7 RID: 1271
					[NoAlias]
					public LambdaParameterValueProvider_Entity.Runtime runtime_e;

					// Token: 0x040004F8 RID: 1272
					[NoAlias]
					public LambdaParameterValueProvider_IComponentData<CForSale>.Runtime runtime_sale;
				}
			}

			// Token: 0x02000217 RID: 535
			// (Invoke) Token: 0x0600066B RID: 1643
			public unsafe delegate void RunWithoutJobSystem_00000539$PostfixBurstDelegate(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData);

			// Token: 0x02000218 RID: 536
			internal static class RunWithoutJobSystem_00000539$BurstDirectCall
			{
				// Token: 0x0600066E RID: 1646 RVA: 0x0001FEDD File Offset: 0x0001E0DD
				[BurstDiscard]
				private unsafe static void GetFunctionPointerDiscard(ref IntPtr A_0)
				{
					if (PreventDurationByCost.<>c__DisplayClass_OnUpdate_LambdaJob1.RunWithoutJobSystem_00000539$BurstDirectCall.Pointer == 0)
					{
						PreventDurationByCost.<>c__DisplayClass_OnUpdate_LambdaJob1.RunWithoutJobSystem_00000539$BurstDirectCall.Pointer = BurstCompiler.GetILPPMethodFunctionPointer2(PreventDurationByCost.<>c__DisplayClass_OnUpdate_LambdaJob1.RunWithoutJobSystem_00000539$BurstDirectCall.DeferredCompilation, methodof(PreventDurationByCost.<>c__DisplayClass_OnUpdate_LambdaJob1.RunWithoutJobSystem$BurstManaged(ArchetypeChunkIterator*, void*)).MethodHandle, typeof(PreventDurationByCost.<>c__DisplayClass_OnUpdate_LambdaJob1.RunWithoutJobSystem_00000539$PostfixBurstDelegate).TypeHandle);
					}
					A_0 = PreventDurationByCost.<>c__DisplayClass_OnUpdate_LambdaJob1.RunWithoutJobSystem_00000539$BurstDirectCall.Pointer;
				}

				// Token: 0x0600066F RID: 1647 RVA: 0x0001FF0C File Offset: 0x0001E10C
				private static IntPtr GetFunctionPointer()
				{
					IntPtr intPtr = (IntPtr)0;
					PreventDurationByCost.<>c__DisplayClass_OnUpdate_LambdaJob1.RunWithoutJobSystem_00000539$BurstDirectCall.GetFunctionPointerDiscard(ref intPtr);
					return intPtr;
				}

				// Token: 0x06000670 RID: 1648 RVA: 0x0001FF24 File Offset: 0x0001E124
				public unsafe static void Constructor()
				{
					PreventDurationByCost.<>c__DisplayClass_OnUpdate_LambdaJob1.RunWithoutJobSystem_00000539$BurstDirectCall.DeferredCompilation = BurstCompiler.CompileILPPMethod2(methodof(PreventDurationByCost.<>c__DisplayClass_OnUpdate_LambdaJob1.RunWithoutJobSystem(ArchetypeChunkIterator*, void*)).MethodHandle);
				}

				// Token: 0x06000671 RID: 1649 RVA: 0x00003832 File Offset: 0x00001A32
				public static void Initialize()
				{
				}

				// Token: 0x06000672 RID: 1650 RVA: 0x0001FF35 File Offset: 0x0001E135
				// Note: this type is marked as 'beforefieldinit'.
				static RunWithoutJobSystem_00000539$BurstDirectCall()
				{
					PreventDurationByCost.<>c__DisplayClass_OnUpdate_LambdaJob1.RunWithoutJobSystem_00000539$BurstDirectCall.Constructor();
				}

				// Token: 0x06000673 RID: 1651 RVA: 0x0001FF3C File Offset: 0x0001E13C
				public unsafe static void Invoke(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
				{
					if (BurstCompiler.IsEnabled)
					{
						IntPtr functionPointer = PreventDurationByCost.<>c__DisplayClass_OnUpdate_LambdaJob1.RunWithoutJobSystem_00000539$BurstDirectCall.GetFunctionPointer();
						if (functionPointer != 0)
						{
							calli(System.Void(Unity.Entities.ArchetypeChunkIterator*,System.Void*), archetypeChunkIterator, jobData, functionPointer);
							return;
						}
					}
					PreventDurationByCost.<>c__DisplayClass_OnUpdate_LambdaJob1.RunWithoutJobSystem$BurstManaged(archetypeChunkIterator, jobData);
				}

				// Token: 0x040004F9 RID: 1273
				private static IntPtr Pointer;

				// Token: 0x040004FA RID: 1274
				private static IntPtr DeferredCompilation;
			}
		}
	}
}
