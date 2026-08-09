using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using KitchenData;
using MessagePack;
using Shapes;
using TMPro;
using Unity.Collections;
using Unity.Collections.LowLevel.Unsafe;
using Unity.Entities;
using Unity.Entities.CodeGeneratedJobForEach;
using Unity.Profiling;
using UnityEngine;

namespace Kitchen
{
	// Token: 0x020000A7 RID: 167
	[Serializable]
	public class LoadLocationView : UpdatableObjectView<LoadLocationView.ViewData>
	{
		// Token: 0x060001C7 RID: 455 RVA: 0x0000B3F8 File Offset: 0x000095F8
		protected override void UpdateData(LoadLocationView.ViewData data)
		{
			LoadLocationView.ViewData data2 = this.Data;
			this.Data = data;
			if (this.DayObject != null)
			{
				this.DayObject.transform.localScale = Vector3.one * (data.BeingLookedAt ? this.BeingLookedAtScale : this.NotLookedAtScale);
			}
			if (this.TierObject != null)
			{
				this.TierObject.transform.localScale = Vector3.one * (data.BeingLookedAt ? this.BeingLookedAtScale : this.NotLookedAtScale);
			}
			if (this.SlotSnowglobePositions != null && data.Slot - 1 < this.SlotSnowglobePositions.Count && this.SnowGlobeContainer != null)
			{
				this.SnowGlobeContainer.transform.localPosition = this.SlotSnowglobePositions[data.Slot - 1].transform.localPosition;
			}
			if (this.Disc)
			{
				Disc disc = this.Disc;
				Color color;
				switch (data.State)
				{
				case SaveState.Empty:
					color = (data.Selected ? this.SelectedColour : this.EmptyColour);
					break;
				case SaveState.Loaded:
					color = this.InactiveColour;
					break;
				case SaveState.Failed:
					color = this.FailedColour;
					break;
				default:
					color = this.EmptyColour;
					break;
				}
				disc.Color = color;
			}
			if (this.HeatLabel != null)
			{
				if (data.HeatLevel > 0)
				{
					this.HeatLabel.text = string.Format("<sprite name=\"{0}heat\">", data.HeatLevel);
				}
				else if (data.HeatLevel < 0)
				{
					this.HeatLabel.text = string.Format("<sprite name=\"{0}chill\">", -data.HeatLevel);
				}
				else
				{
					this.HeatLabel.text = "";
				}
			}
			this.SelectedSnowglobe.SetActive(data.State == SaveState.Empty && data.Selected);
			switch (data.State)
			{
			case SaveState.Empty:
				if (data.Selected)
				{
					this.EmptyLabel.SetText(base.Localisation["LABEL_LOCATION_ACTIVE"], true);
				}
				else
				{
					this.EmptyLabel.SetText("", true);
				}
				this.LoadedContainer.SetActive(false);
				this.EmptyContainer.SetActive(true);
				this.FailedContainer.SetActive(false);
				this.TierObject.SetActive(false);
				this.DayObject.SetActive(false);
				break;
			case SaveState.Loaded:
				this.LoadedContainer.SetActive(true);
				this.EmptyContainer.SetActive(false);
				this.FailedContainer.SetActive(false);
				this.DayObject.SetActive(data.Day > 0);
				this.DayLabel.SetText(data.Day.ToString(), true);
				this.TierObject.SetActive(data.FranchiseTier > 0);
				this.TierLabel.SetText(data.FranchiseTier.ToString(), true);
				this.HandleNameChange(data.RestaurantName, data.Slot);
				break;
			case SaveState.Failed:
				this.FailedLabel.SetText(base.Localisation["LABEL_LOCATION_FAILED"], true);
				this.LoadedContainer.SetActive(false);
				this.EmptyContainer.SetActive(false);
				this.FailedContainer.SetActive(true);
				this.TierObject.SetActive(false);
				this.DayObject.SetActive(false);
				break;
			}
			RestaurantSetting restaurantSetting;
			if (!GameData.Main.TryGet<RestaurantSetting>(data.Setting, out restaurantSetting, false))
			{
				if (this.SnowGlobe != null)
				{
					global::UnityEngine.Object.Destroy(this.SnowGlobe);
				}
				return;
			}
			if (data2.Setting != this.Data.Setting)
			{
				if (this.SnowGlobe != null)
				{
					global::UnityEngine.Object.Destroy(this.SnowGlobe);
				}
				if (restaurantSetting.Prefab == null)
				{
					return;
				}
				this.SnowGlobe = global::UnityEngine.Object.Instantiate<GameObject>(restaurantSetting.Prefab);
				this.SnowGlobe.transform.parent = this.SnowGlobeContainer.transform;
				this.SnowGlobe.transform.Reset();
			}
		}

