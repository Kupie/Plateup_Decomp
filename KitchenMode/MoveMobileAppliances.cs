using System;
using System.Collections.Generic;
using Kitchen.Layouts;
using KitchenData;
using Unity.Burst;
using Unity.Collections;
using Unity.Collections.LowLevel.Unsafe;
using Unity.Entities;
using Unity.Entities.CodeGeneratedJobForEach;
using Unity.Mathematics;
using Unity.Profiling;
using UnityEngine;

namespace Kitchen
{
	// Token: 0x020000C8 RID: 200
	public class MoveMobileAppliances : GameSystemBase
	{
		// Token: 0x06000147 RID: 327 RVA: 0x00008440 File Offset: 0x00006640
		protected override void OnUpdate()
		{
			MoveMobileAppliances.<>c__DisplayClass2_0 CS$<>8__locals1 = default(MoveMobileAppliances.<>c__DisplayClass2_0);
			CS$<>8__locals1.<>4__this = this;
			if (this.Directions == null)
			{
				this.Directions = new List<LayoutPosition>(LayoutHelpers.Directions);
			}
			CS$<>8__locals1.dt = base.Time.DeltaTime;
			ForEachLambdaJobDescription entities = base.Entities;
			MoveMobileAppliances.<>c__DisplayClass_OnUpdate_LambdaJob0 <>c__DisplayClass_OnUpdate_LambdaJob = default(MoveMobileAppliances.<>c__DisplayClass_OnUpdate_LambdaJob0);
			<>c__DisplayClass_OnUpdate_LambdaJob.ScheduleTimeInitialize(this, ref CS$<>8__locals1);
			base.CompleteDependency();
			EntityQuery entityQuery = this.<>OnUpdate_LambdaJob0_entityQuery;
			InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst = MoveMobileAppliances.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst;
			this.<>OnUpdate_LambdaJob0_profilerMarker.Begin();
			try
			{
				InternalCompilerInterface.RunJobChunk<MoveMobileAppliances.<>c__DisplayClass_OnUpdate_LambdaJob0>(ref <>c__DisplayClass_OnUpdate_LambdaJob, entityQuery, s_RunWithoutJobSystemDelegateFieldNoBurst);
			}
			finally
			{
				this.<>OnUpdate_LambdaJob0_profilerMarker.End();
			}
			<>c__DisplayClass_OnUpdate_LambdaJob.WriteToDisplayClass(ref CS$<>8__locals1);
		}

		// Token: 0x06000149 RID: 329 RVA: 0x0000851C File Offset: 0x0000671C
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
			this.<>OnUpdate_LambdaJob0_entityQuery = MoveMobileAppliances.<>GetEntityQuery_ForOnUpdate_LambdaJob0_From(this);
			MoveMobileAppliances.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst = new InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate(MoveMobileAppliances.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem);
			this.<>OnUpdate_LambdaJob0_profilerMarker = new ProfilerMarker("OnUpdate_LambdaJob0");
		}

		// Token: 0x0600014A RID: 330 RVA: 0x00008554 File Offset: 0x00006754
		public static EntityQuery <>GetEntityQuery_ForOnUpdate_LambdaJob0_From(ComponentSystemBase componentSystem)
		{
			EntityQueryDesc[] array = new EntityQueryDesc[1];
			EntityQueryDesc entityQueryDesc = new EntityQueryDesc();
			array[0] = entityQueryDesc;
			entityQueryDesc.All = new ComponentType[]
			{
				ComponentType.ReadWrite<CPosition>(),
				ComponentType.ReadWrite<CMobileAppliance>()
			};
			entityQueryDesc.None = new ComponentType[]
			{
				ComponentType.ReadWrite<CDisableAutomation>(),
				ComponentType.ReadWrite<CHeldAppliance>()
			};
			return componentSystem.GetEntityQuery(array);
		}

		// Token: 0x04000184 RID: 388
		private List<LayoutPosition> Directions;

		// Token: 0x04000185 RID: 389
		private EntityQuery <>OnUpdate_LambdaJob0_entityQuery;

		// Token: 0x04000186 RID: 390
		private ProfilerMarker <>OnUpdate_LambdaJob0_profilerMarker;

		// Token: 0x020000C9 RID: 201
		public enum TargetPriority
		{
			// Token: 0x04000188 RID: 392
			None,
			// Token: 0x04000189 RID: 393
			Base,
			// Token: 0x0400018A RID: 394
			Unclean,
			// Token: 0x0400018B RID: 395
			Dirt
		}

