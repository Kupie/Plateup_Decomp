using System;
using Kitchen.ShopBuilder;
using KitchenData;
using Unity.Collections;
using Unity.Collections.LowLevel.Unsafe;
using Unity.Entities;
using Unity.Entities.CodeGeneratedJobForEach;
using Unity.Profiling;
using UnityEngine;

namespace Kitchen
{
	// Token: 0x0200022D RID: 557
	public class DeskIterateBlueprint : GameSystemBase
	{
		// Token: 0x060005E4 RID: 1508 RVA: 0x00018AC5 File Offset: 0x00016CC5
		protected override void Initialise()
		{
			base.Initialise();
			this.Options = base.GetEntityQuery(new ComponentType[] { typeof(CShopBuilderOption) });
		}

		// Token: 0x060005E5 RID: 1509 RVA: 0x00018AF8 File Offset: 0x00016CF8
		protected override void OnUpdate()
		{
			DeskIterateBlueprint.<>c__DisplayClass3_0 CS$<>8__locals1 = default(DeskIterateBlueprint.<>c__DisplayClass3_0);
			if (this.Query.IsEmpty)
			{
				return;
			}
			CS$<>8__locals1.options = this.Options.ToComponentDataArray<CShopBuilderOption>(Allocator.TempJob);
			try
			{
				CS$<>8__locals1.time = base.GetOrDefault<STime>();
				CS$<>8__locals1.options.ShuffleInPlace<CShopBuilderOption>();
				CS$<>8__locals1.has_desk_nerfs = base.HasStatus(RestaurantStatus.HeatWorseDesks);
				ForEachLambdaJobDescription entities = base.Entities;
				DeskIterateBlueprint.<>c__DisplayClass_OnUpdate_LambdaJob0 <>c__DisplayClass_OnUpdate_LambdaJob = default(DeskIterateBlueprint.<>c__DisplayClass_OnUpdate_LambdaJob0);
				<>c__DisplayClass_OnUpdate_LambdaJob.ScheduleTimeInitialize(this, ref CS$<>8__locals1);
				base.CompleteDependency();
				EntityQuery entityQuery = this.<>OnUpdate_LambdaJob0_entityQuery;
				InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst = DeskIterateBlueprint.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst;
				this.<>OnUpdate_LambdaJob0_profilerMarker.Begin();
				try
				{
					InternalCompilerInterface.RunJobChunk<DeskIterateBlueprint.<>c__DisplayClass_OnUpdate_LambdaJob0>(ref <>c__DisplayClass_OnUpdate_LambdaJob, entityQuery, s_RunWithoutJobSystemDelegateFieldNoBurst);
				}
				finally
				{
					this.<>OnUpdate_LambdaJob0_profilerMarker.End();
				}
				<>c__DisplayClass_OnUpdate_LambdaJob.WriteToDisplayClass(ref CS$<>8__locals1);
			}
			finally
			{
				((IDisposable)CS$<>8__locals1.options).Dispose();
			}
		}

		// Token: 0x060005E7 RID: 1511 RVA: 0x00018C1C File Offset: 0x00016E1C
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
			this.<>OnUpdate_LambdaJob0_entityQuery = DeskIterateBlueprint.<>GetEntityQuery_ForOnUpdate_LambdaJob0_From(this);
			this.Query = this.<>OnUpdate_LambdaJob0_entityQuery;
			DeskIterateBlueprint.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst = new InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate(DeskIterateBlueprint.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem);
			this.<>OnUpdate_LambdaJob0_profilerMarker = new ProfilerMarker("OnUpdate_LambdaJob0");
		}

		// Token: 0x060005E8 RID: 1512 RVA: 0x00018C68 File Offset: 0x00016E68
		public static EntityQuery <>GetEntityQuery_ForOnUpdate_LambdaJob0_From(ComponentSystemBase componentSystem)
		{
			EntityQueryDesc[] array = new EntityQueryDesc[1];
			EntityQueryDesc entityQueryDesc = new EntityQueryDesc();
			array[0] = entityQueryDesc;
			entityQueryDesc.All = new ComponentType[]
			{
				ComponentType.ReadWrite<CApplianceDeskIterate>(),
				ComponentType.ReadWrite<CGrantsExtraBlueprint>()
			};
			return componentSystem.GetEntityQuery(array);
		}

