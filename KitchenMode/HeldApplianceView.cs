using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using KitchenData;
using MessagePack;
using Unity.Collections;
using Unity.Collections.LowLevel.Unsafe;
using Unity.Entities;
using Unity.Entities.CodeGeneratedJobForEach;
using Unity.Profiling;
using UnityEngine;

namespace Kitchen
{
	// Token: 0x02000321 RID: 801
	[Serializable]
	public class HeldApplianceView : UpdatableObjectView<HeldApplianceView.ViewData>
	{
		// Token: 0x06000919 RID: 2329 RVA: 0x000253F8 File Offset: 0x000235F8
		protected override void UpdateData(HeldApplianceView.ViewData view_data)
		{
			HeldApplianceView.ViewData data = this.Data;
			this.Data = view_data;
			if (this.Data.ID != data.ID || this.Data.DrawUsing != data.DrawUsing)
			{
				Appliance appliance;
				if (GameData.Main.TryGet<Appliance>(this.Data.ID, out appliance, false))
				{
					if (appliance.HeldAppliancePrefab != null)
					{
						Transform parent = this.Container.transform.parent;
						if (this.Container != null)
						{
							global::UnityEngine.Object.Destroy(this.Container);
						}
						GameObject gameObject = appliance.HeldAppliancePrefab;
						Decor decor;
						if (this.Data.DrawUsing != 0 && GameData.Main.TryGet<Decor>(this.Data.DrawUsing, out decor, true))
						{
							gameObject = GameData.Main.DecoratorPrefabView.GetPrefab(decor);
						}
						this.Container = global::UnityEngine.Object.Instantiate<GameObject>(gameObject);
						this.Container.transform.parent = parent;
						this.Container.transform.localScale = Vector3.one;
						this.Container.transform.localPosition = Vector3.zero;
						this.Container.transform.localRotation = Quaternion.identity;
						this.DefaultContainer.SetActive(false);
					}
					else
					{
						foreach (Renderer renderer in this.IconRenderers)
						{
							base.RegisterDisposable<Material>(renderer.material);
							renderer.material.SetTexture(HeldApplianceView.Image, PrefabSnapshot.GetSnapshot(GameData.Main.GetPrefab(this.Data.ID), false));
						}
						this.Container.SetActive(false);
						this.DefaultContainer.SetActive(true);
					}
				}
				base.PurgeComponentCache();
			}
		}

		// Token: 0x0600091A RID: 2330 RVA: 0x0000224F File Offset: 0x0000044F
		public override void SetPosition(UpdateViewPositionData pos)
		{
		}

		// Token: 0x0600091B RID: 2331 RVA: 0x0000224F File Offset: 0x0000044F
		protected override void UpdatePosition()
		{
		}

		// Token: 0x0400085F RID: 2143
		[SerializeField]
		[Header("References")]
		private GameObject Container;

		// Token: 0x04000860 RID: 2144
		[SerializeField]
		private GameObject DefaultContainer;

		// Token: 0x04000861 RID: 2145
		[SerializeField]
		private List<Renderer> IconRenderers;

		// Token: 0x04000862 RID: 2146
		[Header("State")]
		private HeldApplianceView.ViewData Data;

		// Token: 0x04000863 RID: 2147
		private static readonly int Image = Shader.PropertyToID("_Image");

		// Token: 0x02000322 RID: 802
		public class UpdateHeldApplianceView : IncrementalViewSystemBase<HeldApplianceView.ViewData>
		{
			// Token: 0x0600091E RID: 2334 RVA: 0x000255F8 File Offset: 0x000237F8
			protected override void OnUpdate()
			{
				ForEachLambdaJobDescription entities = base.Entities;
				HeldApplianceView.UpdateHeldApplianceView.<>c__DisplayClass_OnUpdate_LambdaJob0 <>c__DisplayClass_OnUpdate_LambdaJob = default(HeldApplianceView.UpdateHeldApplianceView.<>c__DisplayClass_OnUpdate_LambdaJob0);
				<>c__DisplayClass_OnUpdate_LambdaJob.ScheduleTimeInitialize(this);
				base.CompleteDependency();
				EntityQuery entityQuery = this.<>OnUpdate_LambdaJob0_entityQuery;
				InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst = HeldApplianceView.UpdateHeldApplianceView.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst;
				this.<>OnUpdate_LambdaJob0_profilerMarker.Begin();
				try
				{
					InternalCompilerInterface.RunJobChunk<HeldApplianceView.UpdateHeldApplianceView.<>c__DisplayClass_OnUpdate_LambdaJob0>(ref <>c__DisplayClass_OnUpdate_LambdaJob, entityQuery, s_RunWithoutJobSystemDelegateFieldNoBurst);
				}
				finally
				{
					this.<>OnUpdate_LambdaJob0_profilerMarker.End();
				}
			}

