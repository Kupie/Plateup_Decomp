using System;
using Kitchen.Layouts;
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
	// Token: 0x02000309 RID: 777
	[Serializable]
	public class LayoutDecorView : UpdatableObjectView<LayoutDecorView.DecorationUpdates>
	{
		// Token: 0x06000959 RID: 2393 RVA: 0x00029230 File Offset: 0x00027430
		private void UpdateDecorations(int room, LayoutMaterialType type, int id)
		{
			if (id == 0)
			{
				return;
			}
			try
			{
				Decor decor;
				if (GameData.Main.TryGet<Decor>(id, out decor, true))
				{
					Material material = decor.Material;
					Material material2 = this.LayoutView.Builder.Materials.Get(room, type, RoomType.NoRoom);
					material2.shader = material.shader;
					material2.CopyPropertiesFromMaterial(material);
				}
			}
			catch
			{
				Debug.LogWarning("Failed to apply decorations");
			}
		}

		// Token: 0x0600095A RID: 2394 RVA: 0x000292A4 File Offset: 0x000274A4
		private void Update()
		{
			if (this.HasUpdatedData && this.LayoutView.IsInitialised)
			{
				this.HasUpdatedData = false;
				foreach (int num in this.Data.Map.Rooms)
				{
					this.UpdateDecorations(num, LayoutMaterialType.Wallpaper, this.Data.Map.Wallpaper(num));
					this.UpdateDecorations(num, LayoutMaterialType.Floor, this.Data.Map.Floor(num));
				}
			}
		}

		// Token: 0x0600095B RID: 2395 RVA: 0x00029348 File Offset: 0x00027548
		protected override void UpdateData(LayoutDecorView.DecorationUpdates view_updates)
		{
			this.Data = view_updates;
			this.HasUpdatedData = true;
		}

		// Token: 0x04000829 RID: 2089
		[Header("References")]
		[SerializeField]
		private LayoutView LayoutView;

		// Token: 0x0400082A RID: 2090
		[Header("State")]
		private LayoutDecorView.DecorationUpdates Data;

		// Token: 0x0400082B RID: 2091
		private bool HasUpdatedData;

		// Token: 0x0200030A RID: 778
		public class UpdateView : IncrementalViewSystemBase<LayoutDecorView.DecorationUpdates>
		{
			// Token: 0x0600095D RID: 2397 RVA: 0x00029360 File Offset: 0x00027560
			protected override void Initialise()
			{
				base.Initialise();
				this.UpdateDecorationEvents = base.GetEntityQuery(new ComponentType[] { typeof(CChangeDecorEvent) });
			}

			// Token: 0x0600095E RID: 2398 RVA: 0x00029390 File Offset: 0x00027590
			protected override void OnUpdate()
			{
				LayoutDecorView.UpdateView.<>c__DisplayClass2_0 CS$<>8__locals1 = default(LayoutDecorView.UpdateView.<>c__DisplayClass2_0);
				CS$<>8__locals1.<>4__this = this;
				using (NativeArray<CChangeDecorEvent> nativeArray = this.UpdateDecorationEvents.ToComponentDataArray<CChangeDecorEvent>(Allocator.TempJob))
				{
					CS$<>8__locals1.map = default(LayoutDecorMap);
					foreach (CChangeDecorEvent cchangeDecorEvent in nativeArray)
					{
						CS$<>8__locals1.map.Apply(cchangeDecorEvent);
					}
					ForEachLambdaJobDescription entities = base.Entities;
					LayoutDecorView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0 <>c__DisplayClass_OnUpdate_LambdaJob = default(LayoutDecorView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0);
					<>c__DisplayClass_OnUpdate_LambdaJob.ScheduleTimeInitialize(this, ref CS$<>8__locals1);
					base.CompleteDependency();
					EntityQuery entityQuery = this.<>OnUpdate_LambdaJob0_entityQuery;
					InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst = LayoutDecorView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst;
					this.<>OnUpdate_LambdaJob0_profilerMarker.Begin();
					try
					{
						InternalCompilerInterface.RunJobChunk<LayoutDecorView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0>(ref <>c__DisplayClass_OnUpdate_LambdaJob, entityQuery, s_RunWithoutJobSystemDelegateFieldNoBurst);
					}
					finally
					{
						this.<>OnUpdate_LambdaJob0_profilerMarker.End();
					}
					<>c__DisplayClass_OnUpdate_LambdaJob.WriteToDisplayClass(ref CS$<>8__locals1);
				}
			}

			// Token: 0x06000960 RID: 2400 RVA: 0x000294E4 File Offset: 0x000276E4
			protected internal override void OnCreateForCompiler()
			{
				base.OnCreateForCompiler();
				this.<>OnUpdate_LambdaJob0_entityQuery = LayoutDecorView.UpdateView.<>GetEntityQuery_ForOnUpdate_LambdaJob0_From(this);
				LayoutDecorView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst = new InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate(LayoutDecorView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem);
				this.<>OnUpdate_LambdaJob0_profilerMarker = new ProfilerMarker("OnUpdate_LambdaJob0");
			}

			// Token: 0x06000961 RID: 2401 RVA: 0x0002951C File Offset: 0x0002771C
			public static EntityQuery <>GetEntityQuery_ForOnUpdate_LambdaJob0_From(ComponentSystemBase componentSystem)
			{
				EntityQueryDesc[] array = new EntityQueryDesc[1];
				EntityQueryDesc entityQueryDesc = new EntityQueryDesc();
				array[0] = entityQueryDesc;
				entityQueryDesc.All = new ComponentType[]
				{
					ComponentType.ReadWrite<CLinkedView>(),
					ComponentType.ReadOnly<CLayoutView>()
				};
				return componentSystem.GetEntityQuery(array);
			}

			// Token: 0x0400082C RID: 2092
			[Key(0)]
			private EntityQuery UpdateDecorationEvents;

			// Token: 0x0400082D RID: 2093
			private EntityQuery <>OnUpdate_LambdaJob0_entityQuery;

			// Token: 0x0400082E RID: 2094
			private ProfilerMarker <>OnUpdate_LambdaJob0_profilerMarker;

			// Token: 0x0200030C RID: 780
			[DOTSCompilerGenerated]
			private struct <>c__DisplayClass_OnUpdate_LambdaJob0 : IJobChunk
			{
				// Token: 0x06000964 RID: 2404 RVA: 0x000295A4 File Offset: 0x000277A4
				internal void OriginalLambdaBody(Entity entity, int entityInQueryIndex, ref CLinkedView linked_view, in CLayoutView layout)
				{
					this.<>4__this.SendUpdate(linked_view, new LayoutDecorView.DecorationUpdates
					{
						Map = this.map
					}, MessageType.ViewUpdate, 0);
				}

				// Token: 0x06000965 RID: 2405 RVA: 0x000295DF File Offset: 0x000277DF
				public void ReadFromDisplayClass(ref LayoutDecorView.UpdateView.<>c__DisplayClass2_0 displayClass)
				{
					this.<>4__this = displayClass.<>4__this;
					this.map = displayClass.map;
				}

				// Token: 0x06000966 RID: 2406 RVA: 0x000295F9 File Offset: 0x000277F9
				public void WriteToDisplayClass(ref LayoutDecorView.UpdateView.<>c__DisplayClass2_0 displayClass)
				{
					displayClass.<>4__this = this.<>4__this;
					displayClass.map = this.map;
				}

				// Token: 0x06000967 RID: 2407 RVA: 0x00029614 File Offset: 0x00027814
				public unsafe void Execute(ArchetypeChunk chunk, int chunkIndex, int firstEntityIndex)
				{
					LayoutDecorView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes = this._lambdaParameterValueProviders.PrepareToExecuteOnEntitiesInMethod(ref chunk, chunkIndex, firstEntityIndex);
					this._runtimes = &runtimes;
					this.IterateEntities(ref chunk, ref *this._runtimes);
				}

				// Token: 0x06000968 RID: 2408 RVA: 0x00029658 File Offset: 0x00027858
				public unsafe void IterateEntities(ref ArchetypeChunk chunk, ref LayoutDecorView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes)
				{
					int count = chunk.Count;
					for (int i = 0; i < count; i++)
					{
						this.OriginalLambdaBody(*runtimes.runtime_entity.For(i), runtimes.runtime_entityInQueryIndex.For(i), runtimes.runtime_linked_view.For(i), runtimes.runtime_layout.For(i));
					}
				}

				// Token: 0x06000969 RID: 2409 RVA: 0x000296DA File Offset: 0x000278DA
				public void ScheduleTimeInitialize(LayoutDecorView.UpdateView componentSystem, ref LayoutDecorView.UpdateView.<>c__DisplayClass2_0 displayClass)
				{
					this._lambdaParameterValueProviders.ScheduleTimeInitialize(componentSystem);
					this.ReadFromDisplayClass(ref displayClass);
				}

				// Token: 0x0600096A RID: 2410 RVA: 0x000296F4 File Offset: 0x000278F4
				public unsafe static void RunWithoutJobSystem(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
				{
					ref LayoutDecorView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0 ptr = ref UnsafeUtility.AsRef<LayoutDecorView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0>(jobData);
					(ref ptr).RunWithoutJobs(ref *archetypeChunkIterator);
				}

				// Token: 0x04000831 RID: 2097
				public LayoutDecorView.UpdateView <>4__this;

				// Token: 0x04000832 RID: 2098
				public LayoutDecorMap map;

				// Token: 0x04000833 RID: 2099
				private LayoutDecorView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders _lambdaParameterValueProviders;

				// Token: 0x04000834 RID: 2100
				[NativeDisableUnsafePtrRestriction]
				private unsafe LayoutDecorView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes* _runtimes;

				// Token: 0x04000835 RID: 2101
				static InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst;

				// Token: 0x0200030D RID: 781
				private struct LambdaParameterValueProviders
				{
					// Token: 0x0600096B RID: 2411 RVA: 0x00029715 File Offset: 0x00027915
					public void ScheduleTimeInitialize(LayoutDecorView.UpdateView componentSystem)
					{
						this.forParameter_entity.ScheduleTimeInitialize(componentSystem, true);
						this.forParameter_entityInQueryIndex.ScheduleTimeInitialize(componentSystem, true);
						this.forParameter_linked_view.ScheduleTimeInitialize(componentSystem, false);
						this.forParameter_layout.ScheduleTimeInitialize(componentSystem, true);
					}

					// Token: 0x0600096C RID: 2412 RVA: 0x0002974C File Offset: 0x0002794C
					public LayoutDecorView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes PrepareToExecuteOnEntitiesInMethod(ref ArchetypeChunk p0, int p1, int p2)
					{
						return new LayoutDecorView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes
						{
							runtime_entity = this.forParameter_entity.PrepareToExecuteOnEntitiesIn(ref p0),
							runtime_entityInQueryIndex = this.forParameter_entityInQueryIndex.PrepareToExecuteOnEntitiesIn(ref p0, p1, p2),
							runtime_linked_view = this.forParameter_linked_view.PrepareToExecuteOnEntitiesIn(ref p0),
							runtime_layout = this.forParameter_layout.PrepareToExecuteOnEntitiesIn(ref p0)
						};
					}

					// Token: 0x04000836 RID: 2102
					[ReadOnly]
					private LambdaParameterValueProvider_Entity forParameter_entity;

					// Token: 0x04000837 RID: 2103
					[ReadOnly]
					private LambdaParameterValueProvider_EntityInQueryIndex forParameter_entityInQueryIndex;

					// Token: 0x04000838 RID: 2104
					private LambdaParameterValueProvider_IComponentData<CLinkedView> forParameter_linked_view;

					// Token: 0x04000839 RID: 2105
					[ReadOnly]
					private LambdaParameterValueProvider_IComponentData<CLayoutView> forParameter_layout;

					// Token: 0x0200030E RID: 782
					public struct Runtimes
					{
						// Token: 0x0400083A RID: 2106
						public LambdaParameterValueProvider_Entity.Runtime runtime_entity;

						// Token: 0x0400083B RID: 2107
						public LambdaParameterValueProvider_EntityInQueryIndex.Runtime runtime_entityInQueryIndex;

						// Token: 0x0400083C RID: 2108
						public LambdaParameterValueProvider_IComponentData<CLinkedView>.Runtime runtime_linked_view;

						// Token: 0x0400083D RID: 2109
						public LambdaParameterValueProvider_IComponentData<CLayoutView>.Runtime runtime_layout;
					}
				}
			}
		}

		// Token: 0x0200030F RID: 783
		[MessagePackObject(false)]
		[Serializable]
		public struct DecorationUpdates : ISpecificViewData, IViewData, IViewResponseData, IViewData.ICheckForChanges<LayoutDecorView.DecorationUpdates>
		{
			// Token: 0x0600096D RID: 2413 RVA: 0x000297BD File Offset: 0x000279BD
			public IUpdatableObject GetRelevantSubview(IObjectView view)
			{
				return view.GetSubView<LayoutDecorView>(false);
			}

			// Token: 0x0600096E RID: 2414 RVA: 0x000297C6 File Offset: 0x000279C6
			public bool IsChangedFrom(LayoutDecorView.DecorationUpdates check)
			{
				return this.Map.IsChangedFrom(check.Map);
			}

			// Token: 0x0400083E RID: 2110
			[Key(0)]
			public LayoutDecorMap Map;
		}
	}
}
