using System;
using KitchenData;
using Unity.Collections;
using Unity.Collections.LowLevel.Unsafe;
using Unity.Entities;
using Unity.Entities.CodeGeneratedJobForEach;
using Unity.Profiling;
using UnityEngine;

namespace Kitchen
{
	// Token: 0x020000D9 RID: 217
	public class FixCoffeeShopEffect : RestaurantSystem
	{
		// Token: 0x060002E0 RID: 736 RVA: 0x0000CE6C File Offset: 0x0000B06C
		protected override void OnUpdate()
		{
			FixCoffeeShopEffect.<>c__DisplayClass1_0 CS$<>8__locals1 = default(FixCoffeeShopEffect.<>c__DisplayClass1_0);
			CS$<>8__locals1.has_unlock = false;
			ForEachLambdaJobDescription entities = base.Entities;
			FixCoffeeShopEffect.<>c__DisplayClass_OnUpdate_LambdaJob0 <>c__DisplayClass_OnUpdate_LambdaJob = default(FixCoffeeShopEffect.<>c__DisplayClass_OnUpdate_LambdaJob0);
			<>c__DisplayClass_OnUpdate_LambdaJob.ScheduleTimeInitialize(this, ref CS$<>8__locals1);
			base.CompleteDependency();
			EntityQuery entityQuery = this.<>OnUpdate_LambdaJob0_entityQuery;
			InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst = FixCoffeeShopEffect.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst;
			this.<>OnUpdate_LambdaJob0_profilerMarker.Begin();
			try
			{
				InternalCompilerInterface.RunJobChunk<FixCoffeeShopEffect.<>c__DisplayClass_OnUpdate_LambdaJob0>(ref <>c__DisplayClass_OnUpdate_LambdaJob, entityQuery, s_RunWithoutJobSystemDelegateFieldNoBurst);
			}
			finally
			{
				this.<>OnUpdate_LambdaJob0_profilerMarker.End();
			}
			<>c__DisplayClass_OnUpdate_LambdaJob.WriteToDisplayClass(ref CS$<>8__locals1);
			if (!CS$<>8__locals1.has_unlock)
			{
				return;
			}
			ForEachLambdaJobDescription entities2 = base.Entities;
			FixCoffeeShopEffect.<>c__DisplayClass_OnUpdate_LambdaJob1 <>c__DisplayClass_OnUpdate_LambdaJob2 = default(FixCoffeeShopEffect.<>c__DisplayClass_OnUpdate_LambdaJob1);
			<>c__DisplayClass_OnUpdate_LambdaJob2.ScheduleTimeInitialize(this);
			base.CompleteDependency();
			EntityQuery entityQuery2 = this.<>OnUpdate_LambdaJob1_entityQuery;
			InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst2 = FixCoffeeShopEffect.<>c__DisplayClass_OnUpdate_LambdaJob1.s_RunWithoutJobSystemDelegateFieldNoBurst;
			this.<>OnUpdate_LambdaJob1_profilerMarker.Begin();
			try
			{
				InternalCompilerInterface.RunJobChunk<FixCoffeeShopEffect.<>c__DisplayClass_OnUpdate_LambdaJob1>(ref <>c__DisplayClass_OnUpdate_LambdaJob2, entityQuery2, s_RunWithoutJobSystemDelegateFieldNoBurst2);
			}
			finally
			{
				this.<>OnUpdate_LambdaJob1_profilerMarker.End();
			}
		}

		// Token: 0x060002E2 RID: 738 RVA: 0x0000CF9C File Offset: 0x0000B19C
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
			this.<>OnUpdate_LambdaJob0_entityQuery = FixCoffeeShopEffect.<>GetEntityQuery_ForOnUpdate_LambdaJob0_From(this);
			FixCoffeeShopEffect.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst = new InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate(FixCoffeeShopEffect.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem);
			this.<>OnUpdate_LambdaJob0_profilerMarker = new ProfilerMarker("OnUpdate_LambdaJob0");
			this.<>OnUpdate_LambdaJob1_entityQuery = FixCoffeeShopEffect.<>GetEntityQuery_ForOnUpdate_LambdaJob1_From(this);
			FixCoffeeShopEffect.<>c__DisplayClass_OnUpdate_LambdaJob1.s_RunWithoutJobSystemDelegateFieldNoBurst = new InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate(FixCoffeeShopEffect.<>c__DisplayClass_OnUpdate_LambdaJob1.RunWithoutJobSystem);
			this.<>OnUpdate_LambdaJob1_profilerMarker = new ProfilerMarker("OnUpdate_LambdaJob1");
		}