			// Token: 0x06000921 RID: 2337 RVA: 0x000256D3 File Offset: 0x000238D3
			protected internal override void OnCreateForCompiler()
			{
				base.OnCreateForCompiler();
				this.<>OnUpdate_LambdaJob0_entityQuery = HeldApplianceView.UpdateHeldApplianceView.<>GetEntityQuery_ForOnUpdate_LambdaJob0_From(this);
				HeldApplianceView.UpdateHeldApplianceView.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst = new InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate(HeldApplianceView.UpdateHeldApplianceView.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem);
				this.<>OnUpdate_LambdaJob0_profilerMarker = new ProfilerMarker("OnUpdate_LambdaJob0");
			}

			// Token: 0x06000922 RID: 2338 RVA: 0x00025708 File Offset: 0x00023908
			public static EntityQuery <>GetEntityQuery_ForOnUpdate_LambdaJob0_From(ComponentSystemBase componentSystem)
			{
				EntityQueryDesc[] array = new EntityQueryDesc[1];
				EntityQueryDesc entityQueryDesc = new EntityQueryDesc();
				array[0] = entityQueryDesc;
				entityQueryDesc.All = new ComponentType[]
				{
					ComponentType.ReadOnly<CLinkedView>(),
					ComponentType.ReadOnly<CHeldAppliance>(),
					ComponentType.ReadOnly<CAppliance>(),
					ComponentType.ReadOnly<CHeldBy>()
				};
				return componentSystem.GetEntityQuery(array);
			}

			// Token: 0x04000864 RID: 2148
			private EntityQuery <>OnUpdate_LambdaJob0_entityQuery;

			// Token: 0x04000865 RID: 2149
			private ProfilerMarker <>OnUpdate_LambdaJob0_profilerMarker;

			// Token: 0x02000323 RID: 803
			[DOTSCompilerGenerated]
			private struct <>c__DisplayClass_OnUpdate_LambdaJob0 : IJobChunk
			{
				// Token: 0x06000923 RID: 2339 RVA: 0x0002579B File Offset: 0x0002399B
				public void OriginalLambdaBody(Entity entity, int entityInQueryIndex, [In] ref CLinkedView linked_view, [In] ref CHeldAppliance item, [In] ref CAppliance appliance, [In] ref CHeldBy holder)
				{
					this.hostInstance.<OnUpdate>b__0_0(entity, entityInQueryIndex, in linked_view, in item, in appliance, in holder);
				}

				// Token: 0x06000924 RID: 2340 RVA: 0x000257C0 File Offset: 0x000239C0
				public unsafe void Execute(ArchetypeChunk chunk, int chunkIndex, int firstEntityIndex)
				{
					HeldApplianceView.UpdateHeldApplianceView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes = this._lambdaParameterValueProviders.PrepareToExecuteOnEntitiesInMethod(ref chunk, chunkIndex, firstEntityIndex);
					this._runtimes = &runtimes;
					this.IterateEntities(ref chunk, ref *this._runtimes);
				}

				// Token: 0x06000925 RID: 2341 RVA: 0x00025804 File Offset: 0x00023A04
				public unsafe void IterateEntities(ref ArchetypeChunk chunk, ref HeldApplianceView.UpdateHeldApplianceView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes)
				{
					int count = chunk.Count;
					for (int i = 0; i < count; i++)
					{
						Entity entity = *runtimes.runtime_entity.For(i);
						int num = runtimes.runtime_entityInQueryIndex.For(i);
						ref CLinkedView ptr = ref runtimes.runtime_linked_view.For(i);
						CHeldAppliance cheldAppliance = runtimes.runtime_item.For(i);
						this.OriginalLambdaBody(entity, num, ref ptr, ref cheldAppliance, runtimes.runtime_appliance.For(i), runtimes.runtime_holder.For(i));
					}
				}

				// Token: 0x06000926 RID: 2342 RVA: 0x000258AC File Offset: 0x00023AAC
				public void ScheduleTimeInitialize(HeldApplianceView.UpdateHeldApplianceView componentSystem)
				{
					this._lambdaParameterValueProviders.ScheduleTimeInitialize(componentSystem);
					this.hostInstance = componentSystem;
				}

