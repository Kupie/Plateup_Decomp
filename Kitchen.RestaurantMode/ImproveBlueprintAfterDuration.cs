using System;
using KitchenData;
using Unity.Burst;
using Unity.Collections;
using Unity.Collections.LowLevel.Unsafe;
using Unity.Entities;
using Unity.Entities.CodeGeneratedJobForEach;
using Unity.Profiling;
using UnityEngine;

namespace Kitchen
{
	// Token: 0x02000159 RID: 345
	public class ImproveBlueprintAfterDuration : GameSystemBase
	{
		// Token: 0x06000479 RID: 1145 RVA: 0x00014948 File Offset: 0x00012B48
		protected override void Initialise()
		{
			base.Initialise();
			this.Discounts = base.GetEntityQuery(new ComponentType[] { typeof(CGrantsShopDiscount) });
			base.RequireForUpdate(base.GetEntityQuery(new ComponentType[] { typeof(CDeskTarget) }));
		}

		// Token: 0x0600047A RID: 1146 RVA: 0x000149AC File Offset: 0x00012BAC
		protected override void OnUpdate()
		{
			ImproveBlueprintAfterDuration.<>c__DisplayClass2_0 CS$<>8__locals1 = default(ImproveBlueprintAfterDuration.<>c__DisplayClass2_0);
			CS$<>8__locals1.<>4__this = this;
			CS$<>8__locals1.ecb = base.GetCommandBuffer(ECB.End);
			CS$<>8__locals1.ctx = new EntityContext(base.EntityManager, CS$<>8__locals1.ecb);
			using (NativeArray<CGrantsShopDiscount> nativeArray = this.Discounts.ToComponentDataArray<CGrantsShopDiscount>(Allocator.Temp))
			{
				CS$<>8__locals1.discount = 1f;
				foreach (CGrantsShopDiscount cgrantsShopDiscount in nativeArray)
				{
					CS$<>8__locals1.discount *= 1f - cgrantsShopDiscount.Amount;
				}
				CS$<>8__locals1.has_desk_nerfs = base.HasStatus(RestaurantStatus.HeatWorseDesks);
				ForEachLambdaJobDescription entities = base.Entities;
				ImproveBlueprintAfterDuration.<>c__DisplayClass_OnUpdate_LambdaJob0 <>c__DisplayClass_OnUpdate_LambdaJob = default(ImproveBlueprintAfterDuration.<>c__DisplayClass_OnUpdate_LambdaJob0);
				<>c__DisplayClass_OnUpdate_LambdaJob.ScheduleTimeInitialize(this, ref CS$<>8__locals1);
				base.CompleteDependency();
				EntityQuery entityQuery = this.<>OnUpdate_LambdaJob0_entityQuery;
				InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst = ImproveBlueprintAfterDuration.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst;
				this.<>OnUpdate_LambdaJob0_profilerMarker.Begin();
				try
				{
					InternalCompilerInterface.RunJobChunk<ImproveBlueprintAfterDuration.<>c__DisplayClass_OnUpdate_LambdaJob0>(ref <>c__DisplayClass_OnUpdate_LambdaJob, entityQuery, s_RunWithoutJobSystemDelegateFieldNoBurst);
				}
				finally
				{
					this.<>OnUpdate_LambdaJob0_profilerMarker.End();
				}
				<>c__DisplayClass_OnUpdate_LambdaJob.WriteToDisplayClass(ref CS$<>8__locals1);
			}
		}

		// Token: 0x0600047C RID: 1148 RVA: 0x00014B54 File Offset: 0x00012D54
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
			this.<>OnUpdate_LambdaJob0_entityQuery = ImproveBlueprintAfterDuration.<>GetEntityQuery_ForOnUpdate_LambdaJob0_From(this);
			ImproveBlueprintAfterDuration.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst = new InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate(ImproveBlueprintAfterDuration.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem);
			this.<>OnUpdate_LambdaJob0_profilerMarker = new ProfilerMarker("OnUpdate_LambdaJob0");
		}

