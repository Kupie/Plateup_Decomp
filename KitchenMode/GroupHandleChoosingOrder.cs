using System;
using System.Collections.Generic;
using KitchenData;
using Unity.Collections;
using Unity.Collections.LowLevel.Unsafe;
using Unity.Entities;
using Unity.Entities.CodeGeneratedJobForEach;
using Unity.Profiling;
using UnityEngine;

namespace Kitchen
{
	// Token: 0x02000475 RID: 1141
	[UpdateInGroup(typeof(UpdateCustomerStatesGroup))]
	public class GroupHandleChoosingOrder : GameSystemBase
	{
		// Token: 0x06000CA8 RID: 3240 RVA: 0x00035C78 File Offset: 0x00033E78
		protected override void Initialise()
		{
			base.Initialise();
			this.RequiresOrder = base.GetEntityQuery(new ComponentType[] { typeof(CGroupChoosingOrder) });
			base.RequireForUpdate(this.RequiresOrder);
			this.MenuItems = new Dictionary<MenuPhase, EntityQuery>();
			this.MenuItems.Add(MenuPhase.Starter, base.GetEntityQuery(new ComponentType[]
			{
				typeof(CMenuItem),
				typeof(CMenuItemStarter)
			}));
			this.MenuItems.Add(MenuPhase.Main, base.GetEntityQuery(new ComponentType[]
			{
				typeof(CMenuItem),
				typeof(CMenuItemMain)
			}));
			this.MenuItems.Add(MenuPhase.Dessert, base.GetEntityQuery(new ComponentType[]
			{
				typeof(CMenuItem),
				typeof(CMenuItemDessert)
			}));
		}

		// Token: 0x06000CA9 RID: 3241 RVA: 0x00035D98 File Offset: 0x00033F98
		protected override void OnUpdate()
		{
			GroupHandleChoosingOrder.<>c__DisplayClass3_0 CS$<>8__locals1 = default(GroupHandleChoosingOrder.<>c__DisplayClass3_0);
			CS$<>8__locals1.ecb = base.GetCommandBuffer(ECB.StateChanges);
			new EntityContext(base.EntityManager, CS$<>8__locals1.ecb);
			GameData data = base.Data;
			CS$<>8__locals1.dt = base.Time.DeltaTime;
			CS$<>8__locals1.starter_items = this.MenuItems[MenuPhase.Starter].ToComponentDataArray<CMenuItem>(Allocator.TempJob);
			CS$<>8__locals1.main_items = this.MenuItems[MenuPhase.Main].ToComponentDataArray<CMenuItem>(Allocator.TempJob);
			CS$<>8__locals1.dessert_items = this.MenuItems[MenuPhase.Dessert].ToComponentDataArray<CMenuItem>(Allocator.TempJob);
			ForEachLambdaJobDescription entities = base.Entities;
			GroupHandleChoosingOrder.<>c__DisplayClass_OnUpdate_LambdaJob0 <>c__DisplayClass_OnUpdate_LambdaJob = default(GroupHandleChoosingOrder.<>c__DisplayClass_OnUpdate_LambdaJob0);
			<>c__DisplayClass_OnUpdate_LambdaJob.ScheduleTimeInitialize(this, ref CS$<>8__locals1);
			base.CompleteDependency();
			EntityQuery entityQuery = this.<>OnUpdate_LambdaJob0_entityQuery;
			InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst = GroupHandleChoosingOrder.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst;
			this.<>OnUpdate_LambdaJob0_profilerMarker.Begin();
			try
			{
				InternalCompilerInterface.RunJobChunk<GroupHandleChoosingOrder.<>c__DisplayClass_OnUpdate_LambdaJob0>(ref <>c__DisplayClass_OnUpdate_LambdaJob, entityQuery, s_RunWithoutJobSystemDelegateFieldNoBurst);
			}
			finally
			{
				this.<>OnUpdate_LambdaJob0_profilerMarker.End();
			}
			<>c__DisplayClass_OnUpdate_LambdaJob.WriteToDisplayClass(ref CS$<>8__locals1);
			CS$<>8__locals1.main_items.Dispose();
			CS$<>8__locals1.starter_items.Dispose();
			CS$<>8__locals1.dessert_items.Dispose();
		}