		// Token: 0x060001C8 RID: 456 RVA: 0x0000B808 File Offset: 0x00009A08
		private void HandleNameChange(string name, int slot)
		{
			this.Data.RestaurantName = name;
			this.LoadedLabel.SetText(this.Data.RestaurantName, true);
		}

		// Token: 0x0400018B RID: 395
		public float NotLookedAtScale = 1.1f;

		// Token: 0x0400018C RID: 396
		public float BeingLookedAtScale = 1.7f;

		// Token: 0x0400018D RID: 397
		[SerializeField]
		[Header("References")]
		private TextMeshPro LoadedLabel;

		// Token: 0x0400018E RID: 398
		[SerializeField]
		private GameObject LoadedContainer;

		// Token: 0x0400018F RID: 399
		[SerializeField]
		private TextMeshPro EmptyLabel;

		// Token: 0x04000190 RID: 400
		[SerializeField]
		private GameObject EmptyContainer;

		// Token: 0x04000191 RID: 401
		[SerializeField]
		private GameObject FailedContainer;

		// Token: 0x04000192 RID: 402
		[SerializeField]
		private TextMeshPro FailedLabel;

		// Token: 0x04000193 RID: 403
		[SerializeField]
		private TextMeshPro DayLabel;

		// Token: 0x04000194 RID: 404
		[SerializeField]
		private GameObject DayObject;

		// Token: 0x04000195 RID: 405
		[SerializeField]
		private GameObject TierObject;

		// Token: 0x04000196 RID: 406
		[SerializeField]
		private GameObject SelectedSnowglobe;

		// Token: 0x04000197 RID: 407
		[SerializeField]
		private TextMeshPro TierLabel;

		// Token: 0x04000198 RID: 408
		[SerializeField]
		private TextMeshPro HeatLabel;

		// Token: 0x04000199 RID: 409
		[SerializeField]
		private List<GameObject> SlotSnowglobePositions = new List<GameObject>();

		// Token: 0x0400019A RID: 410
		[SerializeField]
		private Disc Disc;

		// Token: 0x0400019B RID: 411
		[ColorUsage(true, true)]
		[SerializeField]
		private Color InactiveColour;

		// Token: 0x0400019C RID: 412
		[ColorUsage(true, true)]
		[SerializeField]
		private Color SelectedColour;

		// Token: 0x0400019D RID: 413
		[SerializeField]
		[ColorUsage(true, true)]
		private Color EmptyColour;

		// Token: 0x0400019E RID: 414
		[SerializeField]
		[ColorUsage(true, true)]
		private Color FailedColour;

		// Token: 0x0400019F RID: 415
		[SerializeField]
		private GameObject SnowGlobeContainer;

		// Token: 0x040001A0 RID: 416
		[Header("State")]
		private GameObject SnowGlobe;

		// Token: 0x040001A1 RID: 417
		private LoadLocationView.ViewData Data;

		// Token: 0x020000A8 RID: 168
		public class UpdateView : IncrementalViewSystemBase<LoadLocationView.ViewData>
		{
			// Token: 0x060001CA RID: 458 RVA: 0x0000B858 File Offset: 0x00009A58
			protected override void OnUpdate()
			{
				ForEachLambdaJobDescription entities = base.Entities;
				LoadLocationView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0 <>c__DisplayClass_OnUpdate_LambdaJob = default(LoadLocationView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0);
				<>c__DisplayClass_OnUpdate_LambdaJob.ScheduleTimeInitialize(this);
				base.CompleteDependency();
				EntityQuery entityQuery = this.<>OnUpdate_LambdaJob0_entityQuery;
				InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst = LoadLocationView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst;
				this.<>OnUpdate_LambdaJob0_profilerMarker.Begin();
				try
				{
					InternalCompilerInterface.RunJobChunk<LoadLocationView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0>(ref <>c__DisplayClass_OnUpdate_LambdaJob, entityQuery, s_RunWithoutJobSystemDelegateFieldNoBurst);
				}
				finally
				{
					this.<>OnUpdate_LambdaJob0_profilerMarker.End();
				}
			}