				// Token: 0x06000927 RID: 2343 RVA: 0x000258C4 File Offset: 0x00023AC4
				public unsafe static void RunWithoutJobSystem(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
				{
					ref HeldApplianceView.UpdateHeldApplianceView.<>c__DisplayClass_OnUpdate_LambdaJob0 ptr = ref UnsafeUtility.AsRef<HeldApplianceView.UpdateHeldApplianceView.<>c__DisplayClass_OnUpdate_LambdaJob0>(jobData);
					(ref ptr).RunWithoutJobs(ref *archetypeChunkIterator);
				}

				// Token: 0x04000866 RID: 2150
				public HeldApplianceView.UpdateHeldApplianceView hostInstance;

				// Token: 0x04000867 RID: 2151
				private HeldApplianceView.UpdateHeldApplianceView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders _lambdaParameterValueProviders;

				// Token: 0x04000868 RID: 2152
				[NativeDisableUnsafePtrRestriction]
				private unsafe HeldApplianceView.UpdateHeldApplianceView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes* _runtimes;

				// Token: 0x04000869 RID: 2153
				static InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst;

				// Token: 0x02000324 RID: 804
				private struct LambdaParameterValueProviders
				{
					// Token: 0x06000928 RID: 2344 RVA: 0x000258E8 File Offset: 0x00023AE8
					public void ScheduleTimeInitialize(HeldApplianceView.UpdateHeldApplianceView componentSystem)
					{
						this.forParameter_entity.ScheduleTimeInitialize(componentSystem, true);
						this.forParameter_entityInQueryIndex.ScheduleTimeInitialize(componentSystem, true);
						this.forParameter_linked_view.ScheduleTimeInitialize(componentSystem, true);
						this.forParameter_item.ScheduleTimeInitialize(componentSystem, true);
						this.forParameter_appliance.ScheduleTimeInitialize(componentSystem, true);
						this.forParameter_holder.ScheduleTimeInitialize(componentSystem, true);
					}

					// Token: 0x06000929 RID: 2345 RVA: 0x00025944 File Offset: 0x00023B44
					public HeldApplianceView.UpdateHeldApplianceView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes PrepareToExecuteOnEntitiesInMethod(ref ArchetypeChunk p0, int p1, int p2)
					{
						return new HeldApplianceView.UpdateHeldApplianceView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes
						{
							runtime_entity = this.forParameter_entity.PrepareToExecuteOnEntitiesIn(ref p0),
							runtime_entityInQueryIndex = this.forParameter_entityInQueryIndex.PrepareToExecuteOnEntitiesIn(ref p0, p1, p2),
							runtime_linked_view = this.forParameter_linked_view.PrepareToExecuteOnEntitiesIn(ref p0),
							runtime_item = this.forParameter_item.PrepareToExecuteOnEntitiesIn(ref p0),
							runtime_appliance = this.forParameter_appliance.PrepareToExecuteOnEntitiesIn(ref p0),
							runtime_holder = this.forParameter_holder.PrepareToExecuteOnEntitiesIn(ref p0)
						};
					}

					// Token: 0x0400086A RID: 2154
					[ReadOnly]
					private LambdaParameterValueProvider_Entity forParameter_entity;

					// Token: 0x0400086B RID: 2155
					[ReadOnly]
					private LambdaParameterValueProvider_EntityInQueryIndex forParameter_entityInQueryIndex;

					// Token: 0x0400086C RID: 2156
					[ReadOnly]
					private LambdaParameterValueProvider_IComponentData<CLinkedView> forParameter_linked_view;

					// Token: 0x0400086D RID: 2157
					[ReadOnly]
					private LambdaParameterValueProvider_IComponentData_Tag<CHeldAppliance> forParameter_item;

					// Token: 0x0400086E RID: 2158
					[ReadOnly]
					private LambdaParameterValueProvider_IComponentData<CAppliance> forParameter_appliance;

					// Token: 0x0400086F RID: 2159
					[ReadOnly]
					private LambdaParameterValueProvider_IComponentData<CHeldBy> forParameter_holder;

					// Token: 0x02000325 RID: 805
					public struct Runtimes
					{
						// Token: 0x04000870 RID: 2160
						public LambdaParameterValueProvider_Entity.Runtime runtime_entity;

						// Token: 0x04000871 RID: 2161
						public LambdaParameterValueProvider_EntityInQueryIndex.Runtime runtime_entityInQueryIndex;

						// Token: 0x04000872 RID: 2162
						public LambdaParameterValueProvider_IComponentData<CLinkedView>.Runtime runtime_linked_view;

						// Token: 0x04000873 RID: 2163
						public LambdaParameterValueProvider_IComponentData_Tag<CHeldAppliance>.Runtime runtime_item;

						// Token: 0x04000874 RID: 2164
						public LambdaParameterValueProvider_IComponentData<CAppliance>.Runtime runtime_appliance;

						// Token: 0x04000875 RID: 2165
						public LambdaParameterValueProvider_IComponentData<CHeldBy>.Runtime runtime_holder;
					}
				}
			}
		}

		// Token: 0x02000326 RID: 806
		[MessagePackObject(false)]
		[Serializable]
		public struct ViewData : IViewData, IViewResponseData, IViewData.ICheckForChanges<HeldApplianceView.ViewData>
		{
			// Token: 0x0600092A RID: 2346 RVA: 0x000259DF File Offset: 0x00023BDF
			public bool IsChangedFrom(HeldApplianceView.ViewData check)
			{
				return this.ID == check.ID && this.DrawUsing == check.DrawUsing;
			}

			// Token: 0x04000876 RID: 2166
			[Key(0)]
			public int ID;

			// Token: 0x04000877 RID: 2167
			[Key(1)]
			public int DrawUsing;
		}
	}
}