		// Token: 0x060002E3 RID: 739 RVA: 0x0000D00C File Offset: 0x0000B20C
		public static EntityQuery <>GetEntityQuery_ForOnUpdate_LambdaJob0_From(ComponentSystemBase componentSystem)
		{
			EntityQueryDesc[] array = new EntityQueryDesc[1];
			EntityQueryDesc entityQueryDesc = new EntityQueryDesc();
			array[0] = entityQueryDesc;
			entityQueryDesc.All = new ComponentType[] { ComponentType.ReadOnly<CProgressionUnlock>() };
			return componentSystem.GetEntityQuery(array);
		}

		// Token: 0x060002E4 RID: 740 RVA: 0x0000D070 File Offset: 0x0000B270
		public static EntityQuery <>GetEntityQuery_ForOnUpdate_LambdaJob1_From(ComponentSystemBase componentSystem)
		{
			EntityQueryDesc[] array = new EntityQueryDesc[1];
			EntityQueryDesc entityQueryDesc = new EntityQueryDesc();
			array[0] = entityQueryDesc;
			entityQueryDesc.All = new ComponentType[]
			{
				ComponentType.ReadOnly<CEffectRangeGlobal>(),
				ComponentType.ReadWrite<CTableModifier>()
			};
			return componentSystem.GetEntityQuery(array);
		}

		// Token: 0x040001E4 RID: 484
		public const int CoffeeShopCard = 746549422;

		// Token: 0x040001E5 RID: 485
		private EntityQuery <>OnUpdate_LambdaJob0_entityQuery;

		// Token: 0x040001E6 RID: 486
		private ProfilerMarker <>OnUpdate_LambdaJob0_profilerMarker;

		// Token: 0x040001E7 RID: 487
		private EntityQuery <>OnUpdate_LambdaJob1_entityQuery;

		// Token: 0x040001E8 RID: 488
		private ProfilerMarker <>OnUpdate_LambdaJob1_profilerMarker;

		// Token: 0x020000DC RID: 220
		[DOTSCompilerGenerated]
		private struct <>c__DisplayClass_OnUpdate_LambdaJob0 : IJobChunk
		{
			// Token: 0x060002EA RID: 746 RVA: 0x0000D102 File Offset: 0x0000B302
			internal void OriginalLambdaBody(Entity e, in CProgressionUnlock unlock)
			{
				if (unlock.ID == 746549422)
				{
					this.has_unlock = true;
				}
			}

			// Token: 0x060002EB RID: 747 RVA: 0x0000D118 File Offset: 0x0000B318
			public void ReadFromDisplayClass(ref FixCoffeeShopEffect.<>c__DisplayClass1_0 displayClass)
			{
				this.has_unlock = displayClass.has_unlock;
			}

			// Token: 0x060002EC RID: 748 RVA: 0x0000D126 File Offset: 0x0000B326
			public void WriteToDisplayClass(ref FixCoffeeShopEffect.<>c__DisplayClass1_0 displayClass)
			{
				displayClass.has_unlock = this.has_unlock;
			}

			// Token: 0x060002ED RID: 749 RVA: 0x0000D134 File Offset: 0x0000B334
			public unsafe void Execute(ArchetypeChunk chunk, int chunkIndex, int firstEntityIndex)
			{
				FixCoffeeShopEffect.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes = this._lambdaParameterValueProviders.PrepareToExecuteOnEntitiesInMethod(ref chunk, chunkIndex, firstEntityIndex);
				this._runtimes = &runtimes;
				this.IterateEntities(ref chunk, ref *this._runtimes);
			}

			// Token: 0x060002EE RID: 750 RVA: 0x0000D178 File Offset: 0x0000B378
			public unsafe void IterateEntities(ref ArchetypeChunk chunk, ref FixCoffeeShopEffect.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes)
			{
				int count = chunk.Count;
				for (int i = 0; i < count; i++)
				{
					this.OriginalLambdaBody(*runtimes.runtime_e.For(i), runtimes.runtime_unlock.For(i));
				}
			}