		// Token: 0x020000CB RID: 203
		[DOTSCompilerGenerated]
		private struct <>c__DisplayClass_OnUpdate_LambdaJob0 : IJobChunk
		{
			// Token: 0x0600014D RID: 333 RVA: 0x00008610 File Offset: 0x00006810
			internal void OriginalLambdaBody(Entity e, ref CPosition pos, ref CMobileAppliance mobile)
			{
				Vector3 vector = mobile.Target - pos.Position;
				if (vector.sqrMagnitude < 0.01f || vector.sqrMagnitude > 1.5f)
				{
					Vector3 vector2 = pos.Position.Rounded();
					this.<>4__this.Directions.ShuffleInPlace<LayoutPosition>();
					int room = this.<>4__this.TileManager.GetRoom(vector2);
					MoveMobileAppliances.TargetPriority targetPriority = MoveMobileAppliances.TargetPriority.None;
					Vector3 vector3 = Vector3.zero;
					foreach (LayoutPosition layoutPosition in this.<>4__this.Directions)
					{
						Vector3 vector4 = layoutPosition + vector2;
						Entity occupant = this.<>4__this.TileManager.GetOccupant(vector4, OccupancyLayer.Default);
						if ((!(occupant != default(Entity)) || this._ComponentDataFromEntity_CAllowMobilePathing_0.HasComponent(occupant)) && this.<>4__this.TileManager.GetRoom(vector4) == room)
						{
							if (!mobile.AimForDirt)
							{
								mobile.Target = vector4;
								return;
							}
							Entity occupant2 = this.<>4__this.TileManager.GetOccupant(vector4, OccupancyLayer.Floor);
							if (this._ComponentDataFromEntity_CMess_1.HasComponent(occupant2))
							{
								vector3 = vector4;
								targetPriority = MoveMobileAppliances.TargetPriority.Dirt;
								break;
							}
							if (occupant2 == default(Entity))
							{
								targetPriority = MoveMobileAppliances.TargetPriority.Unclean;
								vector3 = vector4;
							}
							else if (targetPriority == MoveMobileAppliances.TargetPriority.None)
							{
								vector3 = vector4;
								targetPriority = MoveMobileAppliances.TargetPriority.Base;
							}
						}
					}
					if (targetPriority != MoveMobileAppliances.TargetPriority.None)
					{
						mobile.Target = vector3;
						return;
					}
					mobile.Target = vector2;
					return;
				}
				else
				{
					pos.Rotation = quaternion.LookRotation(vector, new float3(0f, 1f, 0f));
					pos.Position += vector.normalized * this.dt * mobile.Speed * 0.5f;
				}
			}

			// Token: 0x0600014E RID: 334 RVA: 0x00008824 File Offset: 0x00006A24
			public void ReadFromDisplayClass(ref MoveMobileAppliances.<>c__DisplayClass2_0 displayClass)
			{
				this.<>4__this = displayClass.<>4__this;
				this.dt = displayClass.dt;
			}

			// Token: 0x0600014F RID: 335 RVA: 0x0000883E File Offset: 0x00006A3E
			public void WriteToDisplayClass(ref MoveMobileAppliances.<>c__DisplayClass2_0 displayClass)
			{
				displayClass.<>4__this = this.<>4__this;
				displayClass.dt = this.dt;
			}

			// Token: 0x06000150 RID: 336 RVA: 0x00008858 File Offset: 0x00006A58
			public unsafe void Execute(ArchetypeChunk chunk, int chunkIndex, int firstEntityIndex)
			{
				MoveMobileAppliances.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes = this._lambdaParameterValueProviders.PrepareToExecuteOnEntitiesInMethod(ref chunk, chunkIndex, firstEntityIndex);
				this._runtimes = &runtimes;
				this.IterateEntities(ref chunk, ref *this._runtimes);
			}

			// Token: 0x06000151 RID: 337 RVA: 0x0000889C File Offset: 0x00006A9C
			public unsafe void IterateEntities(ref ArchetypeChunk chunk, ref MoveMobileAppliances.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes)
			{
				int count = chunk.Count;
				for (int i = 0; i < count; i++)
				{
					this.OriginalLambdaBody(*runtimes.runtime_e.For(i), runtimes.runtime_pos.For(i), runtimes.runtime_mobile.For(i));
				}
			}