		// Token: 0x0600047D RID: 1149 RVA: 0x00014B8C File Offset: 0x00012D8C
		public static EntityQuery <>GetEntityQuery_ForOnUpdate_LambdaJob0_From(ComponentSystemBase componentSystem)
		{
			EntityQueryDesc[] array = new EntityQueryDesc[1];
			EntityQueryDesc entityQueryDesc = new EntityQueryDesc();
			array[0] = entityQueryDesc;
			entityQueryDesc.All = new ComponentType[]
			{
				ComponentType.ReadWrite<CDeskTarget>(),
				ComponentType.ReadWrite<CTakesDuration>()
			};
			entityQueryDesc.None = new ComponentType[] { ComponentType.ReadWrite<CPreventUse>() };
			return componentSystem.GetEntityQuery(array);
		}

		// Token: 0x04000334 RID: 820
		private EntityQuery Discounts;

		// Token: 0x04000335 RID: 821
		private EntityQuery <>OnUpdate_LambdaJob0_entityQuery;

		// Token: 0x04000336 RID: 822
		private ProfilerMarker <>OnUpdate_LambdaJob0_profilerMarker;

		// Token: 0x0200015B RID: 347
		[DOTSCompilerGenerated]
		private struct <>c__DisplayClass_OnUpdate_LambdaJob0 : IJobChunk
		{
			// Token: 0x06000480 RID: 1152 RVA: 0x00014C38 File Offset: 0x00012E38
			internal void OriginalLambdaBody(Entity desk, ref CDeskTarget target, ref CTakesDuration duration)
			{
				if (!duration.Active || duration.Remaining > 0f)
				{
					return;
				}
				CBlueprintStore cblueprintStore;
				if (!this.<>4__this.Require<CBlueprintStore>(target.Target, out cblueprintStore))
				{
					return;
				}
				if (!cblueprintStore.InUse)
				{
					return;
				}
				Appliance appliance;
				if (!this.<>4__this.Data.TryGet<Appliance>(cblueprintStore.ApplianceID, out appliance, false))
				{
					return;
				}
				CModifyBlueprintStoreAfterDuration cmodifyBlueprintStoreAfterDuration;
				if (this.<>4__this.Require<CModifyBlueprintStoreAfterDuration>(desk, out cmodifyBlueprintStoreAfterDuration))
				{
					if (cmodifyBlueprintStoreAfterDuration.PerformUpgrade && appliance.HasUpgrades && !cblueprintStore.HasBeenUpgraded)
					{
						Appliance appliance2 = appliance.Upgrades.Random<Appliance>();
						cblueprintStore.Price = Mathf.CeilToInt((float)appliance2.PurchaseCost * this.discount);
						if (cblueprintStore.HasBeenMadeFree)
						{
							cblueprintStore.Price = Mathf.CeilToInt((float)cblueprintStore.Price / 2f);
						}
						cblueprintStore.ApplianceID = appliance2.ID;
						cblueprintStore.BlueprintID = AssetReference.Blueprint;
						cblueprintStore.HasBeenUpgraded = true;
					}
					if (cmodifyBlueprintStoreAfterDuration.PerformCopy)
					{
						if (this.has_desk_nerfs)
						{
							this.ctx.Add<CBlueprintStoreOriginalIsCopy>(target.Target);
						}
						cblueprintStore.HasBeenCopied = true;
					}
					if (cmodifyBlueprintStoreAfterDuration.MakeFree)
					{
						cblueprintStore.Price = Mathf.CeilToInt((float)cblueprintStore.Price / 2f);
						if (this.has_desk_nerfs)
						{
							int purchaseCost = GameData.Main.Get<Appliance>(cblueprintStore.ApplianceID).PurchaseCost;
							cblueprintStore.Price = Mathf.CeilToInt(Mathf.Max((float)cblueprintStore.Price, (float)purchaseCost / 2f / 2f));
						}
						cblueprintStore.HasBeenMadeFree = true;
					}
				}
				if (this.<>4__this.Has<CEnchantBlueprintAfterDuration>(desk) && appliance.HasEnchantments && !cblueprintStore.HasBeenUpgraded)
				{
					Appliance appliance3 = appliance.Enchantments.Random<Appliance>();
					cblueprintStore.Price = Mathf.CeilToInt((float)appliance3.PurchaseCost * this.discount);
					if (cblueprintStore.HasBeenMadeFree)
					{
						cblueprintStore.Price = Mathf.CeilToInt((float)cblueprintStore.Price / 2f);
					}
					cblueprintStore.ApplianceID = appliance3.ID;
					cblueprintStore.BlueprintID = AssetReference.Blueprint;
					cblueprintStore.HasBeenUpgraded = true;
				}
				CCabinetModifier ccabinetModifier;
				if (this.<>4__this.Require<CCabinetModifier>(target.Target, out ccabinetModifier) && ccabinetModifier.DisablesDeskAfterImprovement)
				{
					this.ecb.AddComponent<CIsBroken>(desk);
				}
				this._ComponentDataFromEntity_CBlueprintStore_0[target.Target] = cblueprintStore;
				target.Target = default(Entity);
			}

