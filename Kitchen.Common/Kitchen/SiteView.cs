using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Kitchen.Layouts;
using KitchenData;
using MessagePack;
using Platforms;
using TMPro;
using Unity.Collections;
using Unity.Collections.LowLevel.Unsafe;
using Unity.Entities;
using Unity.Entities.CodeGeneratedJobForEach;
using Unity.Profiling;
using UnityEngine;

namespace Kitchen
{
	// Token: 0x02000317 RID: 791
	[Serializable]
	public class SiteView : UpdatableObjectView<SiteView.ViewData>
	{
		// Token: 0x06000989 RID: 2441 RVA: 0x00029EB4 File Offset: 0x000280B4
		protected override void UpdateData(SiteView.ViewData view_data)
		{
			if (this.IsInitialised)
			{
				return;
			}
			this.IsInitialised = true;
			SiteView.ViewData data = this.Data;
			this.Data = view_data;
			Transform transform = this.Container.transform;
			Quaternion rotation = transform.rotation;
			transform.rotation = Quaternion.identity;
			this.LayoutBuilder = new LayoutBuilder(this.Data.Floorplan, this.Prefabs, this.Container);
			this.LayoutBuilder.Build();
			this.Container.transform.rotation = rotation;
			int num = 0;
			foreach (KeyValuePair<LayoutPosition, Room> keyValuePair in this.LayoutBuilder.Blueprint.Tiles)
			{
				if (LayoutHelpers.IsInside(keyValuePair.Value.Type, false))
				{
					num++;
				}
			}
			RestaurantSetting restaurantSetting;
			if (this.Setting != null && GameData.Main.TryGet<RestaurantSetting>(view_data.Setting, out restaurantSetting, false))
			{
				this.Setting.text = string.Format("{0}\n{1}sqm", restaurantSetting.Name, num);
			}
			if (this.Seed != null && this.SeedDisplay != null)
			{
				bool flag = view_data.ShowSeed && view_data.Seed.IsSet;
				if (PlatformSettings.ShowSeeds)
				{
					this.SeedDisplay.SetActive(flag);
				}
				else
				{
					this.SeedDisplay.SetActive(false);
				}
				this.Seed.text = (flag ? view_data.Seed.StrValue : "");
			}
			if (this.Animator != null)
			{
				this.Animator.Update(0f);
			}
		}

		// Token: 0x0600098A RID: 2442 RVA: 0x0002A078 File Offset: 0x00028278
		protected override void OnDestroy()
		{
			base.OnDestroy();
			LayoutBuilder layoutBuilder = this.LayoutBuilder;
			if (layoutBuilder == null)
			{
				return;
			}
			layoutBuilder.Dispose();
		}

		// Token: 0x04000855 RID: 2133
		[SerializeField]
		[Header("References")]
		private LayoutPrefabSet Prefabs;

		// Token: 0x04000856 RID: 2134
		[SerializeField]
		private Transform Container;

		// Token: 0x04000857 RID: 2135
		[SerializeField]
		private TextMeshPro Setting;

		// Token: 0x04000858 RID: 2136
		[SerializeField]
		private TextMeshPro Seed;

		// Token: 0x04000859 RID: 2137
		[SerializeField]
		private GameObject SeedDisplay;

		// Token: 0x0400085A RID: 2138
		[SerializeField]
		private Animator Animator;

		// Token: 0x0400085B RID: 2139
		[Header("State")]
		private SiteView.ViewData Data;

		// Token: 0x0400085C RID: 2140
		private bool IsInitialised;

		// Token: 0x0400085D RID: 2141
		private LayoutBuilder LayoutBuilder;

		// Token: 0x02000318 RID: 792
		public class UpdateView : ViewSystemBase
		{
			// Token: 0x0600098C RID: 2444 RVA: 0x0002A098 File Offset: 0x00028298
			protected override void Initialise()
			{
				base.Initialise();
				this.Blueprint = LayoutBlueprint.New;
			}