			// Token: 0x060001CD RID: 461 RVA: 0x0000B9CA File Offset: 0x00009BCA
			protected internal override void OnCreateForCompiler()
			{
				base.OnCreateForCompiler();
				this.<>OnUpdate_LambdaJob0_entityQuery = LoadLocationView.UpdateView.<>GetEntityQuery_ForOnUpdate_LambdaJob0_From(this);
				LoadLocationView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst = new InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate(LoadLocationView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem);
				this.<>OnUpdate_LambdaJob0_profilerMarker = new ProfilerMarker("OnUpdate_LambdaJob0");
			}

			// Token: 0x060001CE RID: 462 RVA: 0x0000BA00 File Offset: 0x00009C00
			public static EntityQuery <>GetEntityQuery_ForOnUpdate_LambdaJob0_From(ComponentSystemBase componentSystem)
			{
				EntityQueryDesc[] array = new EntityQueryDesc[1];
				EntityQueryDesc entityQueryDesc = new EntityQueryDesc();
				array[0] = entityQueryDesc;
				entityQueryDesc.All = new ComponentType[]
				{
					ComponentType.ReadOnly<CLinkedView>(),
					ComponentType.ReadOnly<CLocationChoice>()
				};
				return componentSystem.GetEntityQuery(array);
			}

			// Token: 0x040001A2 RID: 418
			private EntityQuery <>OnUpdate_LambdaJob0_entityQuery;

			// Token: 0x040001A3 RID: 419
			private ProfilerMarker <>OnUpdate_LambdaJob0_profilerMarker;

			// Token: 0x020000A9 RID: 169
			[DOTSCompilerGenerated]
			private struct <>c__DisplayClass_OnUpdate_LambdaJob0 : IJobChunk
			{
				// Token: 0x060001CF RID: 463 RVA: 0x0000BA73 File Offset: 0x00009C73
				public void OriginalLambdaBody(Entity entity, int entityInQueryIndex, [In] ref CLinkedView view, [In] ref CLocationChoice choice)
				{
					this.hostInstance.<OnUpdate>b__0_0(entity, entityInQueryIndex, in view, in choice);
				}

				// Token: 0x060001D0 RID: 464 RVA: 0x0000BA90 File Offset: 0x00009C90
				public unsafe void Execute(ArchetypeChunk chunk, int chunkIndex, int firstEntityIndex)
				{
					LoadLocationView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes = this._lambdaParameterValueProviders.PrepareToExecuteOnEntitiesInMethod(ref chunk, chunkIndex, firstEntityIndex);
					this._runtimes = &runtimes;
					this.IterateEntities(ref chunk, ref *this._runtimes);
				}

				// Token: 0x060001D1 RID: 465 RVA: 0x0000BAD4 File Offset: 0x00009CD4
				public unsafe void IterateEntities(ref ArchetypeChunk chunk, ref LoadLocationView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes)
				{
					int count = chunk.Count;
					for (int i = 0; i < count; i++)
					{
						this.OriginalLambdaBody(*runtimes.runtime_entity.For(i), runtimes.runtime_entityInQueryIndex.For(i), runtimes.runtime_view.For(i), runtimes.runtime_choice.For(i));
					}
				}

				// Token: 0x060001D2 RID: 466 RVA: 0x0000BB56 File Offset: 0x00009D56
				public void ScheduleTimeInitialize(LoadLocationView.UpdateView componentSystem)
				{
					this._lambdaParameterValueProviders.ScheduleTimeInitialize(componentSystem);
					this.hostInstance = componentSystem;
				}