			// Token: 0x060002EF RID: 751 RVA: 0x0000D1DC File Offset: 0x0000B3DC
			public void ScheduleTimeInitialize(FixCoffeeShopEffect componentSystem, ref FixCoffeeShopEffect.<>c__DisplayClass1_0 displayClass)
			{
				this._lambdaParameterValueProviders.ScheduleTimeInitialize(componentSystem);
				this.ReadFromDisplayClass(ref displayClass);
			}

			// Token: 0x060002F0 RID: 752 RVA: 0x0000D1F4 File Offset: 0x0000B3F4
			public unsafe static void RunWithoutJobSystem(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
			{
				ref FixCoffeeShopEffect.<>c__DisplayClass_OnUpdate_LambdaJob0 ptr = ref UnsafeUtility.AsRef<FixCoffeeShopEffect.<>c__DisplayClass_OnUpdate_LambdaJob0>(jobData);
				(ref ptr).RunWithoutJobs(ref *archetypeChunkIterator);
			}

			// Token: 0x040001EC RID: 492
			public bool has_unlock;

			// Token: 0x040001ED RID: 493
			private FixCoffeeShopEffect.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders _lambdaParameterValueProviders;

			// Token: 0x040001EE RID: 494
			[NativeDisableUnsafePtrRestriction]
			private unsafe FixCoffeeShopEffect.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes* _runtimes;

			// Token: 0x040001EF RID: 495
			static InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst;

			// Token: 0x020000DD RID: 221
			private struct LambdaParameterValueProviders
			{
				// Token: 0x060002F1 RID: 753 RVA: 0x0000D215 File Offset: 0x0000B415
				public void ScheduleTimeInitialize(FixCoffeeShopEffect componentSystem)
				{
					this.forParameter_e.ScheduleTimeInitialize(componentSystem, true);
					this.forParameter_unlock.ScheduleTimeInitialize(componentSystem, true);
				}

				// Token: 0x060002F2 RID: 754 RVA: 0x0000D234 File Offset: 0x0000B434
				public FixCoffeeShopEffect.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes PrepareToExecuteOnEntitiesInMethod(ref ArchetypeChunk p0, int p1, int p2)
				{
					return new FixCoffeeShopEffect.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes
					{
						runtime_e = this.forParameter_e.PrepareToExecuteOnEntitiesIn(ref p0),
						runtime_unlock = this.forParameter_unlock.PrepareToExecuteOnEntitiesIn(ref p0)
					};
				}

				// Token: 0x040001F0 RID: 496
				[ReadOnly]
				private LambdaParameterValueProvider_Entity forParameter_e;

				// Token: 0x040001F1 RID: 497
				[ReadOnly]
				private LambdaParameterValueProvider_IComponentData<CProgressionUnlock> forParameter_unlock;

				// Token: 0x020000DE RID: 222
				public struct Runtimes
				{
					// Token: 0x040001F2 RID: 498
					public LambdaParameterValueProvider_Entity.Runtime runtime_e;

					// Token: 0x040001F3 RID: 499
					public LambdaParameterValueProvider_IComponentData<CProgressionUnlock>.Runtime runtime_unlock;
				}
			}
		}

		// Token: 0x020000DF RID: 223
		[DOTSCompilerGenerated]
		private struct <>c__DisplayClass_OnUpdate_LambdaJob1 : IJobChunk
		{
			// Token: 0x060002F3 RID: 755 RVA: 0x0000D27C File Offset: 0x0000B47C
			internal void OriginalLambdaBody(Entity e, ref CTableModifier mod)
			{
				if (mod.PatienceModifiers.Eating > 0f && mod.OrderingModifiers.DessertModifier > 99f)
				{
					PatienceValues patienceModifiers = mod.PatienceModifiers;
					patienceModifiers.Eating = 0f;
					mod.PatienceModifiers = patienceModifiers;
					Debug.LogWarning("FixCoffeeShopEffect has updated the coffee shop card to 1.1.7");
				}
			}

