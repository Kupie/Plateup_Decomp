using System;
using System.Runtime.CompilerServices;
using KitchenData;
using Unity.Burst;
using Unity.Collections;
using Unity.Collections.LowLevel.Unsafe;
using Unity.Entities;
using Unity.Entities.CodeGeneratedJobForEach;
using Unity.Jobs.LowLevel.Unsafe;
using Unity.Profiling;

namespace Kitchen.ShopBuilder.Filters
{
	// Token: 0x020002C8 RID: 712
	[UpdateAfter(typeof(TagStaples))]
	public class FilterByRequiredProcessOrIngredient : ShopBuilderFilter
	{
		// Token: 0x06000887 RID: 2183 RVA: 0x000299B0 File Offset: 0x00027BB0
		protected override void Initialise()
		{
			base.Initialise();
			this.MenuItems = base.GetEntityQuery(new ComponentType[] { typeof(CMenuItem) });
			this.Unlocks = base.GetEntityQuery(new ComponentType[] { typeof(CProgressionUnlock) });
		}

		// Token: 0x06000888 RID: 2184 RVA: 0x00029A13 File Offset: 0x00027C13
		protected override void OnDestroy()
		{
			base.OnDestroy();
			this.RequiredProcesses.Dispose();
			this.BeneficialIngredients.Dispose();
		}

		// Token: 0x06000889 RID: 2185 RVA: 0x00029A31 File Offset: 0x00027C31
		protected override void OnStartOfDay()
		{
			this.BuildIngredientCache();
			this.BuildProcessCache();
		}

		// Token: 0x0600088A RID: 2186 RVA: 0x00029A40 File Offset: 0x00027C40
		protected override void Filter()
		{
			FilterByRequiredProcessOrIngredient.<>c__DisplayClass7_0 CS$<>8__locals1 = default(FilterByRequiredProcessOrIngredient.<>c__DisplayClass7_0);
			CS$<>8__locals1.sys_ref = this;
			CS$<>8__locals1.required_processes = this.RequiredProcesses;
			CS$<>8__locals1.required_ingredients = this.BeneficialIngredients;
			CS$<>8__locals1.app_cache = base.World.GetOrCreateSystem<CreateShopOptions>().CachedApplianceInfo;
			ForEachLambdaJobDescription entities = base.Entities;
			FilterByRequiredProcessOrIngredient.<>c__DisplayClass_Filter_LambdaJob0 <>c__DisplayClass_Filter_LambdaJob = default(FilterByRequiredProcessOrIngredient.<>c__DisplayClass_Filter_LambdaJob0);
			<>c__DisplayClass_Filter_LambdaJob.ScheduleTimeInitialize(this, ref CS$<>8__locals1);
			base.CompleteDependency();
			EntityQuery entityQuery = this.<>Filter_LambdaJob0_entityQuery;
			InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate jobChunkRunWithoutJobSystemDelegate = (JobsUtility.JobCompilerEnabled ? FilterByRequiredProcessOrIngredient.<>c__DisplayClass_Filter_LambdaJob0.s_RunWithoutJobSystemDelegateFieldBurst : FilterByRequiredProcessOrIngredient.<>c__DisplayClass_Filter_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst);
			this.<>Filter_LambdaJob0_profilerMarker.Begin();
			try
			{
				InternalCompilerInterface.RunJobChunk<FilterByRequiredProcessOrIngredient.<>c__DisplayClass_Filter_LambdaJob0>(ref <>c__DisplayClass_Filter_LambdaJob, entityQuery, jobChunkRunWithoutJobSystemDelegate);
			}
			finally
			{
				this.<>Filter_LambdaJob0_profilerMarker.End();
			}
			<>c__DisplayClass_Filter_LambdaJob.WriteToDisplayClass(ref CS$<>8__locals1);
		}