			// Token: 0x0600098D RID: 2445 RVA: 0x0002A0AC File Offset: 0x000282AC
			protected override void OnUpdate()
			{
				ForEachLambdaJobDescription entities = base.Entities;
				SiteView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0 <>c__DisplayClass_OnUpdate_LambdaJob = default(SiteView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0);
				<>c__DisplayClass_OnUpdate_LambdaJob.ScheduleTimeInitialize(this);
				base.CompleteDependency();
				EntityQuery entityQuery = this.<>OnUpdate_LambdaJob0_entityQuery;
				InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst = SiteView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst;
				this.<>OnUpdate_LambdaJob0_profilerMarker.Begin();
				try
				{
					InternalCompilerInterface.RunJobChunk<SiteView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0>(ref <>c__DisplayClass_OnUpdate_LambdaJob, entityQuery, s_RunWithoutJobSystemDelegateFieldNoBurst);
				}
				finally
				{
					this.<>OnUpdate_LambdaJob0_profilerMarker.End();
				}
				ForEachLambdaJobDescription entities2 = base.Entities;
				SiteView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob1 <>c__DisplayClass_OnUpdate_LambdaJob2 = default(SiteView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob1);
				<>c__DisplayClass_OnUpdate_LambdaJob2.ScheduleTimeInitialize(this);
				base.CompleteDependency();
				EntityQuery entityQuery2 = this.<>OnUpdate_LambdaJob1_entityQuery;
				InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst2 = SiteView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob1.s_RunWithoutJobSystemDelegateFieldNoBurst;
				this.<>OnUpdate_LambdaJob1_profilerMarker.Begin();
				try
				{
					InternalCompilerInterface.RunJobChunk<SiteView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob1>(ref <>c__DisplayClass_OnUpdate_LambdaJob2, entityQuery2, s_RunWithoutJobSystemDelegateFieldNoBurst2);
				}
				finally
				{
					this.<>OnUpdate_LambdaJob1_profilerMarker.End();
				}
			}

			// Token: 0x06000991 RID: 2449 RVA: 0x0002A2A4 File Offset: 0x000284A4
			protected internal override void OnCreateForCompiler()
			{
				base.OnCreateForCompiler();
				this.<>OnUpdate_LambdaJob0_entityQuery = SiteView.UpdateView.<>GetEntityQuery_ForOnUpdate_LambdaJob0_From(this);
				SiteView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst = new InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate(SiteView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem);
				this.<>OnUpdate_LambdaJob0_profilerMarker = new ProfilerMarker("OnUpdate_LambdaJob0");
				this.<>OnUpdate_LambdaJob1_entityQuery = SiteView.UpdateView.<>GetEntityQuery_ForOnUpdate_LambdaJob1_From(this);
				SiteView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob1.s_RunWithoutJobSystemDelegateFieldNoBurst = new InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate(SiteView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob1.RunWithoutJobSystem);
				this.<>OnUpdate_LambdaJob1_profilerMarker = new ProfilerMarker("OnUpdate_LambdaJob1");
			}

			// Token: 0x06000992 RID: 2450 RVA: 0x0002A314 File Offset: 0x00028514
			public static EntityQuery <>GetEntityQuery_ForOnUpdate_LambdaJob0_From(ComponentSystemBase componentSystem)
			{
				EntityQueryDesc[] array = new EntityQueryDesc[1];
				EntityQueryDesc entityQueryDesc = new EntityQueryDesc();
				array[0] = entityQueryDesc;
				entityQueryDesc.All = new ComponentType[]
				{
					ComponentType.ReadOnly<CSite>(),
					ComponentType.ReadWrite<CLinkedView>()
				};
				return componentSystem.GetEntityQuery(array);
			}

			// Token: 0x06000993 RID: 2451 RVA: 0x0002A388 File Offset: 0x00028588
			public static EntityQuery <>GetEntityQuery_ForOnUpdate_LambdaJob1_From(ComponentSystemBase componentSystem)
			{
				EntityQueryDesc[] array = new EntityQueryDesc[1];
				EntityQueryDesc entityQueryDesc = new EntityQueryDesc();
				array[0] = entityQueryDesc;
				entityQueryDesc.All = new ComponentType[]
				{
					ComponentType.ReadOnly<CLayoutInfo>(),
					ComponentType.ReadWrite<CLinkedView>()
				};
				return componentSystem.GetEntityQuery(array);
			}

