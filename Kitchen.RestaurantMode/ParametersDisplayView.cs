using System;
using Kitchen.Modules;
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
	// Token: 0x0200026A RID: 618
	[Serializable]
	public class ParametersDisplayView : UpdatableObjectView<ParametersDisplayView.ViewData>
	{
		// Token: 0x06000760 RID: 1888 RVA: 0x0002440E File Offset: 0x0002260E
		public override void Initialise()
		{
			base.Initialise();
			this.CustomersPerHour.text = "1";
			this.GroupSize.text = "1-2";
		}

		// Token: 0x06000761 RID: 1889 RVA: 0x00024438 File Offset: 0x00022638
		protected override void UpdateData(ParametersDisplayView.ViewData view_data)
		{
			base.gameObject.SetActive(view_data.IsNight);
			if (view_data.ExtraGroups <= 0)
			{
				this.CustomersPerHour.text = string.Format("{0}", Mathf.Round((float)view_data.ExpectedGroupCount));
			}
			else
			{
				this.CustomersPerHour.text = string.Format("{0} + {1}", Mathf.Round((float)view_data.ExpectedGroupCount), view_data.ExtraGroups);
			}
			this.GroupSize.text = string.Format("{0} - {1}", view_data.MinimumGroupSize, view_data.MaximumGroupSize);
			this.BonusSetModule.Set(view_data.Decoration, view_data.Theme);
		}

		// Token: 0x040005F9 RID: 1529
		[Header("References")]
		[SerializeField]
		private TextMeshPro CustomersPerHour;

		// Token: 0x040005FA RID: 1530
		[SerializeField]
		private TextMeshPro GroupSize;

		// Token: 0x040005FB RID: 1531
		[SerializeField]
		private DecorationBonusSetElement BonusSetModule;

		// Token: 0x0200026B RID: 619
		public class UpdateView : GameViewSystemBase<ParametersDisplayView.ViewData>
		{
			// Token: 0x06000763 RID: 1891 RVA: 0x00024504 File Offset: 0x00022704
			protected override void Initialise()
			{
				base.Initialise();
				this.Schedule = base.GetEntityQuery(new ComponentType[] { typeof(CScheduledCustomer) });
				this.ExtraSchedule = base.GetEntityQuery(new ComponentType[]
				{
					typeof(CScheduledCustomer),
					typeof(CExtraScheduledCustomer)
				});
				base.RequireSingletonForUpdate<SKitchenParameters>();
				base.RequireSingletonForUpdate<SDay>();
				base.RequireSingletonForUpdate<STime>();
			}

			// Token: 0x06000764 RID: 1892 RVA: 0x00024590 File Offset: 0x00022790
			protected override void OnUpdate()
			{
				ParametersDisplayView.UpdateView.<>c__DisplayClass3_0 CS$<>8__locals1 = default(ParametersDisplayView.UpdateView.<>c__DisplayClass3_0);
				CS$<>8__locals1.<>4__this = this;
				CS$<>8__locals1.schedule = base.GetOrCreate<CreateCustomerSchedule.SAnalysis>();
				CS$<>8__locals1.is_night = base.HasSingleton<SIsNightTime>();
				CS$<>8__locals1.extra_groups = this.ExtraSchedule.CalculateEntityCount();
				CS$<>8__locals1.standard_groups = this.Schedule.CalculateEntityCount() - CS$<>8__locals1.extra_groups;
				Entity entity = base.GetEntity<SGlobalStatusList>();
				if (!base.EntityManager.HasComponent<CDecorationScore>(entity))
				{
					base.EntityManager.AddBuffer<CDecorationScore>(entity);
				}
				DynamicBuffer<CDecorationScore> buffer = base.GetBuffer<CDecorationScore>(entity);
				CS$<>8__locals1.deco_values = default(DecorationValues);
				for (int i = 0; i < buffer.Length; i++)
				{
					CDecorationScore cdecorationScore = buffer[i];
					CS$<>8__locals1.deco_values[cdecorationScore] = cdecorationScore.Value;
				}
				CS$<>8__locals1.theme = base.GetOrDefault<SGlobalStatusList>().Theme;
				ForEachLambdaJobDescription entities = base.Entities;
				ParametersDisplayView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0 <>c__DisplayClass_OnUpdate_LambdaJob = default(ParametersDisplayView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0);
				<>c__DisplayClass_OnUpdate_LambdaJob.ScheduleTimeInitialize(this, ref CS$<>8__locals1);
				base.CompleteDependency();
				EntityQuery entityQuery = this.<>OnUpdate_LambdaJob0_entityQuery;
				InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst = ParametersDisplayView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst;
				this.<>OnUpdate_LambdaJob0_profilerMarker.Begin();
				try
				{
					InternalCompilerInterface.RunJobChunk<ParametersDisplayView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0>(ref <>c__DisplayClass_OnUpdate_LambdaJob, entityQuery, s_RunWithoutJobSystemDelegateFieldNoBurst);
				}
				finally
				{
					this.<>OnUpdate_LambdaJob0_profilerMarker.End();
				}
				<>c__DisplayClass_OnUpdate_LambdaJob.WriteToDisplayClass(ref CS$<>8__locals1);
			}

			// Token: 0x06000766 RID: 1894 RVA: 0x00024774 File Offset: 0x00022974
			protected internal override void OnCreateForCompiler()
			{
				base.OnCreateForCompiler();
				this.<>OnUpdate_LambdaJob0_entityQuery = ParametersDisplayView.UpdateView.<>GetEntityQuery_ForOnUpdate_LambdaJob0_From(this);
				ParametersDisplayView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst = new InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate(ParametersDisplayView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem);
				this.<>OnUpdate_LambdaJob0_profilerMarker = new ProfilerMarker("OnUpdate_LambdaJob0");
			}

			// Token: 0x06000767 RID: 1895 RVA: 0x000247AC File Offset: 0x000229AC
			public static EntityQuery <>GetEntityQuery_ForOnUpdate_LambdaJob0_From(ComponentSystemBase componentSystem)
			{
				EntityQueryDesc[] array = new EntityQueryDesc[1];
				EntityQueryDesc entityQueryDesc = new EntityQueryDesc();
				array[0] = entityQueryDesc;
				entityQueryDesc.All = new ComponentType[]
				{
					ComponentType.ReadOnly<CLinkedView>(),
					ComponentType.ReadOnly<CParametersDisplay>()
				};
				return componentSystem.GetEntityQuery(array);
			}

			// Token: 0x040005FC RID: 1532
			private EntityQuery Schedule;

			// Token: 0x040005FD RID: 1533
			private EntityQuery ExtraSchedule;

			// Token: 0x040005FE RID: 1534
			private EntityQuery <>OnUpdate_LambdaJob0_entityQuery;

			// Token: 0x040005FF RID: 1535
			private ProfilerMarker <>OnUpdate_LambdaJob0_profilerMarker;

			// Token: 0x0200026D RID: 621
			[DOTSCompilerGenerated]
			private struct <>c__DisplayClass_OnUpdate_LambdaJob0 : IJobChunk
			{
				// Token: 0x0600076A RID: 1898 RVA: 0x00024834 File Offset: 0x00022A34
				internal void OriginalLambdaBody(Entity entity, int entityInQueryIndex, in CLinkedView linked_view)
				{
					this.<>4__this.SendUpdate(linked_view, new ParametersDisplayView.ViewData
					{
						IsNight = this.is_night,
						ExpectedGroupCount = this.standard_groups,
						MinimumGroupSize = this.schedule.SmallestGroupPossibility,
						MaximumGroupSize = this.schedule.LargestGroupPossibility,
						Decoration = this.deco_values,
						ExtraGroups = this.extra_groups,
						Theme = this.theme
					}, MessageType.ViewUpdate, 0);
				}

				// Token: 0x0600076B RID: 1899 RVA: 0x000248C8 File Offset: 0x00022AC8
				public void ReadFromDisplayClass(ref ParametersDisplayView.UpdateView.<>c__DisplayClass3_0 displayClass)
				{
					this.<>4__this = displayClass.<>4__this;
					this.is_night = displayClass.is_night;
					this.standard_groups = displayClass.standard_groups;
					this.schedule = displayClass.schedule;
					this.deco_values = displayClass.deco_values;
					this.extra_groups = displayClass.extra_groups;
					this.theme = displayClass.theme;
				}

				// Token: 0x0600076C RID: 1900 RVA: 0x0002492C File Offset: 0x00022B2C
				public void WriteToDisplayClass(ref ParametersDisplayView.UpdateView.<>c__DisplayClass3_0 displayClass)
				{
					displayClass.<>4__this = this.<>4__this;
					displayClass.is_night = this.is_night;
					displayClass.standard_groups = this.standard_groups;
					displayClass.schedule = this.schedule;
					displayClass.deco_values = this.deco_values;
					displayClass.extra_groups = this.extra_groups;
					displayClass.theme = this.theme;
				}

				// Token: 0x0600076D RID: 1901 RVA: 0x00024990 File Offset: 0x00022B90
				public unsafe void Execute(ArchetypeChunk chunk, int chunkIndex, int firstEntityIndex)
				{
					ParametersDisplayView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes = this._lambdaParameterValueProviders.PrepareToExecuteOnEntitiesInMethod(ref chunk, chunkIndex, firstEntityIndex);
					this._runtimes = &runtimes;
					this.IterateEntities(ref chunk, ref *this._runtimes);
				}

				// Token: 0x0600076E RID: 1902 RVA: 0x000249D4 File Offset: 0x00022BD4
				public unsafe void IterateEntities(ref ArchetypeChunk chunk, ref ParametersDisplayView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes)
				{
					int count = chunk.Count;
					for (int i = 0; i < count; i++)
					{
						this.OriginalLambdaBody(*runtimes.runtime_entity.For(i), runtimes.runtime_entityInQueryIndex.For(i), runtimes.runtime_linked_view.For(i));
					}
				}

				// Token: 0x0600076F RID: 1903 RVA: 0x00024A47 File Offset: 0x00022C47
				public void ScheduleTimeInitialize(ParametersDisplayView.UpdateView componentSystem, ref ParametersDisplayView.UpdateView.<>c__DisplayClass3_0 displayClass)
				{
					this._lambdaParameterValueProviders.ScheduleTimeInitialize(componentSystem);
					this.ReadFromDisplayClass(ref displayClass);
				}

				// Token: 0x06000770 RID: 1904 RVA: 0x00024A60 File Offset: 0x00022C60
				public unsafe static void RunWithoutJobSystem(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
				{
					ref ParametersDisplayView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0 ptr = ref UnsafeUtility.AsRef<ParametersDisplayView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0>(jobData);
					(ref ptr).RunWithoutJobs(ref *archetypeChunkIterator);
				}

				// Token: 0x04000607 RID: 1543
				public ParametersDisplayView.UpdateView <>4__this;

				// Token: 0x04000608 RID: 1544
				public bool is_night;

				// Token: 0x04000609 RID: 1545
				public int standard_groups;

				// Token: 0x0400060A RID: 1546
				public CreateCustomerSchedule.SAnalysis schedule;

				// Token: 0x0400060B RID: 1547
				public DecorationValues deco_values;

				// Token: 0x0400060C RID: 1548
				public int extra_groups;

				// Token: 0x0400060D RID: 1549
				public DecorationType theme;

				// Token: 0x0400060E RID: 1550
				private ParametersDisplayView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders _lambdaParameterValueProviders;

				// Token: 0x0400060F RID: 1551
				[NativeDisableUnsafePtrRestriction]
				private unsafe ParametersDisplayView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes* _runtimes;

				// Token: 0x04000610 RID: 1552
				static InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst;

				// Token: 0x0200026E RID: 622
				private struct LambdaParameterValueProviders
				{
					// Token: 0x06000771 RID: 1905 RVA: 0x00024A81 File Offset: 0x00022C81
					public void ScheduleTimeInitialize(ParametersDisplayView.UpdateView componentSystem)
					{
						this.forParameter_entity.ScheduleTimeInitialize(componentSystem, true);
						this.forParameter_entityInQueryIndex.ScheduleTimeInitialize(componentSystem, true);
						this.forParameter_linked_view.ScheduleTimeInitialize(componentSystem, true);
					}

					// Token: 0x06000772 RID: 1906 RVA: 0x00024AAC File Offset: 0x00022CAC
					public ParametersDisplayView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes PrepareToExecuteOnEntitiesInMethod(ref ArchetypeChunk p0, int p1, int p2)
					{
						return new ParametersDisplayView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes
						{
							runtime_entity = this.forParameter_entity.PrepareToExecuteOnEntitiesIn(ref p0),
							runtime_entityInQueryIndex = this.forParameter_entityInQueryIndex.PrepareToExecuteOnEntitiesIn(ref p0, p1, p2),
							runtime_linked_view = this.forParameter_linked_view.PrepareToExecuteOnEntitiesIn(ref p0)
						};
					}

					// Token: 0x04000611 RID: 1553
					[ReadOnly]
					private LambdaParameterValueProvider_Entity forParameter_entity;

					// Token: 0x04000612 RID: 1554
					[ReadOnly]
					private LambdaParameterValueProvider_EntityInQueryIndex forParameter_entityInQueryIndex;

					// Token: 0x04000613 RID: 1555
					[ReadOnly]
					private LambdaParameterValueProvider_IComponentData<CLinkedView> forParameter_linked_view;

					// Token: 0x0200026F RID: 623
					public struct Runtimes
					{
						// Token: 0x04000614 RID: 1556
						public LambdaParameterValueProvider_Entity.Runtime runtime_entity;

						// Token: 0x04000615 RID: 1557
						public LambdaParameterValueProvider_EntityInQueryIndex.Runtime runtime_entityInQueryIndex;

						// Token: 0x04000616 RID: 1558
						public LambdaParameterValueProvider_IComponentData<CLinkedView>.Runtime runtime_linked_view;
					}
				}
			}
		}

		// Token: 0x02000270 RID: 624
		[MessagePackObject(false)]
		[Serializable]
		public struct ViewData : IViewData, IViewResponseData, IViewData.ICheckForChanges<ParametersDisplayView.ViewData>
		{
			// Token: 0x06000773 RID: 1907 RVA: 0x00024B08 File Offset: 0x00022D08
			public bool IsChangedFrom(ParametersDisplayView.ViewData check)
			{
				return this.IsNight != check.IsNight || this.ExpectedGroupCount != check.ExpectedGroupCount || this.MinimumGroupSize != check.MinimumGroupSize || this.MaximumGroupSize != check.MaximumGroupSize || this.ExtraGroups != check.ExtraGroups || this.Decoration.IsChangedFrom(check.Decoration) || this.Theme != check.Theme;
			}

			// Token: 0x04000617 RID: 1559
			[Key(0)]
			public int ExpectedGroupCount;

			// Token: 0x04000618 RID: 1560
			[Key(1)]
			public int MinimumGroupSize;

			// Token: 0x04000619 RID: 1561
			[Key(2)]
			public int MaximumGroupSize;

			// Token: 0x0400061A RID: 1562
			[Key(3)]
			public bool IsNight;

			// Token: 0x0400061B RID: 1563
			[Key(4)]
			public DecorationValues Decoration;

			// Token: 0x0400061C RID: 1564
			[Key(5)]
			public int ExtraGroups;

			// Token: 0x0400061D RID: 1565
			[Key(6)]
			public DecorationType Theme;
		}
	}
}