		// Token: 0x0600088B RID: 2187 RVA: 0x00029B3C File Offset: 0x00027D3C
		private static bool IsRequired(ShopBuilderApplianceInfo app, NativeHashSet<int> required_processes, NativeHashSet<int> required_ingredients)
		{
			if (app.RequiresProcessForShop.Count == 0 && app.RequiresIngredientForShop.Count == 0)
			{
				return true;
			}
			foreach (int num in app.RequiresProcessForShop)
			{
				if (required_processes.Contains(num))
				{
					return true;
				}
			}
			foreach (int num2 in app.RequiresIngredientForShop)
			{
				if (required_ingredients.Contains(num2))
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x0600088C RID: 2188 RVA: 0x00029C04 File Offset: 0x00027E04
		private void BuildIngredientCache()
		{
			using (NativeArray<Entity> nativeArray = this.Unlocks.ToEntityArray(Allocator.Temp))
			{
				foreach (Entity entity in nativeArray)
				{
					Dish dish;
					if (base.Data.TryGet<Dish>(base.GetComponent<CProgressionUnlock>(entity).ID, out dish, false))
					{
						foreach (Item item in dish.MinimumIngredients)
						{
							if (item != null)
							{
								this.BeneficialIngredients.Add(item.ID);
							}
						}
						if (dish.BeneficialIngredients != null)
						{
							foreach (Item item2 in dish.BeneficialIngredients)
							{
								if (item2 != null)
								{
									this.BeneficialIngredients.Add(item2.ID);
								}
							}
						}
					}
				}
			}
		}

		// Token: 0x0600088D RID: 2189 RVA: 0x00029D54 File Offset: 0x00027F54
		private void BuildProcessCache()
		{
			using (NativeArray<CMenuItem> nativeArray = this.MenuItems.ToComponentDataArray<CMenuItem>(Allocator.Temp))
			{
				using (NativeArray<Entity> nativeArray2 = this.Unlocks.ToEntityArray(Allocator.Temp))
				{
					this.RequiredProcesses.Clear();
					foreach (Entity entity in nativeArray2)
					{
						Dish dish;
						if (base.Data.TryGet<Dish>(base.GetComponent<CProgressionUnlock>(entity).ID, out dish, false))
						{
							if (dish.RequiresCleaning)
							{
								this.RequiredProcesses.Add(AssetReference.CleanProcess);
							}
							foreach (Process process in dish.RequiredProcesses)
							{
								this.RequiredProcesses.Add((process.IsPseudoprocessFor == null) ? process.ID : process.IsPseudoprocessFor.ID);
							}
						}
					}
					foreach (CMenuItem cmenuItem in nativeArray)
					{
						Dish dish2;
						if (GameData.Main.TryGet<Dish>(cmenuItem.SourceDish, out dish2, false))
						{
							if (dish2.RequiresCleaning)
							{
								this.RequiredProcesses.Add(AssetReference.CleanProcess);
							}
							foreach (Process process2 in dish2.RequiredProcesses)
							{
								this.RequiredProcesses.Add(process2.ID);
							}
						}
					}
				}
			}
		}

		// Token: 0x0600088F RID: 2191 RVA: 0x00029FD0 File Offset: 0x000281D0
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
			this.<>Filter_LambdaJob0_entityQuery = FilterByRequiredProcessOrIngredient.<>GetEntityQuery_ForFilter_LambdaJob0_From(this);
			FilterByRequiredProcessOrIngredient.<>c__DisplayClass_Filter_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst = new InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate(FilterByRequiredProcessOrIngredient.<>c__DisplayClass_Filter_LambdaJob0.RunWithoutJobSystem);
			FilterByRequiredProcessOrIngredient.<>c__DisplayClass_Filter_LambdaJob0.s_RunWithoutJobSystemDelegateFieldBurst = InternalCompilerInterface.BurstCompile(FilterByRequiredProcessOrIngredient.<>c__DisplayClass_Filter_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst);
			this.<>Filter_LambdaJob0_profilerMarker = new ProfilerMarker("Filter_LambdaJob0");
		}

		// Token: 0x06000890 RID: 2192 RVA: 0x0002A020 File Offset: 0x00028220
		public static EntityQuery <>GetEntityQuery_ForFilter_LambdaJob0_From(ComponentSystemBase componentSystem)
		{
			EntityQueryDesc[] array = new EntityQueryDesc[1];
			EntityQueryDesc entityQueryDesc = new EntityQueryDesc();
			array[0] = entityQueryDesc;
			entityQueryDesc.All = new ComponentType[] { ComponentType.ReadWrite<CShopBuilderOption>() };
			return componentSystem.GetEntityQuery(array);
		}

		// Token: 0x06000891 RID: 2193 RVA: 0x0002A083 File Offset: 0x00028283
		public static void Initialize$<>c__DisplayClass_Filter_LambdaJob0_RunWithoutJobSystem_00000749$BurstDirectCall()
		{
			FilterByRequiredProcessOrIngredient.<>c__DisplayClass_Filter_LambdaJob0.RunWithoutJobSystem_00000749$BurstDirectCall.Initialize();
		}

		// Token: 0x0400072D RID: 1837
		private EntityQuery MenuItems;

		// Token: 0x0400072E RID: 1838
		private EntityQuery Unlocks;

		// Token: 0x0400072F RID: 1839
		private NativeHashSet<int> RequiredProcesses = new NativeHashSet<int>(128, Allocator.Persistent);

		// Token: 0x04000730 RID: 1840
		private NativeHashSet<int> BeneficialIngredients = new NativeHashSet<int>(128, Allocator.Persistent);

		// Token: 0x04000731 RID: 1841
		private EntityQuery <>Filter_LambdaJob0_entityQuery;

		// Token: 0x04000732 RID: 1842
		private ProfilerMarker <>Filter_LambdaJob0_profilerMarker;

		// Token: 0x020002CA RID: 714
		[BurstCompile]
		[NoAlias]
		[DOTSCompilerGenerated]
		private struct <>c__DisplayClass_Filter_LambdaJob0 : IJobChunk
		{
			// Token: 0x06000894 RID: 2196 RVA: 0x0002A0A0 File Offset: 0x000282A0
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			internal void OriginalLambdaBody(Entity e, ref CShopBuilderOption option)
			{
				if (option.IsRemoved)
				{
					return;
				}
				if (option.Staple == ShopStapleType.BonusStaple || option.Staple == ShopStapleType.WhenMissing)
				{
					return;
				}
				ShopBuilderApplianceInfo shopBuilderApplianceInfo;
				if (!this.app_cache.TryGetValue(option.Appliance, out shopBuilderApplianceInfo))
				{
					return;
				}
				option.IsRemoved |= !FilterByRequiredProcessOrIngredient.IsRequired(shopBuilderApplianceInfo, this.required_processes, this.required_ingredients);
				option.FilteredBy = this.sys_ref;
			}

			// Token: 0x06000895 RID: 2197 RVA: 0x0002A10A File Offset: 0x0002830A
			public void ReadFromDisplayClass(ref FilterByRequiredProcessOrIngredient.<>c__DisplayClass7_0 displayClass)
			{
				this.app_cache = displayClass.app_cache;
				this.required_processes = displayClass.required_processes;
				this.required_ingredients = displayClass.required_ingredients;
				this.sys_ref = displayClass.sys_ref;
			}

			// Token: 0x06000896 RID: 2198 RVA: 0x0002A13C File Offset: 0x0002833C
			public void WriteToDisplayClass(ref FilterByRequiredProcessOrIngredient.<>c__DisplayClass7_0 displayClass)
			{
				displayClass.app_cache = this.app_cache;
				displayClass.required_processes = this.required_processes;
				displayClass.required_ingredients = this.required_ingredients;
				displayClass.sys_ref = this.sys_ref;
			}

			// Token: 0x06000897 RID: 2199 RVA: 0x0002A170 File Offset: 0x00028370
			public unsafe void Execute(ArchetypeChunk chunk, int chunkIndex, int firstEntityIndex)
			{
				FilterByRequiredProcessOrIngredient.<>c__DisplayClass_Filter_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes = this._lambdaParameterValueProviders.PrepareToExecuteOnEntitiesInMethod(ref chunk, chunkIndex, firstEntityIndex);
				this._runtimes = &runtimes;
				this.IterateEntities(ref chunk, ref *this._runtimes);
			}

			// Token: 0x06000898 RID: 2200 RVA: 0x0002A1B4 File Offset: 0x000283B4
			[MethodImpl(MethodImplOptions.NoInlining)]
			public unsafe void IterateEntities(ref ArchetypeChunk chunk, [NoAlias] ref FilterByRequiredProcessOrIngredient.<>c__DisplayClass_Filter_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes)
			{
				int count = chunk.Count;
				for (int i = 0; i < count; i++)
				{
					this.OriginalLambdaBody(*runtimes.runtime_e.For(i), runtimes.runtime_option.For(i));
				}
			}

			// Token: 0x06000899 RID: 2201 RVA: 0x0002A218 File Offset: 0x00028418
			public void ScheduleTimeInitialize(FilterByRequiredProcessOrIngredient componentSystem, ref FilterByRequiredProcessOrIngredient.<>c__DisplayClass7_0 displayClass)
			{
				this._lambdaParameterValueProviders.ScheduleTimeInitialize(componentSystem);
				this.ReadFromDisplayClass(ref displayClass);
			}

			// Token: 0x0600089A RID: 2202 RVA: 0x0002A230 File Offset: 0x00028430
			[MonoPInvokeCallback(typeof(InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate))]
			[BurstCompile]
			public unsafe static void RunWithoutJobSystem(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
			{
				FilterByRequiredProcessOrIngredient.<>c__DisplayClass_Filter_LambdaJob0.RunWithoutJobSystem_00000749$BurstDirectCall.Invoke(archetypeChunkIterator, jobData);
			}

			// Token: 0x0600089B RID: 2203 RVA: 0x0002A23C File Offset: 0x0002843C
			[MonoPInvokeCallback(typeof(InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate))]
			[BurstCompile]
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			public unsafe static void RunWithoutJobSystem$BurstManaged(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
			{
				ref FilterByRequiredProcessOrIngredient.<>c__DisplayClass_Filter_LambdaJob0 ptr = ref UnsafeUtility.AsRef<FilterByRequiredProcessOrIngredient.<>c__DisplayClass_Filter_LambdaJob0>(jobData);
				(ref ptr).RunWithoutJobs(ref *archetypeChunkIterator);
			}

			// Token: 0x04000737 RID: 1847
			public NativeHashMap<int, ShopBuilderApplianceInfo> app_cache;

			// Token: 0x04000738 RID: 1848
			public NativeHashSet<int> required_processes;

			// Token: 0x04000739 RID: 1849
			public NativeHashSet<int> required_ingredients;

			// Token: 0x0400073A RID: 1850
			public SystemReference sys_ref;

			// Token: 0x0400073B RID: 1851
			private FilterByRequiredProcessOrIngredient.<>c__DisplayClass_Filter_LambdaJob0.LambdaParameterValueProviders _lambdaParameterValueProviders;

			// Token: 0x0400073C RID: 1852
			[NativeDisableUnsafePtrRestriction]
			private unsafe FilterByRequiredProcessOrIngredient.<>c__DisplayClass_Filter_LambdaJob0.LambdaParameterValueProviders.Runtimes* _runtimes;

			// Token: 0x0400073D RID: 1853
			static InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst;

			// Token: 0x0400073E RID: 1854
			static InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldBurst;

			// Token: 0x020002CB RID: 715
			private struct LambdaParameterValueProviders
			{
				// Token: 0x0600089C RID: 2204 RVA: 0x0002A25D File Offset: 0x0002845D
				public void ScheduleTimeInitialize(FilterByRequiredProcessOrIngredient componentSystem)
				{
					this.forParameter_e.ScheduleTimeInitialize(componentSystem, true);
					this.forParameter_option.ScheduleTimeInitialize(componentSystem, false);
				}

				// Token: 0x0600089D RID: 2205 RVA: 0x0002A27C File Offset: 0x0002847C
				public FilterByRequiredProcessOrIngredient.<>c__DisplayClass_Filter_LambdaJob0.LambdaParameterValueProviders.Runtimes PrepareToExecuteOnEntitiesInMethod(ref ArchetypeChunk p0, int p1, int p2)
				{
					return new FilterByRequiredProcessOrIngredient.<>c__DisplayClass_Filter_LambdaJob0.LambdaParameterValueProviders.Runtimes
					{
						runtime_e = this.forParameter_e.PrepareToExecuteOnEntitiesIn(ref p0),
						runtime_option = this.forParameter_option.PrepareToExecuteOnEntitiesIn(ref p0)
					};
				}

				// Token: 0x0400073F RID: 1855
				[ReadOnly]
				[NoAlias]
				private LambdaParameterValueProvider_Entity forParameter_e;

				// Token: 0x04000740 RID: 1856
				[NoAlias]
				private LambdaParameterValueProvider_IComponentData<CShopBuilderOption> forParameter_option;

				// Token: 0x020002CC RID: 716
				[NoAlias]
				public struct Runtimes
				{
					// Token: 0x04000741 RID: 1857
					[NoAlias]
					public LambdaParameterValueProvider_Entity.Runtime runtime_e;

					// Token: 0x04000742 RID: 1858
					[NoAlias]
					public LambdaParameterValueProvider_IComponentData<CShopBuilderOption>.Runtime runtime_option;
				}
			}

			// Token: 0x020002CD RID: 717
			// (Invoke) Token: 0x0600089F RID: 2207
			public unsafe delegate void RunWithoutJobSystem_00000749$PostfixBurstDelegate(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData);

			// Token: 0x020002CE RID: 718
			internal static class RunWithoutJobSystem_00000749$BurstDirectCall
			{
				// Token: 0x060008A2 RID: 2210 RVA: 0x0002A2C1 File Offset: 0x000284C1
				[BurstDiscard]
				private unsafe static void GetFunctionPointerDiscard(ref IntPtr A_0)
				{
					if (FilterByRequiredProcessOrIngredient.<>c__DisplayClass_Filter_LambdaJob0.RunWithoutJobSystem_00000749$BurstDirectCall.Pointer == 0)
					{
						FilterByRequiredProcessOrIngredient.<>c__DisplayClass_Filter_LambdaJob0.RunWithoutJobSystem_00000749$BurstDirectCall.Pointer = BurstCompiler.GetILPPMethodFunctionPointer2(FilterByRequiredProcessOrIngredient.<>c__DisplayClass_Filter_LambdaJob0.RunWithoutJobSystem_00000749$BurstDirectCall.DeferredCompilation, methodof(FilterByRequiredProcessOrIngredient.<>c__DisplayClass_Filter_LambdaJob0.RunWithoutJobSystem$BurstManaged(ArchetypeChunkIterator*, void*)).MethodHandle, typeof(FilterByRequiredProcessOrIngredient.<>c__DisplayClass_Filter_LambdaJob0.RunWithoutJobSystem_00000749$PostfixBurstDelegate).TypeHandle);
					}
					A_0 = FilterByRequiredProcessOrIngredient.<>c__DisplayClass_Filter_LambdaJob0.RunWithoutJobSystem_00000749$BurstDirectCall.Pointer;
				}

				// Token: 0x060008A3 RID: 2211 RVA: 0x0002A2F0 File Offset: 0x000284F0
				private static IntPtr GetFunctionPointer()
				{
					IntPtr intPtr = (IntPtr)0;
					FilterByRequiredProcessOrIngredient.<>c__DisplayClass_Filter_LambdaJob0.RunWithoutJobSystem_00000749$BurstDirectCall.GetFunctionPointerDiscard(ref intPtr);
					return intPtr;
				}

				// Token: 0x060008A4 RID: 2212 RVA: 0x0002A308 File Offset: 0x00028508
				public unsafe static void Constructor()
				{
					FilterByRequiredProcessOrIngredient.<>c__DisplayClass_Filter_LambdaJob0.RunWithoutJobSystem_00000749$BurstDirectCall.DeferredCompilation = BurstCompiler.CompileILPPMethod2(methodof(FilterByRequiredProcessOrIngredient.<>c__DisplayClass_Filter_LambdaJob0.RunWithoutJobSystem(ArchetypeChunkIterator*, void*)).MethodHandle);
				}

				// Token: 0x060008A5 RID: 2213 RVA: 0x00003832 File Offset: 0x00001A32
				public static void Initialize()
				{
				}

				// Token: 0x060008A6 RID: 2214 RVA: 0x0002A319 File Offset: 0x00028519
				// Note: this type is marked as 'beforefieldinit'.
				static RunWithoutJobSystem_00000749$BurstDirectCall()
				{
					FilterByRequiredProcessOrIngredient.<>c__DisplayClass_Filter_LambdaJob0.RunWithoutJobSystem_00000749$BurstDirectCall.Constructor();
				}

				// Token: 0x060008A7 RID: 2215 RVA: 0x0002A320 File Offset: 0x00028520
				public unsafe static void Invoke(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
				{
					if (BurstCompiler.IsEnabled)
					{
						IntPtr functionPointer = FilterByRequiredProcessOrIngredient.<>c__DisplayClass_Filter_LambdaJob0.RunWithoutJobSystem_00000749$BurstDirectCall.GetFunctionPointer();
						if (functionPointer != 0)
						{
							calli(System.Void(Unity.Entities.ArchetypeChunkIterator*,System.Void*), archetypeChunkIterator, jobData, functionPointer);
							return;
						}
					}
					FilterByRequiredProcessOrIngredient.<>c__DisplayClass_Filter_LambdaJob0.RunWithoutJobSystem$BurstManaged(archetypeChunkIterator, jobData);
				}

				// Token: 0x04000743 RID: 1859
				private static IntPtr Pointer;

				// Token: 0x04000744 RID: 1860
				private static IntPtr DeferredCompilation;
			}
		}
	}
}