		// Token: 0x06000CAB RID: 3243 RVA: 0x00035F38 File Offset: 0x00034138
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
			this.<>OnUpdate_LambdaJob0_entityQuery = GroupHandleChoosingOrder.<>GetEntityQuery_ForOnUpdate_LambdaJob0_From(this);
			GroupHandleChoosingOrder.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst = new InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate(GroupHandleChoosingOrder.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem);
			this.<>OnUpdate_LambdaJob0_profilerMarker = new ProfilerMarker("OnUpdate_LambdaJob0");
		}

		// Token: 0x06000CAC RID: 3244 RVA: 0x00035F70 File Offset: 0x00034170
		public static EntityQuery <>GetEntityQuery_ForOnUpdate_LambdaJob0_From(ComponentSystemBase componentSystem)
		{
			EntityQueryDesc[] array = new EntityQueryDesc[1];
			EntityQueryDesc entityQueryDesc = new EntityQueryDesc();
			array[0] = entityQueryDesc;
			entityQueryDesc.All = new ComponentType[]
			{
				ComponentType.ReadWrite<CGroupChoosingOrder>(),
				ComponentType.ReadWrite<CPatience>(),
				ComponentType.ReadWrite<CGroupMealPhase>(),
				ComponentType.ReadOnly<CCustomerSettings>(),
				ComponentType.ReadOnly<CGroupMember>()
			};
			return componentSystem.GetEntityQuery(array);
		}

		// Token: 0x04000C00 RID: 3072
		private Dictionary<MenuPhase, EntityQuery> MenuItems;

		// Token: 0x04000C01 RID: 3073
		private EntityQuery RequiresOrder;

		// Token: 0x04000C02 RID: 3074
		private EntityQuery <>OnUpdate_LambdaJob0_entityQuery;

		// Token: 0x04000C03 RID: 3075
		private ProfilerMarker <>OnUpdate_LambdaJob0_profilerMarker;

		// Token: 0x02000477 RID: 1143
		[DOTSCompilerGenerated]
		private struct <>c__DisplayClass_OnUpdate_LambdaJob0 : IJobChunk
		{
			// Token: 0x06000CAF RID: 3247 RVA: 0x00036028 File Offset: 0x00034228
			internal void OriginalLambdaBody(Entity e, ref CPatience patience, ref CGroupMealPhase phase, ref CGroupChoosingOrder choosing, in CCustomerSettings settings, in DynamicBuffer<CGroupMember> group)
			{
				if (choosing.HasSelectedCourse)
				{
					if (choosing.RemainingTime <= 0f)
					{
						CCustomerSettings ccustomerSettings = settings;
						patience = ccustomerSettings.NewPhase(PatienceReason.Service);
						this.ecb.RemoveComponent<CGroupChoosingOrder>(e);
						this.ecb.AddComponent<CGroupReadyToOrder>(e);
						this.ecb.AddComponent<CGroupStateChanged>(e);
						return;
					}
					choosing.RemainingTime -= this.dt;
					return;
				}
				else
				{
					NativeArray<CMenuItem> nativeArray;
					switch (phase.Phase)
					{
					case MenuPhase.Starter:
						nativeArray = this.starter_items;
						break;
					case MenuPhase.Main:
						nativeArray = this.main_items;
						break;
					case MenuPhase.Dessert:
						nativeArray = this.dessert_items;
						break;
					default:
						nativeArray = default(NativeArray<CMenuItem>);
						break;
					}
					NativeArray<CMenuItem> nativeArray2 = nativeArray;
					float num = Mathf.Clamp01(GameData.Main.Difficulty.GroupDessertChance * settings.Ordering.DessertModifier);
					float num2 = 1f - num;
					bool flag = phase == MenuPhase.Dessert && (this.main_items.Length > 0 || this.starter_items.Length > 0) && global::UnityEngine.Random.value < Mathf.Pow(num2, (float)this.dessert_items.Length);
					if (nativeArray2 == default(NativeArray<CMenuItem>) || nativeArray2.Length == 0 || flag)
					{
						phase.Phase = phase.Phase.Next();
						if (phase == MenuPhase.Complete)
						{
							this.ecb.RemoveComponent<CGroupChoosingOrder>(e);
							this.ecb.AddComponent<CGroupStartLeaving>(e);
							this.ecb.AddComponent<CGroupStateChanged>(e);
						}
						return;
					}
					choosing.HasSelectedCourse = true;
					choosing.RemainingTime = settings.Patience.Thinking;
					return;
				}
			}

