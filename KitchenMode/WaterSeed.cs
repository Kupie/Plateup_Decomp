using System;
using System.Collections.Generic;
using System.Linq;
using KitchenData;
using Unity.Collections;
using Unity.Collections.LowLevel.Unsafe;
using Unity.Entities;
using Unity.Entities.CodeGeneratedJobForEach;
using Unity.Profiling;
using UnityEngine;

namespace Kitchen
{
	// Token: 0x02000560 RID: 1376
	public class WaterSeed : GenericSystemBase
	{
		// Token: 0x06000FBC RID: 4028 RVA: 0x00043138 File Offset: 0x00041338
		protected override void OnUpdate()
		{
			WaterSeed.<>c__DisplayClass1_0 CS$<>8__locals1 = default(WaterSeed.<>c__DisplayClass1_0);
			CS$<>8__locals1.<>4__this = this;
			CS$<>8__locals1.ctx = EntityContext.WithTemporaryBuffer(base.EntityManager);
			try
			{
				SWaterLevel orDefault = base.GetOrDefault<SWaterLevel>();
				CS$<>8__locals1.can_water = orDefault.Water >= GreenhouseHelpers.PerWatering;
				CS$<>8__locals1.spent_water = 0;
				ForEachLambdaJobDescription entities = base.Entities;
				WaterSeed.<>c__DisplayClass_OnUpdate_LambdaJob0 <>c__DisplayClass_OnUpdate_LambdaJob = default(WaterSeed.<>c__DisplayClass_OnUpdate_LambdaJob0);
				<>c__DisplayClass_OnUpdate_LambdaJob.ScheduleTimeInitialize(this, ref CS$<>8__locals1);
				base.CompleteDependency();
				EntityQuery entityQuery = this.<>OnUpdate_LambdaJob0_entityQuery;
				InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst = WaterSeed.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst;
				this.<>OnUpdate_LambdaJob0_profilerMarker.Begin();
				try
				{
					InternalCompilerInterface.RunJobChunk<WaterSeed.<>c__DisplayClass_OnUpdate_LambdaJob0>(ref <>c__DisplayClass_OnUpdate_LambdaJob, entityQuery, s_RunWithoutJobSystemDelegateFieldNoBurst);
				}
				finally
				{
					this.<>OnUpdate_LambdaJob0_profilerMarker.End();
				}
				<>c__DisplayClass_OnUpdate_LambdaJob.WriteToDisplayClass(ref CS$<>8__locals1);
				if (CS$<>8__locals1.spent_water != 0)
				{
					orDefault.Increase(-CS$<>8__locals1.spent_water);
					CS$<>8__locals1.ctx.Ensure<SWaterLevel>(orDefault, true);
					base.Set<CRequestSave>(base.EntityManager.CreateEntity(new ComponentType[] { typeof(CRequestSave) }), new CRequestSave
					{
						SaveType = SaveType.Auto
					});
				}
			}
			finally
			{
				((IDisposable)CS$<>8__locals1.ctx).Dispose();
			}
		}

		// Token: 0x06000FBD RID: 4029 RVA: 0x00043300 File Offset: 0x00041500
		protected Appliance FindGrownPlant()
		{
			List<Plant> list = (from s in base.Data.Get<Plant>()
				where !s.IsSeedling
				select s).ToList<Plant>();
			list.ShuffleInPlace<Plant>();
			using (List<Plant>.Enumerator enumerator = list.GetEnumerator())
			{
				if (enumerator.MoveNext())
				{
					return enumerator.Current;
				}
			}
			return null;
		}

		// Token: 0x06000FBF RID: 4031 RVA: 0x00043388 File Offset: 0x00041588
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
			this.<>OnUpdate_LambdaJob0_entityQuery = WaterSeed.<>GetEntityQuery_ForOnUpdate_LambdaJob0_From(this);
			WaterSeed.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst = new InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate(WaterSeed.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem);
			this.<>OnUpdate_LambdaJob0_profilerMarker = new ProfilerMarker("OnUpdate_LambdaJob0");
		}

		// Token: 0x06000FC0 RID: 4032 RVA: 0x000433C0 File Offset: 0x000415C0
		public static EntityQuery <>GetEntityQuery_ForOnUpdate_LambdaJob0_From(ComponentSystemBase componentSystem)
		{
			EntityQueryDesc[] array = new EntityQueryDesc[1];
			EntityQueryDesc entityQueryDesc = new EntityQueryDesc();
			array[0] = entityQueryDesc;
			entityQueryDesc.All = new ComponentType[]
			{
				ComponentType.ReadWrite<CDisplayDuration>(),
				ComponentType.ReadOnly<CTakesDuration>(),
				ComponentType.ReadOnly<CItemHolder>(),
				ComponentType.ReadOnly<WaterSeed.CWaterSeedAfterDuration>()
			};
			return componentSystem.GetEntityQuery(array);
		}

		// Token: 0x04000F03 RID: 3843
		private EntityQuery <>OnUpdate_LambdaJob0_entityQuery;

		// Token: 0x04000F04 RID: 3844
		private ProfilerMarker <>OnUpdate_LambdaJob0_profilerMarker;

