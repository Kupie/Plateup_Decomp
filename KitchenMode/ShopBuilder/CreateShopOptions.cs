using System;
using KitchenData;
using Unity.Collections;
using Unity.Collections.LowLevel.Unsafe;
using Unity.Entities;
using Unity.Entities.CodeGeneratedJobForEach;
using Unity.Profiling;

namespace Kitchen.ShopBuilder
{
	// Token: 0x020006E4 RID: 1764
	[UpdateInGroup(typeof(ShopOptionGroup), OrderFirst = true)]
	public class CreateShopOptions : GenericSystemBase
	{
		// Token: 0x060013C5 RID: 5061 RVA: 0x00054E40 File Offset: 0x00053040
		protected override void Initialise()
		{
			base.Initialise();
			this.ShopBuilderOptions = base.GetEntityQuery(new ComponentType[] { typeof(CShopBuilderOption) });
		}

		// Token: 0x060013C6 RID: 5062 RVA: 0x00054E70 File Offset: 0x00053070
		protected override void OnDestroy()
		{
			base.OnDestroy();
			this.CachedApplianceInfo.Dispose();
		}

		// Token: 0x060013C7 RID: 5063 RVA: 0x00054E84 File Offset: 0x00053084
		protected override void OnUpdate()
		{
			if (this.ShopBuilderOptions.IsEmpty || base.Has<CreateShopOptions.SRequestRebuild>())
			{
				base.EntityManager.DestroyEntity(this.ShopBuilderOptions);
				base.Clear<CreateShopOptions.SRequestRebuild>();
				this.CreateOptions();
				this.CreateCache();
			}
			ForEachLambdaJobDescription entities = base.Entities;
			CreateShopOptions.<>c__DisplayClass_OnUpdate_LambdaJob0 <>c__DisplayClass_OnUpdate_LambdaJob = default(CreateShopOptions.<>c__DisplayClass_OnUpdate_LambdaJob0);
			<>c__DisplayClass_OnUpdate_LambdaJob.ScheduleTimeInitialize(this);
			base.CompleteDependency();
			EntityQuery entityQuery = this.<>OnUpdate_LambdaJob0_entityQuery;
			InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst = CreateShopOptions.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst;
			this.<>OnUpdate_LambdaJob0_profilerMarker.Begin();
			try
			{
				InternalCompilerInterface.RunJobChunk<CreateShopOptions.<>c__DisplayClass_OnUpdate_LambdaJob0>(ref <>c__DisplayClass_OnUpdate_LambdaJob, entityQuery, s_RunWithoutJobSystemDelegateFieldNoBurst);
			}
			finally
			{
				this.<>OnUpdate_LambdaJob0_profilerMarker.End();
			}
		}

		// Token: 0x060013C8 RID: 5064 RVA: 0x00054F60 File Offset: 0x00053160
		private void CreateCache()
		{
			this.CachedApplianceInfo.Clear();
			foreach (Appliance appliance in base.Data.Get<Appliance>())
			{
				int id = appliance.ID;
				ShopBuilderApplianceInfo shopBuilderApplianceInfo = default(ShopBuilderApplianceInfo);
				shopBuilderApplianceInfo.ID = appliance.ID;
				shopBuilderApplianceInfo.ShoppingTags = appliance.ShoppingTags;
				shopBuilderApplianceInfo.SellOnlyAsDuplicate = appliance.SellOnlyAsDuplicate;
				shopBuilderApplianceInfo.SellOnlyAsUnique = appliance.SellOnlyAsUnique;
				shopBuilderApplianceInfo.RequiresForShop = DataObjectList.FromList<Appliance>(appliance.RequiresForShop, (Appliance a) => a.ID);
				shopBuilderApplianceInfo.RequiresPhaseForShop = DataObjectList.FromList<MenuPhase>(appliance.RequiresPhaseForShop, (MenuPhase a) => (int)a);
				shopBuilderApplianceInfo.RequiresProcessForShop = DataObjectList.FromList<Process>(appliance.RequiresProcessForShop, (Process a) => a.ID);
				shopBuilderApplianceInfo.RequiresIngredientForShop = DataObjectList.FromList<Item>(appliance.RequiresIngredientForShop, (Item a) => a.ID);
				shopBuilderApplianceInfo.SellOnlyIfPlatesNeeded = appliance.SellOnlyIfPlatesNeeded;
				this.CachedApplianceInfo[id] = shopBuilderApplianceInfo;
			}
		}

