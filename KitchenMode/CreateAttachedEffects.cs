using System;
using KitchenData;
using Unity.Burst;
using Unity.Collections;
using Unity.Collections.LowLevel.Unsafe;
using Unity.Entities;
using Unity.Entities.CodeGeneratedJobForEach;
using Unity.Profiling;

namespace Kitchen
{
	// Token: 0x020001A2 RID: 418
	[UpdateInGroup(typeof(EffectsGroup), OrderFirst = true)]
	[UpdateBefore(typeof(ResetEffects))]
	public class CreateAttachedEffects : GameSystemBase
	{
		// Token: 0x06000442 RID: 1090 RVA: 0x00012854 File Offset: 0x00010A54
		protected override void OnUpdate()
		{
			CreateAttachedEffects.<>c__DisplayClass0_0 CS$<>8__locals1 = default(CreateAttachedEffects.<>c__DisplayClass0_0);
			CS$<>8__locals1.<>4__this = this;
			CS$<>8__locals1.ecb = base.GetCommandBuffer(ECB.End);
			bool flag = base.HasSingleton<SRequireEffectUpdate>();
			CS$<>8__locals1.made_effect = false;
			ForEachLambdaJobDescription entities = base.Entities;
			CreateAttachedEffects.<>c__DisplayClass_OnUpdate_LambdaJob0 <>c__DisplayClass_OnUpdate_LambdaJob = default(CreateAttachedEffects.<>c__DisplayClass_OnUpdate_LambdaJob0);
			<>c__DisplayClass_OnUpdate_LambdaJob.ScheduleTimeInitialize(this, ref CS$<>8__locals1);
			base.CompleteDependency();
			EntityQuery entityQuery = this.<>OnUpdate_LambdaJob0_entityQuery;
			InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst = CreateAttachedEffects.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst;
			this.<>OnUpdate_LambdaJob0_profilerMarker.Begin();
			try
			{
				InternalCompilerInterface.RunJobChunk<CreateAttachedEffects.<>c__DisplayClass_OnUpdate_LambdaJob0>(ref <>c__DisplayClass_OnUpdate_LambdaJob, entityQuery, s_RunWithoutJobSystemDelegateFieldNoBurst);
			}
			finally
			{
				this.<>OnUpdate_LambdaJob0_profilerMarker.End();
			}
			<>c__DisplayClass_OnUpdate_LambdaJob.WriteToDisplayClass(ref CS$<>8__locals1);
			if (CS$<>8__locals1.made_effect && !flag)
			{
				Entity entity = CS$<>8__locals1.ecb.CreateEntity();
				CS$<>8__locals1.ecb.AddComponent(entity, typeof(SRequireEffectUpdate));
			}
			if (!CS$<>8__locals1.made_effect && flag)
			{
				CS$<>8__locals1.ecb.DestroyEntity(this._SingletonEntityQuery_SRequireEffectUpdate_1.GetSingletonEntity());
			}
		}

		// Token: 0x06000444 RID: 1092 RVA: 0x000129B8 File Offset: 0x00010BB8
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
			this.<>OnUpdate_LambdaJob0_entityQuery = CreateAttachedEffects.<>GetEntityQuery_ForOnUpdate_LambdaJob0_From(this);
			CreateAttachedEffects.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst = new InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate(CreateAttachedEffects.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem);
			this.<>OnUpdate_LambdaJob0_profilerMarker = new ProfilerMarker("OnUpdate_LambdaJob0");
			this._SingletonEntityQuery_SRequireEffectUpdate_1 = base.GetEntityQuery(new ComponentType[] { ComponentType.ReadOnly<SRequireEffectUpdate>() });
		}

		// Token: 0x06000445 RID: 1093 RVA: 0x00012A20 File Offset: 0x00010C20
		public static EntityQuery <>GetEntityQuery_ForOnUpdate_LambdaJob0_From(ComponentSystemBase componentSystem)
		{
			EntityQueryDesc[] array = new EntityQueryDesc[1];
			EntityQueryDesc entityQueryDesc = new EntityQueryDesc();
			array[0] = entityQueryDesc;
			entityQueryDesc.All = new ComponentType[]
			{
				ComponentType.ReadOnly<CEffectCreator>(),
				ComponentType.ReadOnly<CHeldBy>()
			};
			return componentSystem.GetEntityQuery(array);
		}

		// Token: 0x040003BC RID: 956
		private EntityQuery <>OnUpdate_LambdaJob0_entityQuery;

		// Token: 0x040003BD RID: 957
		private ProfilerMarker <>OnUpdate_LambdaJob0_profilerMarker;

		// Token: 0x040003BE RID: 958
		[ReadOnly]
		private EntityQuery _SingletonEntityQuery_SRequireEffectUpdate_1;