			// Token: 0x06000CB0 RID: 3248 RVA: 0x000361D4 File Offset: 0x000343D4
			public void ReadFromDisplayClass(ref GroupHandleChoosingOrder.<>c__DisplayClass3_0 displayClass)
			{
				this.ecb = displayClass.ecb;
				this.dt = displayClass.dt;
				this.starter_items = displayClass.starter_items;
				this.main_items = displayClass.main_items;
				this.dessert_items = displayClass.dessert_items;
			}

			// Token: 0x06000CB1 RID: 3249 RVA: 0x00036212 File Offset: 0x00034412
			public void WriteToDisplayClass(ref GroupHandleChoosingOrder.<>c__DisplayClass3_0 displayClass)
			{
				displayClass.ecb = this.ecb;
				displayClass.dt = this.dt;
				displayClass.starter_items = this.starter_items;
				displayClass.main_items = this.main_items;
				displayClass.dessert_items = this.dessert_items;
			}

			// Token: 0x06000CB2 RID: 3250 RVA: 0x00036250 File Offset: 0x00034450
			public unsafe void Execute(ArchetypeChunk chunk, int chunkIndex, int firstEntityIndex)
			{
				GroupHandleChoosingOrder.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes = this._lambdaParameterValueProviders.PrepareToExecuteOnEntitiesInMethod(ref chunk, chunkIndex, firstEntityIndex);
				this._runtimes = &runtimes;
				this.IterateEntities(ref chunk, ref *this._runtimes);
			}

			// Token: 0x06000CB3 RID: 3251 RVA: 0x00036294 File Offset: 0x00034494
			public unsafe void IterateEntities(ref ArchetypeChunk chunk, ref GroupHandleChoosingOrder.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes)
			{
				int count = chunk.Count;
				for (int i = 0; i < count; i++)
				{
					Entity entity = *runtimes.runtime_e.For(i);
					ref CPatience ptr = ref runtimes.runtime_patience.For(i);
					ref CGroupMealPhase ptr2 = ref runtimes.runtime_phase.For(i);
					ref CGroupChoosingOrder ptr3 = ref runtimes.runtime_choosing.For(i);
					ref CCustomerSettings ptr4 = ref runtimes.runtime_settings.For(i);
					DynamicBuffer<CGroupMember> dynamicBuffer = runtimes.runtime_group.For(i);
					this.OriginalLambdaBody(entity, ref ptr, ref ptr2, ref ptr3, in ptr4, in dynamicBuffer);
				}
			}

			// Token: 0x06000CB4 RID: 3252 RVA: 0x0003633C File Offset: 0x0003453C
			public void ScheduleTimeInitialize(GroupHandleChoosingOrder componentSystem, ref GroupHandleChoosingOrder.<>c__DisplayClass3_0 displayClass)
			{
				this._lambdaParameterValueProviders.ScheduleTimeInitialize(componentSystem);
				this.ReadFromDisplayClass(ref displayClass);
			}