		// Token: 0x060013C9 RID: 5065 RVA: 0x000550E8 File Offset: 0x000532E8
		private void CreateOptions()
		{
			Season season = Seasons.GetSeason();
			foreach (Appliance appliance in base.Data.Get<Appliance>())
			{
				if ((appliance.IsPurchasable || appliance.IsPurchasableAsUpgrade) && (appliance.RestrictedToSeason == Season.Normal || appliance.RestrictedToSeason == season))
				{
					this.AddOption(appliance);
				}
			}
		}

		// Token: 0x060013CA RID: 5066 RVA: 0x00055164 File Offset: 0x00053364
		private void AddOption(Appliance app)
		{
			Entity entity = base.EntityManager.CreateEntity(new ComponentType[] { typeof(CShopBuilderOption) });
			base.EntityManager.SetComponentData<CShopBuilderOption>(entity, new CShopBuilderOption(app));
		}

		// Token: 0x060013CB RID: 5067 RVA: 0x000551B1 File Offset: 0x000533B1
		public override void AfterLoading(SaveSystemType system_type)
		{
			base.Set<CreateShopOptions.SRequestRebuild>();
		}

		// Token: 0x060013CD RID: 5069 RVA: 0x000551D3 File Offset: 0x000533D3
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
			this.<>OnUpdate_LambdaJob0_entityQuery = CreateShopOptions.<>GetEntityQuery_ForOnUpdate_LambdaJob0_From(this);
			CreateShopOptions.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst = new InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate(CreateShopOptions.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem);
			this.<>OnUpdate_LambdaJob0_profilerMarker = new ProfilerMarker("OnUpdate_LambdaJob0");
		}

		// Token: 0x060013CE RID: 5070 RVA: 0x00055208 File Offset: 0x00053408
		public static EntityQuery <>GetEntityQuery_ForOnUpdate_LambdaJob0_From(ComponentSystemBase componentSystem)
		{
			EntityQueryDesc[] array = new EntityQueryDesc[1];
			EntityQueryDesc entityQueryDesc = new EntityQueryDesc();
			array[0] = entityQueryDesc;
			entityQueryDesc.All = new ComponentType[] { ComponentType.ReadWrite<CShopBuilderOption>() };
			return componentSystem.GetEntityQuery(array);
		}

		// Token: 0x040013AD RID: 5037
		private EntityQuery ShopBuilderOptions;

		// Token: 0x040013AE RID: 5038
		public NativeHashMap<int, ShopBuilderApplianceInfo> CachedApplianceInfo = new NativeHashMap<int, ShopBuilderApplianceInfo>(512, Allocator.Persistent);

		// Token: 0x040013AF RID: 5039
		private EntityQuery <>OnUpdate_LambdaJob0_entityQuery;

		// Token: 0x040013B0 RID: 5040
		private ProfilerMarker <>OnUpdate_LambdaJob0_profilerMarker;

		// Token: 0x020006E5 RID: 1765
		public struct SRequestRebuild : IComponentData
		{
		}

		// Token: 0x020006E7 RID: 1767
		[DOTSCompilerGenerated]
		private struct <>c__DisplayClass_OnUpdate_LambdaJob0 : IJobChunk
		{
			// Token: 0x060013D6 RID: 5078 RVA: 0x00055282 File Offset: 0x00053482
			internal void OriginalLambdaBody(Entity e, ref CShopBuilderOption option)
			{
				option.Staple = ShopStapleType.NonStaple;
				option.IsRemoved = false;
				option.FilteredBy = default(SystemReference);
			}