		// Token: 0x0400051E RID: 1310
		public EntityQuery Options;

		// Token: 0x0400051F RID: 1311
		private EntityQuery Query;

		// Token: 0x04000520 RID: 1312
		private EntityQuery <>OnUpdate_LambdaJob0_entityQuery;

		// Token: 0x04000521 RID: 1313
		private ProfilerMarker <>OnUpdate_LambdaJob0_profilerMarker;

		// Token: 0x0200022F RID: 559
		[DOTSCompilerGenerated]
		private struct <>c__DisplayClass_OnUpdate_LambdaJob0 : IJobChunk
		{
			// Token: 0x060005EB RID: 1515 RVA: 0x00018CF0 File Offset: 0x00016EF0
			internal void OriginalLambdaBody(Entity e, ref CApplianceDeskIterate desk, ref CGrantsExtraBlueprint bp)
			{
				if (desk.RequestUpdate)
				{
					desk.RequestUpdate = false;
					int num = global::UnityEngine.Random.Range(0, this.options.Length);
					CShopBuilderOption cshopBuilderOption = default(CShopBuilderOption);
					for (int i = 0; i < this.options.Length; i++)
					{
						int num2 = (i + num + this.options.Length) % this.options.Length;
						cshopBuilderOption = this.options[num2];
						if (cshopBuilderOption.IsSuitableForDesk())
						{
							break;
						}
					}
					if (cshopBuilderOption.Appliance == 0)
					{
						return;
					}
					bp.ID = cshopBuilderOption.Appliance;
					bp.CanBeDuplicated = true;
					float num3 = (this.has_desk_nerfs ? global::UnityEngine.Random.Range(0.1f, 3f) : global::UnityEngine.Random.Range(0.75f, 1.25f));
					desk.AverageTime = 10f;
					desk.NextUpdateTime = this.time.TimeOfDayUnbounded + num3 * desk.AverageTime / this.time.DayLength;
				}
			}

			// Token: 0x060005EC RID: 1516 RVA: 0x00018DE9 File Offset: 0x00016FE9
			public void ReadFromDisplayClass(ref DeskIterateBlueprint.<>c__DisplayClass3_0 displayClass)
			{
				this.options = displayClass.options;
				this.has_desk_nerfs = displayClass.has_desk_nerfs;
				this.time = displayClass.time;
			}

			// Token: 0x060005ED RID: 1517 RVA: 0x00018E0F File Offset: 0x0001700F
			public void WriteToDisplayClass(ref DeskIterateBlueprint.<>c__DisplayClass3_0 displayClass)
			{
				displayClass.options = this.options;
				displayClass.has_desk_nerfs = this.has_desk_nerfs;
				displayClass.time = this.time;
			}

			// Token: 0x060005EE RID: 1518 RVA: 0x00018E38 File Offset: 0x00017038
			public unsafe void Execute(ArchetypeChunk chunk, int chunkIndex, int firstEntityIndex)
			{
				DeskIterateBlueprint.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes = this._lambdaParameterValueProviders.PrepareToExecuteOnEntitiesInMethod(ref chunk, chunkIndex, firstEntityIndex);
				this._runtimes = &runtimes;
				this.IterateEntities(ref chunk, ref *this._runtimes);
			}

			// Token: 0x060005EF RID: 1519 RVA: 0x00018E7C File Offset: 0x0001707C
			public unsafe void IterateEntities(ref ArchetypeChunk chunk, ref DeskIterateBlueprint.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes)
			{
				int count = chunk.Count;
				for (int i = 0; i < count; i++)
				{
					this.OriginalLambdaBody(*runtimes.runtime_e.For(i), runtimes.runtime_desk.For(i), runtimes.runtime_bp.For(i));
				}
			}