			// Token: 0x06000481 RID: 1153 RVA: 0x00014E9B File Offset: 0x0001309B
			public void ReadFromDisplayClass(ref ImproveBlueprintAfterDuration.<>c__DisplayClass2_0 displayClass)
			{
				this.<>4__this = displayClass.<>4__this;
				this.discount = displayClass.discount;
				this.has_desk_nerfs = displayClass.has_desk_nerfs;
				this.ctx = displayClass.ctx;
				this.ecb = displayClass.ecb;
			}

			// Token: 0x06000482 RID: 1154 RVA: 0x00014ED9 File Offset: 0x000130D9
			public void WriteToDisplayClass(ref ImproveBlueprintAfterDuration.<>c__DisplayClass2_0 displayClass)
			{
				displayClass.<>4__this = this.<>4__this;
				displayClass.discount = this.discount;
				displayClass.has_desk_nerfs = this.has_desk_nerfs;
				displayClass.ctx = this.ctx;
				displayClass.ecb = this.ecb;
			}

			// Token: 0x06000483 RID: 1155 RVA: 0x00014F18 File Offset: 0x00013118
			public unsafe void Execute(ArchetypeChunk chunk, int chunkIndex, int firstEntityIndex)
			{
				ImproveBlueprintAfterDuration.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes = this._lambdaParameterValueProviders.PrepareToExecuteOnEntitiesInMethod(ref chunk, chunkIndex, firstEntityIndex);
				this._runtimes = &runtimes;
				this.IterateEntities(ref chunk, ref *this._runtimes);
			}

			// Token: 0x06000484 RID: 1156 RVA: 0x00014F5C File Offset: 0x0001315C
			public unsafe void IterateEntities(ref ArchetypeChunk chunk, ref ImproveBlueprintAfterDuration.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes)
			{
				int count = chunk.Count;
				for (int i = 0; i < count; i++)
				{
					this.OriginalLambdaBody(*runtimes.runtime_desk.For(i), runtimes.runtime_target.For(i), runtimes.runtime_duration.For(i));
				}
			}

			// Token: 0x06000485 RID: 1157 RVA: 0x00014FCF File Offset: 0x000131CF
			public void ScheduleTimeInitialize(ImproveBlueprintAfterDuration componentSystem, ref ImproveBlueprintAfterDuration.<>c__DisplayClass2_0 displayClass)
			{
				this._lambdaParameterValueProviders.ScheduleTimeInitialize(componentSystem);
				this.ReadFromDisplayClass(ref displayClass);
				this._ComponentDataFromEntity_CBlueprintStore_0 = componentSystem.GetComponentDataFromEntity<CBlueprintStore>(false);
			}