		// Token: 0x02000561 RID: 1377
		public struct CWaterSeedAfterDuration : IApplianceProperty, IAttachableProperty, IComponentData
		{
		}

		// Token: 0x02000564 RID: 1380
		[DOTSCompilerGenerated]
		private struct <>c__DisplayClass_OnUpdate_LambdaJob0 : IJobChunk
		{
			// Token: 0x06000FC7 RID: 4039 RVA: 0x0004349C File Offset: 0x0004169C
			internal void OriginalLambdaBody(Entity nursery_entity, ref CDisplayDuration display, in CTakesDuration duration, in CItemHolder holder, in WaterSeed.CWaterSeedAfterDuration nursery)
			{
				CSeedling cseedling;
				bool flag = this.<>4__this.Require<CSeedling>(holder.HeldItem, out cseedling);
				if (!this.can_water || !flag)
				{
					display.ShowWhenEmpty = false;
					return;
				}
				display.ShowWhenEmpty = true;
				if (!duration.Active || duration.Remaining > 0f)
				{
					return;
				}
				this.spent_water += GreenhouseHelpers.PerWatering;
				if (cseedling.Stage >= GreenhouseHelpers.SeedlingMaxStage - 1)
				{
					Appliance appliance = this.<>4__this.FindGrownPlant();
					Entity entity = this.ctx.CreateEntity();
					this.ctx.Set<CUpgrade>(entity, new CUpgrade
					{
						ID = appliance.ID
					});
					this.ctx.Add<CPersistThroughSceneChanges>(entity);
					CModifiers cmodifiers = default(CModifiers);
					Appliance appliance2;
					CPlantAssignRandomAppliance cplantAssignRandomAppliance;
					if (GameData.Main.TryGet<Appliance>(appliance.ID, out appliance2, false) && appliance2.GetProperty<CPlantAssignRandomAppliance>(out cplantAssignRandomAppliance))
					{
						List<Appliance> list = (from a in GameData.Main.Get<Appliance>()
							where a.IsPurchasable && !a.SellOnlyAsDuplicate && !a.SellOnlyAsUnique
							select a).ToList<Appliance>();
						list.ShuffleInPlace<Appliance>();
						if (list.Count > 0)
						{
							cmodifiers.Modifiers.Add(list.First<Appliance>().ID);
						}
					}
					this.ctx.Set<CModifiers>(entity, cmodifiers);
					this.ctx.UpdateHolder(entity, nursery_entity);
					this.ctx.Destroy(holder.HeldItem);
					return;
				}
				CPlant cplant;
				if (cseedling.HasCompost && this.<>4__this.Require<CPlant>(holder.HeldItem, out cplant))
				{
					cplant.Strength = Mathf.Max(cplant.Strength.Power, PlantStrength.Random.Power);
				}
				cseedling.Stage++;
				cseedling.HasCompost = false;
				this.ctx.Set<CSeedling>(holder.HeldItem, cseedling);
			}

			// Token: 0x06000FC8 RID: 4040 RVA: 0x00043679 File Offset: 0x00041879
			public void ReadFromDisplayClass(ref WaterSeed.<>c__DisplayClass1_0 displayClass)
			{
				this.<>4__this = displayClass.<>4__this;
				this.can_water = displayClass.can_water;
				this.spent_water = displayClass.spent_water;
				this.ctx = displayClass.ctx;
			}

			// Token: 0x06000FC9 RID: 4041 RVA: 0x000436AB File Offset: 0x000418AB
			public void WriteToDisplayClass(ref WaterSeed.<>c__DisplayClass1_0 displayClass)
			{
				displayClass.<>4__this = this.<>4__this;
				displayClass.can_water = this.can_water;
				displayClass.spent_water = this.spent_water;
				displayClass.ctx = this.ctx;
			}

			// Token: 0x06000FCA RID: 4042 RVA: 0x000436E0 File Offset: 0x000418E0
			public unsafe void Execute(ArchetypeChunk chunk, int chunkIndex, int firstEntityIndex)
			{
				WaterSeed.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes = this._lambdaParameterValueProviders.PrepareToExecuteOnEntitiesInMethod(ref chunk, chunkIndex, firstEntityIndex);
				this._runtimes = &runtimes;
				this.IterateEntities(ref chunk, ref *this._runtimes);
			}

			// Token: 0x06000FCB RID: 4043 RVA: 0x00043724 File Offset: 0x00041924
			public unsafe void IterateEntities(ref ArchetypeChunk chunk, ref WaterSeed.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes)
			{
				int count = chunk.Count;
				for (int i = 0; i < count; i++)
				{
					Entity entity = *runtimes.runtime_nursery_entity.For(i);
					ref CDisplayDuration ptr = ref runtimes.runtime_display.For(i);
					ref CTakesDuration ptr2 = ref runtimes.runtime_duration.For(i);
					ref CItemHolder ptr3 = ref runtimes.runtime_holder.For(i);
					WaterSeed.CWaterSeedAfterDuration cwaterSeedAfterDuration = runtimes.runtime_nursery.For(i);
					this.OriginalLambdaBody(entity, ref ptr, in ptr2, in ptr3, in cwaterSeedAfterDuration);
				}
			}