			// Token: 0x060013D7 RID: 5079 RVA: 0x000552A0 File Offset: 0x000534A0
			public unsafe void Execute(ArchetypeChunk chunk, int chunkIndex, int firstEntityIndex)
			{
				CreateShopOptions.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes = this._lambdaParameterValueProviders.PrepareToExecuteOnEntitiesInMethod(ref chunk, chunkIndex, firstEntityIndex);
				this._runtimes = &runtimes;
				this.IterateEntities(ref chunk, ref *this._runtimes);
			}

			// Token: 0x060013D8 RID: 5080 RVA: 0x000552E4 File Offset: 0x000534E4
			public unsafe void IterateEntities(ref ArchetypeChunk chunk, ref CreateShopOptions.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes)
			{
				int count = chunk.Count;
				for (int i = 0; i < count; i++)
				{
					this.OriginalLambdaBody(*runtimes.runtime_e.For(i), runtimes.runtime_option.For(i));
				}
			}

			// Token: 0x060013D9 RID: 5081 RVA: 0x00055348 File Offset: 0x00053548
			public void ScheduleTimeInitialize(CreateShopOptions componentSystem)
			{
				this._lambdaParameterValueProviders.ScheduleTimeInitialize(componentSystem);
			}

			// Token: 0x060013DA RID: 5082 RVA: 0x0005535C File Offset: 0x0005355C
			public unsafe static void RunWithoutJobSystem(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
			{
				ref CreateShopOptions.<>c__DisplayClass_OnUpdate_LambdaJob0 ptr = ref UnsafeUtility.AsRef<CreateShopOptions.<>c__DisplayClass_OnUpdate_LambdaJob0>(jobData);
				(ref ptr).RunWithoutJobs(ref *archetypeChunkIterator);
			}

			// Token: 0x040013B7 RID: 5047
			private CreateShopOptions.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders _lambdaParameterValueProviders;

			// Token: 0x040013B8 RID: 5048
			[NativeDisableUnsafePtrRestriction]
			private unsafe CreateShopOptions.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes* _runtimes;

			// Token: 0x040013B9 RID: 5049
			static InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst;

			// Token: 0x020006E8 RID: 1768
			private struct LambdaParameterValueProviders
			{
				// Token: 0x060013DB RID: 5083 RVA: 0x0005537D File Offset: 0x0005357D
				public void ScheduleTimeInitialize(CreateShopOptions componentSystem)
				{
					this.forParameter_e.ScheduleTimeInitialize(componentSystem, true);
					this.forParameter_option.ScheduleTimeInitialize(componentSystem, false);
				}

				// Token: 0x060013DC RID: 5084 RVA: 0x0005539C File Offset: 0x0005359C
				public CreateShopOptions.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes PrepareToExecuteOnEntitiesInMethod(ref ArchetypeChunk p0, int p1, int p2)
				{
					return new CreateShopOptions.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes
					{
						runtime_e = this.forParameter_e.PrepareToExecuteOnEntitiesIn(ref p0),
						runtime_option = this.forParameter_option.PrepareToExecuteOnEntitiesIn(ref p0)
					};
				}

				// Token: 0x040013BA RID: 5050
				[ReadOnly]
				private LambdaParameterValueProvider_Entity forParameter_e;

				// Token: 0x040013BB RID: 5051
				private LambdaParameterValueProvider_IComponentData<CShopBuilderOption> forParameter_option;

				// Token: 0x020006E9 RID: 1769
				public struct Runtimes
				{
					// Token: 0x040013BC RID: 5052
					public LambdaParameterValueProvider_Entity.Runtime runtime_e;

					// Token: 0x040013BD RID: 5053
					public LambdaParameterValueProvider_IComponentData<CShopBuilderOption>.Runtime runtime_option;
				}
			}
		}
	}
}