			// Token: 0x0400085E RID: 2142
			private LayoutBlueprint Blueprint;

			// Token: 0x0400085F RID: 2143
			private EntityQuery <>OnUpdate_LambdaJob0_entityQuery;

			// Token: 0x04000860 RID: 2144
			private ProfilerMarker <>OnUpdate_LambdaJob0_profilerMarker;

			// Token: 0x04000861 RID: 2145
			private EntityQuery <>OnUpdate_LambdaJob1_entityQuery;

			// Token: 0x04000862 RID: 2146
			private ProfilerMarker <>OnUpdate_LambdaJob1_profilerMarker;

			// Token: 0x02000319 RID: 793
			[DOTSCompilerGenerated]
			private struct <>c__DisplayClass_OnUpdate_LambdaJob0 : IJobChunk
			{
				// Token: 0x06000994 RID: 2452 RVA: 0x0002A3FB File Offset: 0x000285FB
				public void OriginalLambdaBody(Entity entity, int entityInQueryIndex, ref CLinkedView linked_view, [In] ref CSite layout)
				{
					this.hostInstance.<OnUpdate>b__2_0(entity, entityInQueryIndex, ref linked_view, in layout);
				}

				// Token: 0x06000995 RID: 2453 RVA: 0x0002A418 File Offset: 0x00028618
				public unsafe void Execute(ArchetypeChunk chunk, int chunkIndex, int firstEntityIndex)
				{
					SiteView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes = this._lambdaParameterValueProviders.PrepareToExecuteOnEntitiesInMethod(ref chunk, chunkIndex, firstEntityIndex);
					this._runtimes = &runtimes;
					this.IterateEntities(ref chunk, ref *this._runtimes);
				}

				// Token: 0x06000996 RID: 2454 RVA: 0x0002A45C File Offset: 0x0002865C
				public unsafe void IterateEntities(ref ArchetypeChunk chunk, ref SiteView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes)
				{
					int count = chunk.Count;
					for (int i = 0; i < count; i++)
					{
						this.OriginalLambdaBody(*runtimes.runtime_entity.For(i), runtimes.runtime_entityInQueryIndex.For(i), runtimes.runtime_linked_view.For(i), runtimes.runtime_layout.For(i));
					}
				}

				// Token: 0x06000997 RID: 2455 RVA: 0x0002A4DE File Offset: 0x000286DE
				public void ScheduleTimeInitialize(SiteView.UpdateView componentSystem)
				{
					this._lambdaParameterValueProviders.ScheduleTimeInitialize(componentSystem);
					this.hostInstance = componentSystem;
				}