				// Token: 0x060001D3 RID: 467 RVA: 0x0000BB70 File Offset: 0x00009D70
				public unsafe static void RunWithoutJobSystem(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
				{
					ref LoadLocationView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0 ptr = ref UnsafeUtility.AsRef<LoadLocationView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0>(jobData);
					(ref ptr).RunWithoutJobs(ref *archetypeChunkIterator);
				}

				// Token: 0x040001A4 RID: 420
				public LoadLocationView.UpdateView hostInstance;

				// Token: 0x040001A5 RID: 421
				private LoadLocationView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders _lambdaParameterValueProviders;

				// Token: 0x040001A6 RID: 422
				[NativeDisableUnsafePtrRestriction]
				private unsafe LoadLocationView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes* _runtimes;

				// Token: 0x040001A7 RID: 423
				static InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst;

				// Token: 0x020000AA RID: 170
				private struct LambdaParameterValueProviders
				{
					// Token: 0x060001D4 RID: 468 RVA: 0x0000BB91 File Offset: 0x00009D91
					public void ScheduleTimeInitialize(LoadLocationView.UpdateView componentSystem)
					{
						this.forParameter_entity.ScheduleTimeInitialize(componentSystem, true);
						this.forParameter_entityInQueryIndex.ScheduleTimeInitialize(componentSystem, true);
						this.forParameter_view.ScheduleTimeInitialize(componentSystem, true);
						this.forParameter_choice.ScheduleTimeInitialize(componentSystem, true);
					}

					// Token: 0x060001D5 RID: 469 RVA: 0x0000BBC8 File Offset: 0x00009DC8
					public LoadLocationView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes PrepareToExecuteOnEntitiesInMethod(ref ArchetypeChunk p0, int p1, int p2)
					{
						return new LoadLocationView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes
						{
							runtime_entity = this.forParameter_entity.PrepareToExecuteOnEntitiesIn(ref p0),
							runtime_entityInQueryIndex = this.forParameter_entityInQueryIndex.PrepareToExecuteOnEntitiesIn(ref p0, p1, p2),
							runtime_view = this.forParameter_view.PrepareToExecuteOnEntitiesIn(ref p0),
							runtime_choice = this.forParameter_choice.PrepareToExecuteOnEntitiesIn(ref p0)
						};
					}

					// Token: 0x040001A8 RID: 424
					[ReadOnly]
					private LambdaParameterValueProvider_Entity forParameter_entity;

					// Token: 0x040001A9 RID: 425
					[ReadOnly]
					private LambdaParameterValueProvider_EntityInQueryIndex forParameter_entityInQueryIndex;

					// Token: 0x040001AA RID: 426
					[ReadOnly]
					private LambdaParameterValueProvider_IComponentData<CLinkedView> forParameter_view;

					// Token: 0x040001AB RID: 427
					[ReadOnly]
					private LambdaParameterValueProvider_IComponentData<CLocationChoice> forParameter_choice;

					// Token: 0x020000AB RID: 171
					public struct Runtimes
					{
						// Token: 0x040001AC RID: 428
						public LambdaParameterValueProvider_Entity.Runtime runtime_entity;

						// Token: 0x040001AD RID: 429
						public LambdaParameterValueProvider_EntityInQueryIndex.Runtime runtime_entityInQueryIndex;

						// Token: 0x040001AE RID: 430
						public LambdaParameterValueProvider_IComponentData<CLinkedView>.Runtime runtime_view;

						// Token: 0x040001AF RID: 431
						public LambdaParameterValueProvider_IComponentData<CLocationChoice>.Runtime runtime_choice;
					}
				}
			}
		}

		// Token: 0x020000AC RID: 172
		[MessagePackObject(false)]
		[Serializable]
		public struct ViewData : ISpecificViewData, IViewData, IViewResponseData, IViewData.ICheckForChanges<LoadLocationView.ViewData>
		{
			// Token: 0x060001D6 RID: 470 RVA: 0x0000BC39 File Offset: 0x00009E39
			public IUpdatableObject GetRelevantSubview(IObjectView view)
			{
				return view.GetSubView<LoadLocationView>(false);
			}

			// Token: 0x060001D7 RID: 471 RVA: 0x0000BC44 File Offset: 0x00009E44
			public bool IsChangedFrom(LoadLocationView.ViewData check)
			{
				return this.State != check.State || this.RestaurantName != check.RestaurantName || this.Selected != check.Selected || this.Day != check.Day || this.Setting != check.Setting || this.Slot != check.Slot || this.FranchiseTier != check.FranchiseTier || this.BeingLookedAt != check.BeingLookedAt || this.HeatLevel != check.HeatLevel;
			}

			// Token: 0x040001B0 RID: 432
			[Key(0)]
			public SaveState State;

			// Token: 0x040001B1 RID: 433
			[Key(1)]
			public string RestaurantName;

			// Token: 0x040001B2 RID: 434
			[Key(2)]
			public string RestaurantSafeName;

			// Token: 0x040001B3 RID: 435
			[Key(3)]
			public int Setting;

			// Token: 0x040001B4 RID: 436
			[Key(4)]
			public bool Selected;

			// Token: 0x040001B5 RID: 437
			[Key(5)]
			public int Day;

			// Token: 0x040001B6 RID: 438
			[Key(6)]
			public int Slot;

			// Token: 0x040001B7 RID: 439
			[Key(7)]
			public int FranchiseTier;

			// Token: 0x040001B8 RID: 440
			[Key(8)]
			public bool BeingLookedAt;

			// Token: 0x040001B9 RID: 441
			[Key(9)]
			public int HeatLevel;
		}
	}
}