		// Token: 0x020001A4 RID: 420
		[DOTSCompilerGenerated]
		private struct <>c__DisplayClass_OnUpdate_LambdaJob0 : IJobChunk
		{
			// Token: 0x06000448 RID: 1096 RVA: 0x00012AA8 File Offset: 0x00010CA8
			internal void OriginalLambdaBody(Entity e, in CEffectCreator creator, in CHeldBy held_by)
			{
				if (this._ComponentDataFromEntity_CNoAttachedBonuses_0.HasComponent(held_by.Holder))
				{
					return;
				}
				CPartOfTableSet cpartOfTableSet;
				if (creator.AffectTables && this.<>4__this.Require<CPartOfTableSet>(held_by.Holder, out cpartOfTableSet) && !this.<>4__this.Has<CNoTableConsumables>(held_by.Holder))
				{
					DynamicBuffer<CAttachments> dynamicBuffer = this._BufferFromEntity_CAttachments_1[held_by.Holder];
					if (!creator.AllowMultiple)
					{
						foreach (CAttachments cattachments in dynamicBuffer)
						{
							if (this._ComponentDataFromEntity_CAttachedEffect_2.HasComponent(cattachments) && this._ComponentDataFromEntity_CAttachedEffect_2[cattachments].Source == creator.Source)
							{
								return;
							}
						}
					}
					Effect effect;
					if (GameData.Main.TryGet<Effect>(creator.Source, out effect, true))
					{
						Entity entity = this.ecb.CreateEntity();
						EffectHelpers.AddApplianceEffectComponents(this.ecb, entity, effect);
						EffectHelpers.AddAttachedEffectComponents(this.ecb, entity, effect);
						this.ecb.AddComponent<CPosition>(entity, new CPosition(this._ComponentDataFromEntity_CPosition_3[held_by.Holder]));
						this.ecb.AddComponent<CAttachedEffect>(entity, new CAttachedEffect
						{
							Parent = held_by.Holder,
							Source = creator.Source
						});
						this.ecb.DestroyEntity(e);
						this.ecb.SetComponent<CItemHolder>(held_by.Holder, default(CItemHolder));
						this.made_effect = true;
						DynamicBuffer<CTableSetParts> dynamicBuffer2;
						if (this.<>4__this.RequireBuffer<CTableSetParts>(cpartOfTableSet.TableSet, out dynamicBuffer2))
						{
							foreach (CTableSetParts ctableSetParts in dynamicBuffer2)
							{
								this.ecb.AppendToBuffer<CAttachments>(ctableSetParts, entity);
							}
						}
					}
				}
			}

			// Token: 0x06000449 RID: 1097 RVA: 0x00012CC4 File Offset: 0x00010EC4
			public void ReadFromDisplayClass(ref CreateAttachedEffects.<>c__DisplayClass0_0 displayClass)
			{
				this.<>4__this = displayClass.<>4__this;
				this.ecb = displayClass.ecb;
				this.made_effect = displayClass.made_effect;
			}

			// Token: 0x0600044A RID: 1098 RVA: 0x00012CEA File Offset: 0x00010EEA
			public void WriteToDisplayClass(ref CreateAttachedEffects.<>c__DisplayClass0_0 displayClass)
			{
				displayClass.<>4__this = this.<>4__this;
				displayClass.ecb = this.ecb;
				displayClass.made_effect = this.made_effect;
			}

			// Token: 0x0600044B RID: 1099 RVA: 0x00012D10 File Offset: 0x00010F10
			public unsafe void Execute(ArchetypeChunk chunk, int chunkIndex, int firstEntityIndex)
			{
				CreateAttachedEffects.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes = this._lambdaParameterValueProviders.PrepareToExecuteOnEntitiesInMethod(ref chunk, chunkIndex, firstEntityIndex);
				this._runtimes = &runtimes;
				this.IterateEntities(ref chunk, ref *this._runtimes);
			}

			// Token: 0x0600044C RID: 1100 RVA: 0x00012D54 File Offset: 0x00010F54
			public unsafe void IterateEntities(ref ArchetypeChunk chunk, ref CreateAttachedEffects.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes)
			{
				int count = chunk.Count;
				for (int i = 0; i < count; i++)
				{
					this.OriginalLambdaBody(*runtimes.runtime_e.For(i), runtimes.runtime_creator.For(i), runtimes.runtime_held_by.For(i));
				}
			}