			// Token: 0x060002F4 RID: 756 RVA: 0x0000D2D4 File Offset: 0x0000B4D4
			public unsafe void Execute(ArchetypeChunk chunk, int chunkIndex, int firstEntityIndex)
			{
				FixCoffeeShopEffect.<>c__DisplayClass_OnUpdate_LambdaJob1.LambdaParameterValueProviders.Runtimes runtimes = this._lambdaParameterValueProviders.PrepareToExecuteOnEntitiesInMethod(ref chunk, chunkIndex, firstEntityIndex);
				this._runtimes = &runtimes;
				this.IterateEntities(ref chunk, ref *this._runtimes);
			}

			// Token: 0x060002F5 RID: 757 RVA: 0x0000D318 File Offset: 0x0000B518
			public unsafe void IterateEntities(ref ArchetypeChunk chunk, ref FixCoffeeShopEffect.<>c__DisplayClass_OnUpdate_LambdaJob1.LambdaParameterValueProviders.Runtimes runtimes)
			{
				int count = chunk.Count;
				for (int i = 0; i < count; i++)
				{
					this.OriginalLambdaBody(*runtimes.runtime_e.For(i), runtimes.runtime_mod.For(i));
				}
			}

			// Token: 0x060002F6 RID: 758 RVA: 0x0000D37C File Offset: 0x0000B57C
			public void ScheduleTimeInitialize(FixCoffeeShopEffect componentSystem)
			{
				this._lambdaParameterValueProviders.ScheduleTimeInitialize(componentSystem);
			}

			// Token: 0x060002F7 RID: 759 RVA: 0x0000D390 File Offset: 0x0000B590
			public unsafe static void RunWithoutJobSystem(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
			{
				ref FixCoffeeShopEffect.<>c__DisplayClass_OnUpdate_LambdaJob1 ptr = ref UnsafeUtility.AsRef<FixCoffeeShopEffect.<>c__DisplayClass_OnUpdate_LambdaJob1>(jobData);
				(ref ptr).RunWithoutJobs(ref *archetypeChunkIterator);
			}

			// Token: 0x040001F4 RID: 500
			private FixCoffeeShopEffect.<>c__DisplayClass_OnUpdate_LambdaJob1.LambdaParameterValueProviders _lambdaParameterValueProviders;

			// Token: 0x040001F5 RID: 501
			[NativeDisableUnsafePtrRestriction]
			private unsafe FixCoffeeShopEffect.<>c__DisplayClass_OnUpdate_LambdaJob1.LambdaParameterValueProviders.Runtimes* _runtimes;

			// Token: 0x040001F6 RID: 502
			static InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst;

			// Token: 0x020000E0 RID: 224
			private struct LambdaParameterValueProviders
			{
				// Token: 0x060002F8 RID: 760 RVA: 0x0000D3B1 File Offset: 0x0000B5B1
				public void ScheduleTimeInitialize(FixCoffeeShopEffect componentSystem)
				{
					this.forParameter_e.ScheduleTimeInitialize(componentSystem, true);
					this.forParameter_mod.ScheduleTimeInitialize(componentSystem, false);
				}

				// Token: 0x060002F9 RID: 761 RVA: 0x0000D3D0 File Offset: 0x0000B5D0
				public FixCoffeeShopEffect.<>c__DisplayClass_OnUpdate_LambdaJob1.LambdaParameterValueProviders.Runtimes PrepareToExecuteOnEntitiesInMethod(ref ArchetypeChunk p0, int p1, int p2)
				{
					return new FixCoffeeShopEffect.<>c__DisplayClass_OnUpdate_LambdaJob1.LambdaParameterValueProviders.Runtimes
					{
						runtime_e = this.forParameter_e.PrepareToExecuteOnEntitiesIn(ref p0),
						runtime_mod = this.forParameter_mod.PrepareToExecuteOnEntitiesIn(ref p0)
					};
				}

				// Token: 0x040001F7 RID: 503
				[ReadOnly]
				private LambdaParameterValueProvider_Entity forParameter_e;

				// Token: 0x040001F8 RID: 504
				private LambdaParameterValueProvider_IComponentData<CTableModifier> forParameter_mod;

				// Token: 0x020000E1 RID: 225
				public struct Runtimes
				{
					// Token: 0x040001F9 RID: 505
					public LambdaParameterValueProvider_Entity.Runtime runtime_e;

					// Token: 0x040001FA RID: 506
					public LambdaParameterValueProvider_IComponentData<CTableModifier>.Runtime runtime_mod;
				}
			}
		}
	}
}