				// Token: 0x06000998 RID: 2456 RVA: 0x0002A4F8 File Offset: 0x000286F8
				public unsafe static void RunWithoutJobSystem(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
				{
					ref SiteView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0 ptr = ref UnsafeUtility.AsRef<SiteView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0>(jobData);
					(ref ptr).RunWithoutJobs(ref *archetypeChunkIterator);
				}

				// Token: 0x04000863 RID: 2147
				public SiteView.UpdateView hostInstance;

				// Token: 0x04000864 RID: 2148
				private SiteView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders _lambdaParameterValueProviders;

				// Token: 0x04000865 RID: 2149
				[NativeDisableUnsafePtrRestriction]
				private unsafe SiteView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes* _runtimes;

				// Token: 0x04000866 RID: 2150
				static InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst;

				// Token: 0x0200031A RID: 794
				private struct LambdaParameterValueProviders
				{
					// Token: 0x06000999 RID: 2457 RVA: 0x0002A519 File Offset: 0x00028719
					public void ScheduleTimeInitialize(SiteView.UpdateView componentSystem)
					{
						this.forParameter_entity.ScheduleTimeInitialize(componentSystem, true);
						this.forParameter_entityInQueryIndex.ScheduleTimeInitialize(componentSystem, true);
						this.forParameter_linked_view.ScheduleTimeInitialize(componentSystem, false);
						this.forParameter_layout.ScheduleTimeInitialize(componentSystem, true);
					}

					// Token: 0x0600099A RID: 2458 RVA: 0x0002A550 File Offset: 0x00028750
					public SiteView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes PrepareToExecuteOnEntitiesInMethod(ref ArchetypeChunk p0, int p1, int p2)
					{
						return new SiteView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes
						{
							runtime_entity = this.forParameter_entity.PrepareToExecuteOnEntitiesIn(ref p0),
							runtime_entityInQueryIndex = this.forParameter_entityInQueryIndex.PrepareToExecuteOnEntitiesIn(ref p0, p1, p2),
							runtime_linked_view = this.forParameter_linked_view.PrepareToExecuteOnEntitiesIn(ref p0),
							runtime_layout = this.forParameter_layout.PrepareToExecuteOnEntitiesIn(ref p0)
						};
					}

					// Token: 0x04000867 RID: 2151
					[ReadOnly]
					private LambdaParameterValueProvider_Entity forParameter_entity;

					// Token: 0x04000868 RID: 2152
					[ReadOnly]
					private LambdaParameterValueProvider_EntityInQueryIndex forParameter_entityInQueryIndex;

					// Token: 0x04000869 RID: 2153
					private LambdaParameterValueProvider_IComponentData<CLinkedView> forParameter_linked_view;

					// Token: 0x0400086A RID: 2154
					[ReadOnly]
					private LambdaParameterValueProvider_IComponentData<CSite> forParameter_layout;

					// Token: 0x0200031B RID: 795
					public struct Runtimes
					{
						// Token: 0x0400086B RID: 2155
						public LambdaParameterValueProvider_Entity.Runtime runtime_entity;

						// Token: 0x0400086C RID: 2156
						public LambdaParameterValueProvider_EntityInQueryIndex.Runtime runtime_entityInQueryIndex;

						// Token: 0x0400086D RID: 2157
						public LambdaParameterValueProvider_IComponentData<CLinkedView>.Runtime runtime_linked_view;

						// Token: 0x0400086E RID: 2158
						public LambdaParameterValueProvider_IComponentData<CSite>.Runtime runtime_layout;
					}
				}
			}

			// Token: 0x0200031C RID: 796
			[DOTSCompilerGenerated]
			private struct <>c__DisplayClass_OnUpdate_LambdaJob1 : IJobChunk
			{
				// Token: 0x0600099B RID: 2459 RVA: 0x0002A5C1 File Offset: 0x000287C1
				public void OriginalLambdaBody(Entity entity, int entityInQueryIndex, ref CLinkedView linked_view, [In] ref CLayoutInfo layout)
				{
					this.hostInstance.<OnUpdate>b__2_1(entity, entityInQueryIndex, ref linked_view, in layout);
				}

				// Token: 0x0600099C RID: 2460 RVA: 0x0002A5E0 File Offset: 0x000287E0
				public unsafe void Execute(ArchetypeChunk chunk, int chunkIndex, int firstEntityIndex)
				{
					SiteView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob1.LambdaParameterValueProviders.Runtimes runtimes = this._lambdaParameterValueProviders.PrepareToExecuteOnEntitiesInMethod(ref chunk, chunkIndex, firstEntityIndex);
					this._runtimes = &runtimes;
					this.IterateEntities(ref chunk, ref *this._runtimes);
				}

				// Token: 0x0600099D RID: 2461 RVA: 0x0002A624 File Offset: 0x00028824
				public unsafe void IterateEntities(ref ArchetypeChunk chunk, ref SiteView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob1.LambdaParameterValueProviders.Runtimes runtimes)
				{
					int count = chunk.Count;
					for (int i = 0; i < count; i++)
					{
						this.OriginalLambdaBody(*runtimes.runtime_entity.For(i), runtimes.runtime_entityInQueryIndex.For(i), runtimes.runtime_linked_view.For(i), runtimes.runtime_layout.For(i));
					}
				}

				// Token: 0x0600099E RID: 2462 RVA: 0x0002A6A6 File Offset: 0x000288A6
				public void ScheduleTimeInitialize(SiteView.UpdateView componentSystem)
				{
					this._lambdaParameterValueProviders.ScheduleTimeInitialize(componentSystem);
					this.hostInstance = componentSystem;
				}

