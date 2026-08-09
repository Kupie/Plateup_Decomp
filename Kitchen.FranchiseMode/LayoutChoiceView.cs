using System;
using System.Runtime.InteropServices;
using Kitchen.Layouts;
using KitchenData;
using MessagePack;
using TMPro;
using Unity.Collections;
using Unity.Collections.LowLevel.Unsafe;
using Unity.Entities;
using Unity.Entities.CodeGeneratedJobForEach;
using Unity.Profiling;
using UnityEngine;

namespace Kitchen
{
	// Token: 0x02000163 RID: 355
	[Serializable]
	public class LayoutChoiceView : UpdatableObjectView<LayoutChoiceView.ViewData>
	{
		// Token: 0x060003FF RID: 1023 RVA: 0x000177F0 File Offset: 0x000159F0
		protected override void UpdateData(LayoutChoiceView.ViewData data)
		{
			this.Data = data;
			RestaurantSetting restaurantSetting;
			if (!GameData.Main.TryGet<RestaurantSetting>(data.SettingID, out restaurantSetting, true))
			{
				return;
			}
			this.Label.text = restaurantSetting.Name;
			if (this.Renderer != null)
			{
				LayoutBlueprint layoutBlueprint = data.Blueprint.Deserialise();
				base.RegisterDisposable<Material>(this.Renderer.material).SetTexture(LayoutChoiceView.Image, PrefabSnapshot.GetLayoutSnapshot(this.DisplayPrefab, layoutBlueprint));
			}
			if (this.SeedIcon != null)
			{
				this.SeedIcon.gameObject.SetActive(data.ShowSeed && data.Seed.IsSet);
			}
		}

		// Token: 0x040003D9 RID: 985
		[SerializeField]
		[Header("References")]
		private MeshRenderer Renderer;

		// Token: 0x040003DA RID: 986
		[SerializeField]
		private TextMeshPro Label;

		// Token: 0x040003DB RID: 987
		[SerializeField]
		private TextMeshPro SeedIcon;

		// Token: 0x040003DC RID: 988
		[SerializeField]
		private SiteView DisplayPrefab;

		// Token: 0x040003DD RID: 989
		[Header("State")]
		private LayoutChoiceView.ViewData Data;

		// Token: 0x040003DE RID: 990
		private static readonly int Image = Shader.PropertyToID("_Image");

		// Token: 0x02000164 RID: 356
		public class UpdateView : IncrementalViewSystemBase<LayoutChoiceView.ViewData>
		{
			// Token: 0x06000402 RID: 1026 RVA: 0x000178BC File Offset: 0x00015ABC
			protected override void OnUpdate()
			{
				if (this.Blueprint == null)
				{
					this.Blueprint = LayoutBlueprint.New;
				}
				ForEachLambdaJobDescription entities = base.Entities;
				LayoutChoiceView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0 <>c__DisplayClass_OnUpdate_LambdaJob = default(LayoutChoiceView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0);
				<>c__DisplayClass_OnUpdate_LambdaJob.ScheduleTimeInitialize(this);
				base.CompleteDependency();
				EntityQuery entityQuery = this.<>OnUpdate_LambdaJob0_entityQuery;
				InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst = LayoutChoiceView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst;
				this.<>OnUpdate_LambdaJob0_profilerMarker.Begin();
				try
				{
					InternalCompilerInterface.RunJobChunk<LayoutChoiceView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0>(ref <>c__DisplayClass_OnUpdate_LambdaJob, entityQuery, s_RunWithoutJobSystemDelegateFieldNoBurst);
				}
				finally
				{
					this.<>OnUpdate_LambdaJob0_profilerMarker.End();
				}
			}

			// Token: 0x06000405 RID: 1029 RVA: 0x000179E8 File Offset: 0x00015BE8
			protected internal override void OnCreateForCompiler()
			{
				base.OnCreateForCompiler();
				this.<>OnUpdate_LambdaJob0_entityQuery = LayoutChoiceView.UpdateView.<>GetEntityQuery_ForOnUpdate_LambdaJob0_From(this);
				LayoutChoiceView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst = new InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate(LayoutChoiceView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem);
				this.<>OnUpdate_LambdaJob0_profilerMarker = new ProfilerMarker("OnUpdate_LambdaJob0");
			}