			// Token: 0x06000152 RID: 338 RVA: 0x0000890F File Offset: 0x00006B0F
			public void ScheduleTimeInitialize(MoveMobileAppliances componentSystem, ref MoveMobileAppliances.<>c__DisplayClass2_0 displayClass)
			{
				this._lambdaParameterValueProviders.ScheduleTimeInitialize(componentSystem);
				this.ReadFromDisplayClass(ref displayClass);
				this._ComponentDataFromEntity_CAllowMobilePathing_0 = componentSystem.GetComponentDataFromEntity<CAllowMobilePathing>(true);
				this._ComponentDataFromEntity_CMess_1 = componentSystem.GetComponentDataFromEntity<CMess>(true);
			}

			// Token: 0x06000153 RID: 339 RVA: 0x00008944 File Offset: 0x00006B44
			public unsafe static void RunWithoutJobSystem(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
			{
				ref MoveMobileAppliances.<>c__DisplayClass_OnUpdate_LambdaJob0 ptr = ref UnsafeUtility.AsRef<MoveMobileAppliances.<>c__DisplayClass_OnUpdate_LambdaJob0>(jobData);
				(ref ptr).RunWithoutJobs(ref *archetypeChunkIterator);
			}

			// Token: 0x0400018E RID: 398
			public MoveMobileAppliances <>4__this;

			// Token: 0x0400018F RID: 399
			public float dt;

			// Token: 0x04000190 RID: 400
			[ReadOnly]
			[NoAlias]
			private ComponentDataFromEntity<CAllowMobilePathing> _ComponentDataFromEntity_CAllowMobilePathing_0;

			// Token: 0x04000191 RID: 401
			[ReadOnly]
			[NoAlias]
			private ComponentDataFromEntity<CMess> _ComponentDataFromEntity_CMess_1;

			// Token: 0x04000192 RID: 402
			private MoveMobileAppliances.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders _lambdaParameterValueProviders;

			// Token: 0x04000193 RID: 403
			[NativeDisableUnsafePtrRestriction]
			private unsafe MoveMobileAppliances.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes* _runtimes;

			// Token: 0x04000194 RID: 404
			static InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst;

			// Token: 0x020000CC RID: 204
			private struct LambdaParameterValueProviders
			{
				// Token: 0x06000154 RID: 340 RVA: 0x00008965 File Offset: 0x00006B65
				public void ScheduleTimeInitialize(MoveMobileAppliances componentSystem)
				{
					this.forParameter_e.ScheduleTimeInitialize(componentSystem, true);
					this.forParameter_pos.ScheduleTimeInitialize(componentSystem, false);
					this.forParameter_mobile.ScheduleTimeInitialize(componentSystem, false);
				}

				// Token: 0x06000155 RID: 341 RVA: 0x00008990 File Offset: 0x00006B90
				public MoveMobileAppliances.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes PrepareToExecuteOnEntitiesInMethod(ref ArchetypeChunk p0, int p1, int p2)
				{
					return new MoveMobileAppliances.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes
					{
						runtime_e = this.forParameter_e.PrepareToExecuteOnEntitiesIn(ref p0),
						runtime_pos = this.forParameter_pos.PrepareToExecuteOnEntitiesIn(ref p0),
						runtime_mobile = this.forParameter_mobile.PrepareToExecuteOnEntitiesIn(ref p0)
					};
				}

				// Token: 0x04000195 RID: 405
				[ReadOnly]
				private LambdaParameterValueProvider_Entity forParameter_e;

				// Token: 0x04000196 RID: 406
				private LambdaParameterValueProvider_IComponentData<CPosition> forParameter_pos;

				// Token: 0x04000197 RID: 407
				private LambdaParameterValueProvider_IComponentData<CMobileAppliance> forParameter_mobile;

				// Token: 0x020000CD RID: 205
				public struct Runtimes
				{
					// Token: 0x04000198 RID: 408
					public LambdaParameterValueProvider_Entity.Runtime runtime_e;

					// Token: 0x04000199 RID: 409
					public LambdaParameterValueProvider_IComponentData<CPosition>.Runtime runtime_pos;

					// Token: 0x0400019A RID: 410
					public LambdaParameterValueProvider_IComponentData<CMobileAppliance>.Runtime runtime_mobile;
				}
			}
		}
	}
}