			// Token: 0x06000FCC RID: 4044 RVA: 0x000437BD File Offset: 0x000419BD
			public void ScheduleTimeInitialize(WaterSeed componentSystem, ref WaterSeed.<>c__DisplayClass1_0 displayClass)
			{
				this._lambdaParameterValueProviders.ScheduleTimeInitialize(componentSystem);
				this.ReadFromDisplayClass(ref displayClass);
			}

			// Token: 0x06000FCD RID: 4045 RVA: 0x000437D8 File Offset: 0x000419D8
			public unsafe static void RunWithoutJobSystem(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
			{
				ref WaterSeed.<>c__DisplayClass_OnUpdate_LambdaJob0 ptr = ref UnsafeUtility.AsRef<WaterSeed.<>c__DisplayClass_OnUpdate_LambdaJob0>(jobData);
				(ref ptr).RunWithoutJobs(ref *archetypeChunkIterator);
			}

			// Token: 0x04000F0C RID: 3852
			public WaterSeed <>4__this;

			// Token: 0x04000F0D RID: 3853
			public bool can_water;

			// Token: 0x04000F0E RID: 3854
			public int spent_water;

			// Token: 0x04000F0F RID: 3855
			public EntityContext ctx;

			// Token: 0x04000F10 RID: 3856
			private WaterSeed.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders _lambdaParameterValueProviders;

			// Token: 0x04000F11 RID: 3857
			[NativeDisableUnsafePtrRestriction]
			private unsafe WaterSeed.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes* _runtimes;

			// Token: 0x04000F12 RID: 3858
			static InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst;

			// Token: 0x02000565 RID: 1381
			private struct LambdaParameterValueProviders
			{
				// Token: 0x06000FCE RID: 4046 RVA: 0x000437FC File Offset: 0x000419FC
				public void ScheduleTimeInitialize(WaterSeed componentSystem)
				{
					this.forParameter_nursery_entity.ScheduleTimeInitialize(componentSystem, true);
					this.forParameter_display.ScheduleTimeInitialize(componentSystem, false);
					this.forParameter_duration.ScheduleTimeInitialize(componentSystem, true);
					this.forParameter_holder.ScheduleTimeInitialize(componentSystem, true);
					this.forParameter_nursery.ScheduleTimeInitialize(componentSystem, true);
				}

				// Token: 0x06000FCF RID: 4047 RVA: 0x0004384C File Offset: 0x00041A4C
				public WaterSeed.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes PrepareToExecuteOnEntitiesInMethod(ref ArchetypeChunk p0, int p1, int p2)
				{
					return new WaterSeed.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes
					{
						runtime_nursery_entity = this.forParameter_nursery_entity.PrepareToExecuteOnEntitiesIn(ref p0),
						runtime_display = this.forParameter_display.PrepareToExecuteOnEntitiesIn(ref p0),
						runtime_duration = this.forParameter_duration.PrepareToExecuteOnEntitiesIn(ref p0),
						runtime_holder = this.forParameter_holder.PrepareToExecuteOnEntitiesIn(ref p0),
						runtime_nursery = this.forParameter_nursery.PrepareToExecuteOnEntitiesIn(ref p0)
					};
				}

				// Token: 0x04000F13 RID: 3859
				[ReadOnly]
				private LambdaParameterValueProvider_Entity forParameter_nursery_entity;

				// Token: 0x04000F14 RID: 3860
				private LambdaParameterValueProvider_IComponentData<CDisplayDuration> forParameter_display;

				// Token: 0x04000F15 RID: 3861
				[ReadOnly]
				private LambdaParameterValueProvider_IComponentData<CTakesDuration> forParameter_duration;

				// Token: 0x04000F16 RID: 3862
				[ReadOnly]
				private LambdaParameterValueProvider_IComponentData<CItemHolder> forParameter_holder;

				// Token: 0x04000F17 RID: 3863
				[ReadOnly]
				private LambdaParameterValueProvider_IComponentData_Tag<WaterSeed.CWaterSeedAfterDuration> forParameter_nursery;

				// Token: 0x02000566 RID: 1382
				public struct Runtimes
				{
					// Token: 0x04000F18 RID: 3864
					public LambdaParameterValueProvider_Entity.Runtime runtime_nursery_entity;

					// Token: 0x04000F19 RID: 3865
					public LambdaParameterValueProvider_IComponentData<CDisplayDuration>.Runtime runtime_display;

					// Token: 0x04000F1A RID: 3866
					public LambdaParameterValueProvider_IComponentData<CTakesDuration>.Runtime runtime_duration;

					// Token: 0x04000F1B RID: 3867
					public LambdaParameterValueProvider_IComponentData<CItemHolder>.Runtime runtime_holder;

					// Token: 0x04000F1C RID: 3868
					public LambdaParameterValueProvider_IComponentData_Tag<WaterSeed.CWaterSeedAfterDuration>.Runtime runtime_nursery;
				}
			}
		}
	}
}