			// Token: 0x06000406 RID: 1030 RVA: 0x00017A20 File Offset: 0x00015C20
			public static EntityQuery <>GetEntityQuery_ForOnUpdate_LambdaJob0_From(ComponentSystemBase componentSystem)
			{
				EntityQueryDesc[] array = new EntityQueryDesc[1];
				EntityQueryDesc entityQueryDesc = new EntityQueryDesc();
				array[0] = entityQueryDesc;
				entityQueryDesc.All = new ComponentType[]
				{
					ComponentType.ReadWrite<CLinkedView>(),
					ComponentType.ReadOnly<CItemLayoutMap>(),
					ComponentType.ReadOnly<CSetting>()
				};
				return componentSystem.GetEntityQuery(array);
			}

			// Token: 0x040003DF RID: 991
			private LayoutBlueprint Blueprint;

			// Token: 0x040003E0 RID: 992
			private EntityQuery <>OnUpdate_LambdaJob0_entityQuery;

			// Token: 0x040003E1 RID: 993
			private ProfilerMarker <>OnUpdate_LambdaJob0_profilerMarker;

			// Token: 0x02000165 RID: 357
			[DOTSCompilerGenerated]
			private struct <>c__DisplayClass_OnUpdate_LambdaJob0 : IJobChunk
			{
				// Token: 0x06000407 RID: 1031 RVA: 0x00017AA3 File Offset: 0x00015CA3
				public void OriginalLambdaBody(Entity entity, int entityInQueryIndex, ref CLinkedView linked, [In] ref CItemLayoutMap layout, [In] ref CSetting setting)
				{
					this.hostInstance.<OnUpdate>b__1_0(entity, entityInQueryIndex, ref linked, in layout, in setting);
				}

				// Token: 0x06000408 RID: 1032 RVA: 0x00017AC4 File Offset: 0x00015CC4
				public unsafe void Execute(ArchetypeChunk chunk, int chunkIndex, int firstEntityIndex)
				{
					LayoutChoiceView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes = this._lambdaParameterValueProviders.PrepareToExecuteOnEntitiesInMethod(ref chunk, chunkIndex, firstEntityIndex);
					this._runtimes = &runtimes;
					this.IterateEntities(ref chunk, ref *this._runtimes);
				}

				// Token: 0x06000409 RID: 1033 RVA: 0x00017B08 File Offset: 0x00015D08
				public unsafe void IterateEntities(ref ArchetypeChunk chunk, ref LayoutChoiceView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes)
				{
					int count = chunk.Count;
					for (int i = 0; i < count; i++)
					{
						this.OriginalLambdaBody(*runtimes.runtime_entity.For(i), runtimes.runtime_entityInQueryIndex.For(i), runtimes.runtime_linked.For(i), runtimes.runtime_layout.For(i), runtimes.runtime_setting.For(i));
					}
				}

				// Token: 0x0600040A RID: 1034 RVA: 0x00017B99 File Offset: 0x00015D99
				public void ScheduleTimeInitialize(LayoutChoiceView.UpdateView componentSystem)
				{
					this._lambdaParameterValueProviders.ScheduleTimeInitialize(componentSystem);
					this.hostInstance = componentSystem;
				}