			// Token: 0x06000CB5 RID: 3253 RVA: 0x00036354 File Offset: 0x00034554
			public unsafe static void RunWithoutJobSystem(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
			{
				ref GroupHandleChoosingOrder.<>c__DisplayClass_OnUpdate_LambdaJob0 ptr = ref UnsafeUtility.AsRef<GroupHandleChoosingOrder.<>c__DisplayClass_OnUpdate_LambdaJob0>(jobData);
				(ref ptr).RunWithoutJobs(ref *archetypeChunkIterator);
			}

			// Token: 0x04000C09 RID: 3081
			public EntityCommandBuffer ecb;

			// Token: 0x04000C0A RID: 3082
			public float dt;

			// Token: 0x04000C0B RID: 3083
			public NativeArray<CMenuItem> starter_items;

			// Token: 0x04000C0C RID: 3084
			public NativeArray<CMenuItem> main_items;

			// Token: 0x04000C0D RID: 3085
			public NativeArray<CMenuItem> dessert_items;

			// Token: 0x04000C0E RID: 3086
			private GroupHandleChoosingOrder.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders _lambdaParameterValueProviders;

			// Token: 0x04000C0F RID: 3087
			[NativeDisableUnsafePtrRestriction]
			private unsafe GroupHandleChoosingOrder.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes* _runtimes;

			// Token: 0x04000C10 RID: 3088
			static InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst;

			// Token: 0x02000478 RID: 1144
			private struct LambdaParameterValueProviders
			{
				// Token: 0x06000CB6 RID: 3254 RVA: 0x00036378 File Offset: 0x00034578
				public void ScheduleTimeInitialize(GroupHandleChoosingOrder componentSystem)
				{
					this.forParameter_e.ScheduleTimeInitialize(componentSystem, true);
					this.forParameter_patience.ScheduleTimeInitialize(componentSystem, false);
					this.forParameter_phase.ScheduleTimeInitialize(componentSystem, false);
					this.forParameter_choosing.ScheduleTimeInitialize(componentSystem, false);
					this.forParameter_settings.ScheduleTimeInitialize(componentSystem, true);
					this.forParameter_group.ScheduleTimeInitialize(componentSystem, true);
				}

				// Token: 0x06000CB7 RID: 3255 RVA: 0x000363D4 File Offset: 0x000345D4
				public GroupHandleChoosingOrder.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes PrepareToExecuteOnEntitiesInMethod(ref ArchetypeChunk p0, int p1, int p2)
				{
					return new GroupHandleChoosingOrder.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes
					{
						runtime_e = this.forParameter_e.PrepareToExecuteOnEntitiesIn(ref p0),
						runtime_patience = this.forParameter_patience.PrepareToExecuteOnEntitiesIn(ref p0),
						runtime_phase = this.forParameter_phase.PrepareToExecuteOnEntitiesIn(ref p0),
						runtime_choosing = this.forParameter_choosing.PrepareToExecuteOnEntitiesIn(ref p0),
						runtime_settings = this.forParameter_settings.PrepareToExecuteOnEntitiesIn(ref p0),
						runtime_group = this.forParameter_group.PrepareToExecuteOnEntitiesIn(ref p0)
					};
				}

				// Token: 0x04000C11 RID: 3089
				[ReadOnly]
				private LambdaParameterValueProvider_Entity forParameter_e;

				// Token: 0x04000C12 RID: 3090
				private LambdaParameterValueProvider_IComponentData<CPatience> forParameter_patience;

				// Token: 0x04000C13 RID: 3091
				private LambdaParameterValueProvider_IComponentData<CGroupMealPhase> forParameter_phase;

				// Token: 0x04000C14 RID: 3092
				private LambdaParameterValueProvider_IComponentData<CGroupChoosingOrder> forParameter_choosing;

				// Token: 0x04000C15 RID: 3093
				[ReadOnly]
				private LambdaParameterValueProvider_IComponentData<CCustomerSettings> forParameter_settings;

				// Token: 0x04000C16 RID: 3094
				[ReadOnly]
				private LambdaParameterValueProvider_DynamicBuffer<CGroupMember> forParameter_group;

				// Token: 0x02000479 RID: 1145
				public struct Runtimes
				{
					// Token: 0x04000C17 RID: 3095
					public LambdaParameterValueProvider_Entity.Runtime runtime_e;

					// Token: 0x04000C18 RID: 3096
					public LambdaParameterValueProvider_IComponentData<CPatience>.Runtime runtime_patience;

					// Token: 0x04000C19 RID: 3097
					public LambdaParameterValueProvider_IComponentData<CGroupMealPhase>.Runtime runtime_phase;

					// Token: 0x04000C1A RID: 3098
					public LambdaParameterValueProvider_IComponentData<CGroupChoosingOrder>.Runtime runtime_choosing;

					// Token: 0x04000C1B RID: 3099
					public LambdaParameterValueProvider_IComponentData<CCustomerSettings>.Runtime runtime_settings;

					// Token: 0x04000C1C RID: 3100
					public LambdaParameterValueProvider_DynamicBuffer<CGroupMember>.Runtime runtime_group;
				}
			}
		}
	}
}