				// Token: 0x0600099F RID: 2463 RVA: 0x0002A6C0 File Offset: 0x000288C0
				public unsafe static void RunWithoutJobSystem(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
				{
					ref SiteView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob1 ptr = ref UnsafeUtility.AsRef<SiteView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob1>(jobData);
					(ref ptr).RunWithoutJobs(ref *archetypeChunkIterator);
				}

				// Token: 0x0400086F RID: 2159
				public SiteView.UpdateView hostInstance;

				// Token: 0x04000870 RID: 2160
				private SiteView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob1.LambdaParameterValueProviders _lambdaParameterValueProviders;

				// Token: 0x04000871 RID: 2161
				[NativeDisableUnsafePtrRestriction]
				private unsafe SiteView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob1.LambdaParameterValueProviders.Runtimes* _runtimes;

				// Token: 0x04000872 RID: 2162
				static InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst;

				// Token: 0x0200031D RID: 797
				private struct LambdaParameterValueProviders
				{
					// Token: 0x060009A0 RID: 2464 RVA: 0x0002A6E1 File Offset: 0x000288E1
					public void ScheduleTimeInitialize(SiteView.UpdateView componentSystem)
					{
						this.forParameter_entity.ScheduleTimeInitialize(componentSystem, true);
						this.forParameter_entityInQueryIndex.ScheduleTimeInitialize(componentSystem, true);
						this.forParameter_linked_view.ScheduleTimeInitialize(componentSystem, false);
						this.forParameter_layout.ScheduleTimeInitialize(componentSystem, true);
					}

					// Token: 0x060009A1 RID: 2465 RVA: 0x0002A718 File Offset: 0x00028918
					public SiteView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob1.LambdaParameterValueProviders.Runtimes PrepareToExecuteOnEntitiesInMethod(ref ArchetypeChunk p0, int p1, int p2)
					{
						return new SiteView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob1.LambdaParameterValueProviders.Runtimes
						{
							runtime_entity = this.forParameter_entity.PrepareToExecuteOnEntitiesIn(ref p0),
							runtime_entityInQueryIndex = this.forParameter_entityInQueryIndex.PrepareToExecuteOnEntitiesIn(ref p0, p1, p2),
							runtime_linked_view = this.forParameter_linked_view.PrepareToExecuteOnEntitiesIn(ref p0),
							runtime_layout = this.forParameter_layout.PrepareToExecuteOnEntitiesIn(ref p0)
						};
					}

					// Token: 0x04000873 RID: 2163
					[ReadOnly]
					private LambdaParameterValueProvider_Entity forParameter_entity;

					// Token: 0x04000874 RID: 2164
					[ReadOnly]
					private LambdaParameterValueProvider_EntityInQueryIndex forParameter_entityInQueryIndex;

					// Token: 0x04000875 RID: 2165
					private LambdaParameterValueProvider_IComponentData<CLinkedView> forParameter_linked_view;

					// Token: 0x04000876 RID: 2166
					[ReadOnly]
					private LambdaParameterValueProvider_IComponentData<CLayoutInfo> forParameter_layout;

					// Token: 0x0200031E RID: 798
					public struct Runtimes
					{
						// Token: 0x04000877 RID: 2167
						public LambdaParameterValueProvider_Entity.Runtime runtime_entity;

						// Token: 0x04000878 RID: 2168
						public LambdaParameterValueProvider_EntityInQueryIndex.Runtime runtime_entityInQueryIndex;

						// Token: 0x04000879 RID: 2169
						public LambdaParameterValueProvider_IComponentData<CLinkedView>.Runtime runtime_linked_view;

						// Token: 0x0400087A RID: 2170
						public LambdaParameterValueProvider_IComponentData<CLayoutInfo>.Runtime runtime_layout;
					}
				}
			}
		}

		// Token: 0x0200031F RID: 799
		[MessagePackObject(false)]
		[Serializable]
		public struct ViewData : IViewData, IViewResponseData
		{
			// Token: 0x0400087B RID: 2171
			[Key(1)]
			public LayoutBlueprint Floorplan;

			// Token: 0x0400087C RID: 2172
			[Key(2)]
			public int Setting;

			// Token: 0x0400087D RID: 2173
			[Key(3)]
			public Seed Seed;

			// Token: 0x0400087E RID: 2174
			[Key(4)]
			public bool ShowSeed;
		}
	}
}
