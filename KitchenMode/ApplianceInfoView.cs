using System;
using System.Text;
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
	// Token: 0x02000294 RID: 660
	[Serializable]
	public class ApplianceInfoView : UpdatableObjectView<ApplianceInfoView.ViewData>
	{
		// Token: 0x06000739 RID: 1849 RVA: 0x0001DF40 File Offset: 0x0001C140
		protected override void UpdateData(ApplianceInfoView.ViewData data)
		{
			GameObject gameObject = new GameObject
			{
				transform = 
				{
					parent = this.Sections.transform.parent,
					localPosition = this.Sections.transform.localPosition,
					localRotation = this.Sections.transform.localRotation,
					localScale = this.Sections.transform.localScale
				}
			};
			global::UnityEngine.Object.Destroy(this.Sections);
			this.Sections = gameObject;
			Appliance appliance;
			if (!GameData.Main.TryGet<Appliance>(data.ID, out appliance, false))
			{
				this.Title.text = string.Format("{0}", data.ID);
				this.Description.text = "Something mysterious";
				return;
			}
			float num = this.SectionStartOffset;
			this.Title.text = appliance.Name;
			this.Description.text = appliance.Description;
			Plant plant = appliance as Plant;
			if (plant != null)
			{
				foreach (IPlantProperty plantProperty in plant.PlantProperties)
				{
					try
					{
						string text = base.Localisation[string.Format("PLANT_STR_{0}", plantProperty.Representation(data.PlantStrength))];
						num += this.AddSection(num, new Appliance.Section
						{
							Title = text,
							Description = plantProperty.Description(data.PlantStrength, base.Localisation.LocalisePlantProperty(plantProperty.GetType())),
							RangeDescription = ""
						}, false);
					}
					catch (Exception ex)
					{
						Debug.LogError(string.Format("Failed to get text for {0}", plantProperty));
						Debug.LogException(ex);
					}
				}
			}
			foreach (IApplianceProperty applianceProperty in appliance.Properties)
			{
				if (applianceProperty is CGivesDecoration)
				{
					CGivesDecoration cgivesDecoration = (CGivesDecoration)applianceProperty;
					num += this.AddDecorationInfo(num, cgivesDecoration.DecorationValues, appliance.EffectRange);
				}
				else if (applianceProperty is CHighlyFlammable)
				{
					num += this.AddTag(num, base.Localisation["CHighlyFlammable"]);
				}
			}
			for (int i = 0; i < appliance.Tags.Count; i++)
			{
				num += this.AddTag(num, appliance.Tags[i]);
			}
			for (int j = 0; j < appliance.Sections.Count; j++)
			{
				num += this.AddSection(num, appliance.Sections[j], false);
			}
			foreach (int num2 in data.Modifiers)
			{
				if (num2 != 0)
				{
					CPlantAssignRandomAppliance cplantAssignRandomAppliance;
					Modifier modifier;
					if (appliance.GetProperty<CPlantAssignRandomAppliance>(out cplantAssignRandomAppliance))
					{
						Appliance appliance2;
						if (GameData.Main.TryGet<Appliance>(num2, out appliance2, false))
						{
							num += this.AddSection(num, new Appliance.Section
							{
								Title = appliance2.Name,
								Description = appliance2.Description
							}, false);
						}
					}
					else if (GameData.Main.TryGet<Modifier>(num2, out modifier, false))
					{
						num += this.AddSection(num, new Appliance.Section
						{
							Title = modifier.Name,
							Description = modifier.Description
						}, false);
					}
				}
			}
			if (appliance.HasUpgrades)
			{
				num += this.AddTag(num, base.Localisation["Upgradable"]);
			}
			if (data.AnyEnchantingDesk && appliance.HasEnchantments)
			{
				num += this.AddTag(num, base.Localisation["Enchantable"]);
			}
			if (data.Mode == CApplianceInfo.ApplianceInfoMode.Shop)
			{
				this.PriceTag.SetActive(true);
				this.PriceTag.transform.localPosition = new Vector3(0.8f, num + 0.21f, 0f);
				this.Price.text = string.Format("{0}", data.Price);
				num += -0.3f;
				this.Price.color = ((data.PlayerMoney >= data.Price) ? this.Affordable : this.Unaffordable);
			}
			else
			{
				this.PriceTag.SetActive(false);
			}
			float num3 = num - this.SectionStartOffset;
			Vector3 localScale = this.Backing.transform.localScale;
			localScale.z = this.TopTextHeight - num3;
			this.Backing.transform.localScale = localScale;
			Animator animator = this.Animator;
			if (animator == null)
			{
				return;
			}
			animator.Update(0f);
		}

		// Token: 0x0600073A RID: 1850 RVA: 0x0001E43C File Offset: 0x0001C63C
		private float AddDecorationInfo(float offset, DecorationValues values, IEffectRange range)
		{
			StringBuilder stringBuilder = new StringBuilder();
			foreach (DecorationType decorationType in DecorationValues.Types)
			{
				for (int j = 0; j < values[decorationType]; j++)
				{
					stringBuilder.Append(GameData.Main.GlobalLocalisation.GetIcon(decorationType));
					stringBuilder.Append(" ");
				}
			}
			return this.AddSection(offset, new Appliance.Section
			{
				Title = base.Localisation["ADDS_DECORATION"],
				Description = stringBuilder.ToString(),
				RangeDescription = ""
			}, true);
		}

		// Token: 0x0600073B RID: 1851 RVA: 0x0001E4E4 File Offset: 0x0001C6E4
		private float AddTag(float offset, string tag)
		{
			GameObject gameObject = global::UnityEngine.Object.Instantiate<GameObject>(this.TemplateTag, this.Sections.transform, true);
			gameObject.SetActive(true);
			gameObject.transform.localPosition = new Vector3(0f, offset, 0f);
			gameObject.transform.Find("Text").GetComponent<TextMeshPro>().text = tag;
			return this.TagHeight;
		}

		// Token: 0x0600073C RID: 1852 RVA: 0x0001E54C File Offset: 0x0001C74C
		private float AddSection(float offset, Appliance.Section details, bool centre = false)
		{
			GameObject gameObject = global::UnityEngine.Object.Instantiate<GameObject>(this.TemplateInfo, this.Sections.transform, true);
			gameObject.SetActive(true);
			gameObject.transform.localPosition = new Vector3(0f, offset, 0f);
			gameObject.transform.Find("Title").GetComponent<TextMeshPro>().text = details.Title;
			TextMeshPro component = gameObject.transform.Find("Description").GetComponent<TextMeshPro>();
			component.text = details.Description;
			component.alignment = (centre ? TextAlignmentOptions.Center : TextAlignmentOptions.Left);
			gameObject.transform.Find("Range").GetComponent<TextMeshPro>().text = details.RangeDescription;
			return this.SectionHeight;
		}

		// Token: 0x0400066D RID: 1645
		[SerializeField]
		[Header("Configuration")]
		private float TopTextHeight = 0.95f;

		// Token: 0x0400066E RID: 1646
		[SerializeField]
		private float SectionStartOffset = 2.2f;

		// Token: 0x0400066F RID: 1647
		[SerializeField]
		private float SectionHeight = -0.8f;

		// Token: 0x04000670 RID: 1648
		[SerializeField]
		private float TagHeight = -0.5f;

		// Token: 0x04000671 RID: 1649
		[SerializeField]
		private Color Affordable;

		// Token: 0x04000672 RID: 1650
		[SerializeField]
		private Color Unaffordable;

		// Token: 0x04000673 RID: 1651
		[SerializeField]
		[Header("References")]
		private TextMeshPro Title;

		// Token: 0x04000674 RID: 1652
		[SerializeField]
		private TextMeshPro Description;

		// Token: 0x04000675 RID: 1653
		[SerializeField]
		private GameObject Sections;

		// Token: 0x04000676 RID: 1654
		[SerializeField]
		private GameObject PriceTag;

		// Token: 0x04000677 RID: 1655
		[SerializeField]
		private TextMeshPro Price;

		// Token: 0x04000678 RID: 1656
		[SerializeField]
		private Animator Animator;

		// Token: 0x04000679 RID: 1657
		[SerializeField]
		private GameObject Backing;

		// Token: 0x0400067A RID: 1658
		[SerializeField]
		private GameObject TemplateTag;

		// Token: 0x0400067B RID: 1659
		[SerializeField]
		private GameObject TemplateInfo;

		// Token: 0x02000295 RID: 661
		public class UpdateView : IncrementalViewSystemBase<ApplianceInfoView.ViewData>
		{
			// Token: 0x0600073E RID: 1854 RVA: 0x0001E640 File Offset: 0x0001C840
			protected override void Initialise()
			{
				base.Initialise();
				this.EnchantingDesks = base.GetEntityQuery(new ComponentType[] { typeof(CEnchantBlueprintAfterDuration) });
			}

			// Token: 0x0600073F RID: 1855 RVA: 0x0001E670 File Offset: 0x0001C870
			protected override void OnUpdate()
			{
				ApplianceInfoView.UpdateView.<>c__DisplayClass2_0 CS$<>8__locals1 = default(ApplianceInfoView.UpdateView.<>c__DisplayClass2_0);
				CS$<>8__locals1.<>4__this = this;
				CS$<>8__locals1.money = (base.HasSingleton<SMoney>() ? this._SingletonEntityQuery_SMoney_2.GetSingleton<SMoney>().Amount : 0);
				ForEachLambdaJobDescription entities = base.Entities;
				ApplianceInfoView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0 <>c__DisplayClass_OnUpdate_LambdaJob = default(ApplianceInfoView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0);
				<>c__DisplayClass_OnUpdate_LambdaJob.ScheduleTimeInitialize(this, ref CS$<>8__locals1);
				base.CompleteDependency();
				EntityQuery entityQuery = this.<>OnUpdate_LambdaJob0_entityQuery;
				InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst = ApplianceInfoView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst;
				this.<>OnUpdate_LambdaJob0_profilerMarker.Begin();
				try
				{
					InternalCompilerInterface.RunJobChunk<ApplianceInfoView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0>(ref <>c__DisplayClass_OnUpdate_LambdaJob, entityQuery, s_RunWithoutJobSystemDelegateFieldNoBurst);
				}
				finally
				{
					this.<>OnUpdate_LambdaJob0_profilerMarker.End();
				}
				<>c__DisplayClass_OnUpdate_LambdaJob.WriteToDisplayClass(ref CS$<>8__locals1);
			}

			// Token: 0x06000741 RID: 1857 RVA: 0x0001E760 File Offset: 0x0001C960
			protected internal override void OnCreateForCompiler()
			{
				base.OnCreateForCompiler();
				this.<>OnUpdate_LambdaJob0_entityQuery = ApplianceInfoView.UpdateView.<>GetEntityQuery_ForOnUpdate_LambdaJob0_From(this);
				ApplianceInfoView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst = new InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate(ApplianceInfoView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem);
				this.<>OnUpdate_LambdaJob0_profilerMarker = new ProfilerMarker("OnUpdate_LambdaJob0");
				this._SingletonEntityQuery_SMoney_2 = base.GetEntityQuery(new ComponentType[] { ComponentType.ReadOnly<SMoney>() });
			}

			// Token: 0x06000742 RID: 1858 RVA: 0x0001E7C8 File Offset: 0x0001C9C8
			public static EntityQuery <>GetEntityQuery_ForOnUpdate_LambdaJob0_From(ComponentSystemBase componentSystem)
			{
				EntityQueryDesc[] array = new EntityQueryDesc[1];
				EntityQueryDesc entityQueryDesc = new EntityQueryDesc();
				array[0] = entityQueryDesc;
				entityQueryDesc.All = new ComponentType[]
				{
					ComponentType.ReadOnly<CLinkedView>(),
					ComponentType.ReadOnly<CApplianceInfo>()
				};
				return componentSystem.GetEntityQuery(array);
			}

			// Token: 0x0400067C RID: 1660
			private EntityQuery EnchantingDesks;

			// Token: 0x0400067D RID: 1661
			private EntityQuery <>OnUpdate_LambdaJob0_entityQuery;

			// Token: 0x0400067E RID: 1662
			private ProfilerMarker <>OnUpdate_LambdaJob0_profilerMarker;

			// Token: 0x0400067F RID: 1663
			[ReadOnly]
			private EntityQuery _SingletonEntityQuery_SMoney_2;

			// Token: 0x02000297 RID: 663
			[DOTSCompilerGenerated]
			private struct <>c__DisplayClass_OnUpdate_LambdaJob0 : IJobChunk
			{
				// Token: 0x06000745 RID: 1861 RVA: 0x0001E850 File Offset: 0x0001CA50
				internal void OriginalLambdaBody(Entity entity, int entityInQueryIndex, in CLinkedView view, in CApplianceInfo info)
				{
					CPlantInfo cplantInfo;
					this.<>4__this.Require<CPlantInfo>(entity, out cplantInfo);
					this.<>4__this.SendUpdate(view.Identifier, new ApplianceInfoView.ViewData
					{
						ID = info.ID,
						PlayerMoney = this.money,
						Mode = info.Mode,
						Price = info.Price,
						AnyEnchantingDesk = !this.<>4__this.EnchantingDesks.IsEmpty,
						PlantStrength = cplantInfo.Strength,
						Modifiers = cplantInfo.Modifiers.Modifiers
					}, MessageType.ViewUpdate, 0);
				}

				// Token: 0x06000746 RID: 1862 RVA: 0x0001E8F8 File Offset: 0x0001CAF8
				public void ReadFromDisplayClass(ref ApplianceInfoView.UpdateView.<>c__DisplayClass2_0 displayClass)
				{
					this.<>4__this = displayClass.<>4__this;
					this.money = displayClass.money;
				}

				// Token: 0x06000747 RID: 1863 RVA: 0x0001E912 File Offset: 0x0001CB12
				public void WriteToDisplayClass(ref ApplianceInfoView.UpdateView.<>c__DisplayClass2_0 displayClass)
				{
					displayClass.<>4__this = this.<>4__this;
					displayClass.money = this.money;
				}

				// Token: 0x06000748 RID: 1864 RVA: 0x0001E92C File Offset: 0x0001CB2C
				public unsafe void Execute(ArchetypeChunk chunk, int chunkIndex, int firstEntityIndex)
				{
					ApplianceInfoView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes = this._lambdaParameterValueProviders.PrepareToExecuteOnEntitiesInMethod(ref chunk, chunkIndex, firstEntityIndex);
					this._runtimes = &runtimes;
					this.IterateEntities(ref chunk, ref *this._runtimes);
				}

				// Token: 0x06000749 RID: 1865 RVA: 0x0001E970 File Offset: 0x0001CB70
				public unsafe void IterateEntities(ref ArchetypeChunk chunk, ref ApplianceInfoView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes)
				{
					int count = chunk.Count;
					for (int i = 0; i < count; i++)
					{
						this.OriginalLambdaBody(*runtimes.runtime_entity.For(i), runtimes.runtime_entityInQueryIndex.For(i), runtimes.runtime_view.For(i), runtimes.runtime_info.For(i));
					}
				}

				// Token: 0x0600074A RID: 1866 RVA: 0x0001E9F2 File Offset: 0x0001CBF2
				public void ScheduleTimeInitialize(ApplianceInfoView.UpdateView componentSystem, ref ApplianceInfoView.UpdateView.<>c__DisplayClass2_0 displayClass)
				{
					this._lambdaParameterValueProviders.ScheduleTimeInitialize(componentSystem);
					this.ReadFromDisplayClass(ref displayClass);
				}

				// Token: 0x0600074B RID: 1867 RVA: 0x0001EA0C File Offset: 0x0001CC0C
				public unsafe static void RunWithoutJobSystem(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
				{
					ref ApplianceInfoView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0 ptr = ref UnsafeUtility.AsRef<ApplianceInfoView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0>(jobData);
					(ref ptr).RunWithoutJobs(ref *archetypeChunkIterator);
				}

				// Token: 0x04000682 RID: 1666
				public ApplianceInfoView.UpdateView <>4__this;

				// Token: 0x04000683 RID: 1667
				public int money;

				// Token: 0x04000684 RID: 1668
				private ApplianceInfoView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders _lambdaParameterValueProviders;

				// Token: 0x04000685 RID: 1669
				[NativeDisableUnsafePtrRestriction]
				private unsafe ApplianceInfoView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes* _runtimes;

				// Token: 0x04000686 RID: 1670
				static InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst;

				// Token: 0x02000298 RID: 664
				private struct LambdaParameterValueProviders
				{
					// Token: 0x0600074C RID: 1868 RVA: 0x0001EA2D File Offset: 0x0001CC2D
					public void ScheduleTimeInitialize(ApplianceInfoView.UpdateView componentSystem)
					{
						this.forParameter_entity.ScheduleTimeInitialize(componentSystem, true);
						this.forParameter_entityInQueryIndex.ScheduleTimeInitialize(componentSystem, true);
						this.forParameter_view.ScheduleTimeInitialize(componentSystem, true);
						this.forParameter_info.ScheduleTimeInitialize(componentSystem, true);
					}

					// Token: 0x0600074D RID: 1869 RVA: 0x0001EA64 File Offset: 0x0001CC64
					public ApplianceInfoView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes PrepareToExecuteOnEntitiesInMethod(ref ArchetypeChunk p0, int p1, int p2)
					{
						return new ApplianceInfoView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes
						{
							runtime_entity = this.forParameter_entity.PrepareToExecuteOnEntitiesIn(ref p0),
							runtime_entityInQueryIndex = this.forParameter_entityInQueryIndex.PrepareToExecuteOnEntitiesIn(ref p0, p1, p2),
							runtime_view = this.forParameter_view.PrepareToExecuteOnEntitiesIn(ref p0),
							runtime_info = this.forParameter_info.PrepareToExecuteOnEntitiesIn(ref p0)
						};
					}

					// Token: 0x04000687 RID: 1671
					[ReadOnly]
					private LambdaParameterValueProvider_Entity forParameter_entity;

					// Token: 0x04000688 RID: 1672
					[ReadOnly]
					private LambdaParameterValueProvider_EntityInQueryIndex forParameter_entityInQueryIndex;

					// Token: 0x04000689 RID: 1673
					[ReadOnly]
					private LambdaParameterValueProvider_IComponentData<CLinkedView> forParameter_view;

					// Token: 0x0400068A RID: 1674
					[ReadOnly]
					private LambdaParameterValueProvider_IComponentData<CApplianceInfo> forParameter_info;

					// Token: 0x02000299 RID: 665
					public struct Runtimes
					{
						// Token: 0x0400068B RID: 1675
						public LambdaParameterValueProvider_Entity.Runtime runtime_entity;

						// Token: 0x0400068C RID: 1676
						public LambdaParameterValueProvider_EntityInQueryIndex.Runtime runtime_entityInQueryIndex;

						// Token: 0x0400068D RID: 1677
						public LambdaParameterValueProvider_IComponentData<CLinkedView>.Runtime runtime_view;

						// Token: 0x0400068E RID: 1678
						public LambdaParameterValueProvider_IComponentData<CApplianceInfo>.Runtime runtime_info;
					}
				}
			}
		}

		// Token: 0x0200029A RID: 666
		[MessagePackObject(false)]
		[Serializable]
		public struct ViewData : IViewData, IViewResponseData, IViewData.ICheckForChanges<ApplianceInfoView.ViewData>
		{
			// Token: 0x0600074E RID: 1870 RVA: 0x0001EAD8 File Offset: 0x0001CCD8
			public bool IsChangedFrom(ApplianceInfoView.ViewData check)
			{
				return this.ID != check.ID || this.PlayerMoney != check.PlayerMoney || this.Mode != check.Mode || this.Price != check.Price || this.AnyEnchantingDesk != check.AnyEnchantingDesk || !Mathf.Approximately(this.PlantStrength.Power, check.PlantStrength.Power) || !this.Modifiers.IsEquivalent(check.Modifiers);
			}

			// Token: 0x0400068F RID: 1679
			[Key(0)]
			public int ID;

			// Token: 0x04000690 RID: 1680
			[Key(1)]
			public int PlayerMoney;

			// Token: 0x04000691 RID: 1681
			[Key(2)]
			public CApplianceInfo.ApplianceInfoMode Mode;

			// Token: 0x04000692 RID: 1682
			[Key(3)]
			public int Price;

			// Token: 0x04000693 RID: 1683
			[Key(4)]
			public bool AnyEnchantingDesk;

			// Token: 0x04000694 RID: 1684
			[Key(5)]
			public DataObjectList Modifiers;

			// Token: 0x04000695 RID: 1685
			[Key(6)]
			public PlantStrength PlantStrength;
		}
	}
}