				// Token: 0x0600040B RID: 1035 RVA: 0x00017BB4 File Offset: 0x00015DB4
				public unsafe static void RunWithoutJobSystem(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
				{
					ref LayoutChoiceView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0 ptr = ref UnsafeUtility.AsRef<LayoutChoiceView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0>(jobData);
					(ref ptr).RunWithoutJobs(ref *archetypeChunkIterator);
				}

				// Token: 0x040003E2 RID: 994
				public LayoutChoiceView.UpdateView hostInstance;

				// Token: 0x040003E3 RID: 995
				private LayoutChoiceView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders _lambdaParameterValueProviders;

				// Token: 0x040003E4 RID: 996
				[NativeDisableUnsafePtrRestriction]
				private unsafe LayoutChoiceView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes* _runtimes;

				// Token: 0x040003E5 RID: 997
				static InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst;

				// Token: 0x02000166 RID: 358
				private struct LambdaParameterValueProviders
				{
					// Token: 0x0600040C RID: 1036 RVA: 0x00017BD8 File Offset: 0x00015DD8
					public void ScheduleTimeInitialize(LayoutChoiceView.UpdateView componentSystem)
					{
						this.forParameter_entity.ScheduleTimeInitialize(componentSystem, true);
						this.forParameter_entityInQueryIndex.ScheduleTimeInitialize(componentSystem, true);
						this.forParameter_linked.ScheduleTimeInitialize(componentSystem, false);
						this.forParameter_layout.ScheduleTimeInitialize(componentSystem, true);
						this.forParameter_setting.ScheduleTimeInitialize(componentSystem, true);
					}

					// Token: 0x0600040D RID: 1037 RVA: 0x00017C28 File Offset: 0x00015E28
					public LayoutChoiceView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes PrepareToExecuteOnEntitiesInMethod(ref ArchetypeChunk p0, int p1, int p2)
					{
						return new LayoutChoiceView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes
						{
							runtime_entity = this.forParameter_entity.PrepareToExecuteOnEntitiesIn(ref p0),
							runtime_entityInQueryIndex = this.forParameter_entityInQueryIndex.PrepareToExecuteOnEntitiesIn(ref p0, p1, p2),
							runtime_linked = this.forParameter_linked.PrepareToExecuteOnEntitiesIn(ref p0),
							runtime_layout = this.forParameter_layout.PrepareToExecuteOnEntitiesIn(ref p0),
							runtime_setting = this.forParameter_setting.PrepareToExecuteOnEntitiesIn(ref p0)
						};
					}

					// Token: 0x040003E6 RID: 998
					[ReadOnly]
					private LambdaParameterValueProvider_Entity forParameter_entity;

					// Token: 0x040003E7 RID: 999
					[ReadOnly]
					private LambdaParameterValueProvider_EntityInQueryIndex forParameter_entityInQueryIndex;

					// Token: 0x040003E8 RID: 1000
					private LambdaParameterValueProvider_IComponentData<CLinkedView> forParameter_linked;

					// Token: 0x040003E9 RID: 1001
					[ReadOnly]
					private LambdaParameterValueProvider_IComponentData<CItemLayoutMap> forParameter_layout;

					// Token: 0x040003EA RID: 1002
					[ReadOnly]
					private LambdaParameterValueProvider_IComponentData<CSetting> forParameter_setting;

					// Token: 0x02000167 RID: 359
					public struct Runtimes
					{
						// Token: 0x040003EB RID: 1003
						public LambdaParameterValueProvider_Entity.Runtime runtime_entity;

						// Token: 0x040003EC RID: 1004
						public LambdaParameterValueProvider_EntityInQueryIndex.Runtime runtime_entityInQueryIndex;

						// Token: 0x040003ED RID: 1005
						public LambdaParameterValueProvider_IComponentData<CLinkedView>.Runtime runtime_linked;

						// Token: 0x040003EE RID: 1006
						public LambdaParameterValueProvider_IComponentData<CItemLayoutMap>.Runtime runtime_layout;

						// Token: 0x040003EF RID: 1007
						public LambdaParameterValueProvider_IComponentData<CSetting>.Runtime runtime_setting;
					}
				}
			}
		}

		// Token: 0x02000168 RID: 360
		[MessagePackObject(false)]
		[Serializable]
		public struct ViewData : ISpecificViewData, IViewData, IViewResponseData, IViewData.ICheckForChanges<LayoutChoiceView.ViewData>
		{
			// Token: 0x0600040E RID: 1038 RVA: 0x00017CAE File Offset: 0x00015EAE
			public IUpdatableObject GetRelevantSubview(IObjectView view)
			{
				return view.GetSubView<LayoutChoiceView>(false);
			}

			// Token: 0x0600040F RID: 1039 RVA: 0x00017CB8 File Offset: 0x00015EB8
			public bool IsChangedFrom(LayoutChoiceView.ViewData check)
			{
				return this.Blueprint != check.Blueprint || this.SettingID != check.SettingID || this.Seed.IntValue != check.Seed.IntValue || this.ShowSeed != check.ShowSeed;
			}

			// Token: 0x040003F0 RID: 1008
			[Key(1)]
			public SerialisedLayoutBlueprint Blueprint;

			// Token: 0x040003F1 RID: 1009
			[Key(2)]
			public int SettingID;

			// Token: 0x040003F2 RID: 1010
			[Key(3)]
			public Seed Seed;

			// Token: 0x040003F3 RID: 1011
			[Key(4)]
			public bool ShowSeed;
		}
	}
}