			// Token: 0x0600044D RID: 1101 RVA: 0x00012DC8 File Offset: 0x00010FC8
			public void ScheduleTimeInitialize(CreateAttachedEffects componentSystem, ref CreateAttachedEffects.<>c__DisplayClass0_0 displayClass)
			{
				this._lambdaParameterValueProviders.ScheduleTimeInitialize(componentSystem);
				this.ReadFromDisplayClass(ref displayClass);
				this._ComponentDataFromEntity_CNoAttachedBonuses_0 = componentSystem.GetComponentDataFromEntity<CNoAttachedBonuses>(true);
				this._BufferFromEntity_CAttachments_1 = componentSystem.GetBufferFromEntity<CAttachments>(false);
				this._ComponentDataFromEntity_CAttachedEffect_2 = componentSystem.GetComponentDataFromEntity<CAttachedEffect>(true);
				this._ComponentDataFromEntity_CPosition_3 = componentSystem.GetComponentDataFromEntity<CPosition>(true);
			}

			// Token: 0x0600044E RID: 1102 RVA: 0x00012E20 File Offset: 0x00011020
			public unsafe static void RunWithoutJobSystem(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
			{
				ref CreateAttachedEffects.<>c__DisplayClass_OnUpdate_LambdaJob0 ptr = ref UnsafeUtility.AsRef<CreateAttachedEffects.<>c__DisplayClass_OnUpdate_LambdaJob0>(jobData);
				(ref ptr).RunWithoutJobs(ref *archetypeChunkIterator);
			}

			// Token: 0x040003C2 RID: 962
			public CreateAttachedEffects <>4__this;

			// Token: 0x040003C3 RID: 963
			public EntityCommandBuffer ecb;

			// Token: 0x040003C4 RID: 964
			public bool made_effect;

			// Token: 0x040003C5 RID: 965
			[ReadOnly]
			[NoAlias]
			private ComponentDataFromEntity<CNoAttachedBonuses> _ComponentDataFromEntity_CNoAttachedBonuses_0;

			// Token: 0x040003C6 RID: 966
			[NoAlias]
			private BufferFromEntity<CAttachments> _BufferFromEntity_CAttachments_1;

			// Token: 0x040003C7 RID: 967
			[NoAlias]
			[ReadOnly]
			private ComponentDataFromEntity<CAttachedEffect> _ComponentDataFromEntity_CAttachedEffect_2;

			// Token: 0x040003C8 RID: 968
			[NoAlias]
			[ReadOnly]
			private ComponentDataFromEntity<CPosition> _ComponentDataFromEntity_CPosition_3;

			// Token: 0x040003C9 RID: 969
			private CreateAttachedEffects.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders _lambdaParameterValueProviders;

			// Token: 0x040003CA RID: 970
			[NativeDisableUnsafePtrRestriction]
			private unsafe CreateAttachedEffects.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes* _runtimes;

			// Token: 0x040003CB RID: 971
			static InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst;

			// Token: 0x020001A5 RID: 421
			private struct LambdaParameterValueProviders
			{
				// Token: 0x0600044F RID: 1103 RVA: 0x00012E41 File Offset: 0x00011041
				public void ScheduleTimeInitialize(CreateAttachedEffects componentSystem)
				{
					this.forParameter_e.ScheduleTimeInitialize(componentSystem, true);
					this.forParameter_creator.ScheduleTimeInitialize(componentSystem, true);
					this.forParameter_held_by.ScheduleTimeInitialize(componentSystem, true);
				}

				// Token: 0x06000450 RID: 1104 RVA: 0x00012E6C File Offset: 0x0001106C
				public CreateAttachedEffects.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes PrepareToExecuteOnEntitiesInMethod(ref ArchetypeChunk p0, int p1, int p2)
				{
					return new CreateAttachedEffects.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes
					{
						runtime_e = this.forParameter_e.PrepareToExecuteOnEntitiesIn(ref p0),
						runtime_creator = this.forParameter_creator.PrepareToExecuteOnEntitiesIn(ref p0),
						runtime_held_by = this.forParameter_held_by.PrepareToExecuteOnEntitiesIn(ref p0)
					};
				}

				// Token: 0x040003CC RID: 972
				[ReadOnly]
				private LambdaParameterValueProvider_Entity forParameter_e;

				// Token: 0x040003CD RID: 973
				[ReadOnly]
				private LambdaParameterValueProvider_IComponentData<CEffectCreator> forParameter_creator;

				// Token: 0x040003CE RID: 974
				[ReadOnly]
				private LambdaParameterValueProvider_IComponentData<CHeldBy> forParameter_held_by;

				// Token: 0x020001A6 RID: 422
				public struct Runtimes
				{
					// Token: 0x040003CF RID: 975
					public LambdaParameterValueProvider_Entity.Runtime runtime_e;

					// Token: 0x040003D0 RID: 976
					public LambdaParameterValueProvider_IComponentData<CEffectCreator>.Runtime runtime_creator;

					// Token: 0x040003D1 RID: 977
					public LambdaParameterValueProvider_IComponentData<CHeldBy>.Runtime runtime_held_by;
				}
			}
		}
	}
}