			// Token: 0x060005F0 RID: 1520 RVA: 0x00018EEF File Offset: 0x000170EF
			public void ScheduleTimeInitialize(DeskIterateBlueprint componentSystem, ref DeskIterateBlueprint.<>c__DisplayClass3_0 displayClass)
			{
				this._lambdaParameterValueProviders.ScheduleTimeInitialize(componentSystem);
				this.ReadFromDisplayClass(ref displayClass);
			}

			// Token: 0x060005F1 RID: 1521 RVA: 0x00018F08 File Offset: 0x00017108
			public unsafe static void RunWithoutJobSystem(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
			{
				ref DeskIterateBlueprint.<>c__DisplayClass_OnUpdate_LambdaJob0 ptr = ref UnsafeUtility.AsRef<DeskIterateBlueprint.<>c__DisplayClass_OnUpdate_LambdaJob0>(jobData);
				(ref ptr).RunWithoutJobs(ref *archetypeChunkIterator);
			}

			// Token: 0x04000525 RID: 1317
			public NativeArray<CShopBuilderOption> options;

			// Token: 0x04000526 RID: 1318
			public bool has_desk_nerfs;

			// Token: 0x04000527 RID: 1319
			public STime time;

			// Token: 0x04000528 RID: 1320
			private DeskIterateBlueprint.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders _lambdaParameterValueProviders;

			// Token: 0x04000529 RID: 1321
			[NativeDisableUnsafePtrRestriction]
			private unsafe DeskIterateBlueprint.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes* _runtimes;

			// Token: 0x0400052A RID: 1322
			static InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst;

			// Token: 0x02000230 RID: 560
			private struct LambdaParameterValueProviders
			{
				// Token: 0x060005F2 RID: 1522 RVA: 0x00018F29 File Offset: 0x00017129
				public void ScheduleTimeInitialize(DeskIterateBlueprint componentSystem)
				{
					this.forParameter_e.ScheduleTimeInitialize(componentSystem, true);
					this.forParameter_desk.ScheduleTimeInitialize(componentSystem, false);
					this.forParameter_bp.ScheduleTimeInitialize(componentSystem, false);
				}

				// Token: 0x060005F3 RID: 1523 RVA: 0x00018F54 File Offset: 0x00017154
				public DeskIterateBlueprint.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes PrepareToExecuteOnEntitiesInMethod(ref ArchetypeChunk p0, int p1, int p2)
				{
					return new DeskIterateBlueprint.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes
					{
						runtime_e = this.forParameter_e.PrepareToExecuteOnEntitiesIn(ref p0),
						runtime_desk = this.forParameter_desk.PrepareToExecuteOnEntitiesIn(ref p0),
						runtime_bp = this.forParameter_bp.PrepareToExecuteOnEntitiesIn(ref p0)
					};
				}

				// Token: 0x0400052B RID: 1323
				[ReadOnly]
				private LambdaParameterValueProvider_Entity forParameter_e;

				// Token: 0x0400052C RID: 1324
				private LambdaParameterValueProvider_IComponentData<CApplianceDeskIterate> forParameter_desk;

				// Token: 0x0400052D RID: 1325
				private LambdaParameterValueProvider_IComponentData<CGrantsExtraBlueprint> forParameter_bp;

				// Token: 0x02000231 RID: 561
				public struct Runtimes
				{
					// Token: 0x0400052E RID: 1326
					public LambdaParameterValueProvider_Entity.Runtime runtime_e;

					// Token: 0x0400052F RID: 1327
					public LambdaParameterValueProvider_IComponentData<CApplianceDeskIterate>.Runtime runtime_desk;

					// Token: 0x04000530 RID: 1328
					public LambdaParameterValueProvider_IComponentData<CGrantsExtraBlueprint>.Runtime runtime_bp;
				}
			}
		}
	}
}