			// Token: 0x06000486 RID: 1158 RVA: 0x00014FF4 File Offset: 0x000131F4
			public unsafe static void RunWithoutJobSystem(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
			{
				ref ImproveBlueprintAfterDuration.<>c__DisplayClass_OnUpdate_LambdaJob0 ptr = ref UnsafeUtility.AsRef<ImproveBlueprintAfterDuration.<>c__DisplayClass_OnUpdate_LambdaJob0>(jobData);
				(ref ptr).RunWithoutJobs(ref *archetypeChunkIterator);
			}

			// Token: 0x0400033C RID: 828
			public ImproveBlueprintAfterDuration <>4__this;

			// Token: 0x0400033D RID: 829
			public float discount;

			// Token: 0x0400033E RID: 830
			public bool has_desk_nerfs;

			// Token: 0x0400033F RID: 831
			public EntityContext ctx;

			// Token: 0x04000340 RID: 832
			public EntityCommandBuffer ecb;

			// Token: 0x04000341 RID: 833
			[NoAlias]
			private ComponentDataFromEntity<CBlueprintStore> _ComponentDataFromEntity_CBlueprintStore_0;

			// Token: 0x04000342 RID: 834
			private ImproveBlueprintAfterDuration.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders _lambdaParameterValueProviders;

			// Token: 0x04000343 RID: 835
			[NativeDisableUnsafePtrRestriction]
			private unsafe ImproveBlueprintAfterDuration.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes* _runtimes;

			// Token: 0x04000344 RID: 836
			static InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst;

			// Token: 0x0200015C RID: 348
			private struct LambdaParameterValueProviders
			{
				// Token: 0x06000487 RID: 1159 RVA: 0x00015015 File Offset: 0x00013215
				public void ScheduleTimeInitialize(ImproveBlueprintAfterDuration componentSystem)
				{
					this.forParameter_desk.ScheduleTimeInitialize(componentSystem, true);
					this.forParameter_target.ScheduleTimeInitialize(componentSystem, false);
					this.forParameter_duration.ScheduleTimeInitialize(componentSystem, false);
				}

				// Token: 0x06000488 RID: 1160 RVA: 0x00015040 File Offset: 0x00013240
				public ImproveBlueprintAfterDuration.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes PrepareToExecuteOnEntitiesInMethod(ref ArchetypeChunk p0, int p1, int p2)
				{
					return new ImproveBlueprintAfterDuration.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes
					{
						runtime_desk = this.forParameter_desk.PrepareToExecuteOnEntitiesIn(ref p0),
						runtime_target = this.forParameter_target.PrepareToExecuteOnEntitiesIn(ref p0),
						runtime_duration = this.forParameter_duration.PrepareToExecuteOnEntitiesIn(ref p0)
					};
				}

				// Token: 0x04000345 RID: 837
				[ReadOnly]
				private LambdaParameterValueProvider_Entity forParameter_desk;

				// Token: 0x04000346 RID: 838
				private LambdaParameterValueProvider_IComponentData<CDeskTarget> forParameter_target;

				// Token: 0x04000347 RID: 839
				private LambdaParameterValueProvider_IComponentData<CTakesDuration> forParameter_duration;

				// Token: 0x0200015D RID: 349
				public struct Runtimes
				{
					// Token: 0x04000348 RID: 840
					public LambdaParameterValueProvider_Entity.Runtime runtime_desk;

					// Token: 0x04000349 RID: 841
					public LambdaParameterValueProvider_IComponentData<CDeskTarget>.Runtime runtime_target;

					// Token: 0x0400034A RID: 842
					public LambdaParameterValueProvider_IComponentData<CTakesDuration>.Runtime runtime_duration;
				}
			}
		}
	}
}
