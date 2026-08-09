using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using KitchenData;
using Unity.Collections;
using Unity.Entities;
using UnityEngine;

namespace Kitchen
{
	// Token: 0x02000010 RID: 16
	[UpdateInGroup(typeof(CustomerSchedulingGroup))]
	public class CreateCustomerSchedule : RestaurantSystem
	{
		// Token: 0x0600001C RID: 28 RVA: 0x00002B84 File Offset: 0x00000D84
		protected override void Initialise()
		{
			base.Initialise();
			this.Players = base.GetEntityQuery(new EntityQueryDesc[] { new QueryHelper().All(new ComponentType[] { typeof(CPlayer) }).None(new ComponentType[] { typeof(CJoiningPlayer) }) });
			this.Schedule = base.GetEntityQuery(new ComponentType[] { typeof(CScheduledCustomer) });
			this.CustomerTypes = base.GetEntityQuery(new ComponentType[]
			{
				typeof(CCustomerSpawnDefinition),
				typeof(CCustomerType)
			});
			this.SpawnMultipliers = base.GetEntityQuery(new ComponentType[] { typeof(CCustomerSpawnModifier) });
			base.RequireSingletonForUpdate<SKitchenParameters>();
		}

		// Token: 0x0600001D RID: 29 RVA: 0x00002C8C File Offset: 0x00000E8C
		private void FindCustomerType()
		{
			if (this.GenericCustomerType != null)
			{
				return;
			}
			foreach (CustomerType customerType in base.Data.Get<CustomerType>())
			{
				if (customerType.IsGenericGroup)
				{
					this.GenericCustomerType = customerType;
					break;
				}
			}
		}

		// Token: 0x0600001E RID: 30 RVA: 0x00002CF8 File Offset: 0x00000EF8
		protected override void OnUpdate()
		{
			if (base.Has<SPracticeMode>())
			{
				return;
			}
			this.FindCustomerType();
			int num = base.GetOrDefault<SDay>().Day + (base.Has<SIsNightTime>() ? 1 : 0);
			using (NativeArray<CCustomerSpawnModifier> nativeArray = this.SpawnMultipliers.ToComponentDataArray<CCustomerSpawnModifier>(Allocator.Temp))
			{
				using (NativeArray<CCustomerSpawnDefinition> nativeArray2 = this.CustomerTypes.ToComponentDataArray<CCustomerSpawnDefinition>(Allocator.Temp))
				{
					using (NativeArray<CCustomerType> nativeArray3 = this.CustomerTypes.ToComponentDataArray<CCustomerType>(Allocator.Temp))
					{
						ValueTuple<FixedListInt128, FixedListFloat128> typeProbabilities = CreateCustomerSchedule.GetTypeProbabilities(nativeArray2, nativeArray3, this.GenericCustomerType.ID);
						FixedListInt128 item = typeProbabilities.Item1;
						FixedListFloat128 item2 = typeProbabilities.Item2;
						KitchenParameters parameters = base.GetOrDefault<SKitchenParameters>().Parameters;
						Factor factor = default(Factor);
						Factor factor2 = default(Factor);
						foreach (CCustomerSpawnModifier ccustomerSpawnModifier in nativeArray)
						{
							factor += ccustomerSpawnModifier.BaseCustomerMultiplier;
							Factor factor3 = factor2;
							Factor perDayCustomerMultiplier = ccustomerSpawnModifier.PerDayCustomerMultiplier;
							factor2 = factor3 + perDayCustomerMultiplier.Repeat((float)num);
						}
						parameters.CustomersPerHour *= factor;
						parameters.CustomersPerHour *= factor2;
						SLargestTableSize orDefault = base.GetOrDefault<SLargestTableSize>();
						ScheduleParameters scheduleParameters = new ScheduleParameters
						{
							IsPracticeMode = base.Has<SPracticeMode>(),
							Day = num,
							Players = this.Players.CalculateEntityCount(),
							Parameters = parameters,
							CustomersPerHour = base.Data.Difficulty.CustomersPerHourBase,
							CustomersPerHourIncrease = base.Data.Difficulty.CustomersPerHourIncreasePerDay,
							Status = base.GetOrCreate<SGlobalStatusList>().StatusList,
							TypeValues = item,
							TypeProbabilities = item2,
							MaxTableSize = orDefault.LargestTableSize,
							PrepTime = base.GetOrDefault<SPrepTime>().PrepTime
						};
						int hashCode = scheduleParameters.GetHashCode();
						int hash = base.GetOrCreate<CreateCustomerSchedule.SCacheHash>().Hash;
						if (hashCode != hash)
						{
							base.EntityManager.DestroyEntity(this.Schedule);
							this.GetCustomersForDay(scheduleParameters);
							base.Set<CreateCustomerSchedule.SCacheHash>(new CreateCustomerSchedule.SCacheHash
							{
								Hash = hashCode
							});
							base.Set<SRequireSchedulingUpdate>();
						}
						else
						{
							base.Clear<SRequireSchedulingUpdate>();
						}
					}
				}
			}
		}

		// Token: 0x0600001F RID: 31 RVA: 0x00002FBC File Offset: 0x000011BC
		public float DetermineTotalCustomers(ScheduleParameters schedule_parameters)
		{
			float dayLength = ProgressionHelpers.GetDayLength(schedule_parameters.Day);
			float num = DifficultyHelpers.CustomerPlayersRateModifier(schedule_parameters.Players);
			float num2;
			switch (schedule_parameters.Parameters.CurrentCourses)
			{
			case 1:
				num2 = 1f;
				break;
			case 2:
				num2 = 1.25f;
				break;
			case 3:
				num2 = 1.5f;
				break;
			default:
				num2 = 1f;
				break;
			}
			float num3 = num2;
			float num4 = schedule_parameters.Parameters.CustomersPerHour * DifficultyHelpers.CustomerModifierRateModifier(schedule_parameters.Parameters.CustomersPerHourReduction);
			switch (schedule_parameters.Day)
			{
			case 0:
				num2 = 1f;
				break;
			case 1:
				num2 = 1.25f;
				break;
			case 2:
				num2 = 1.5f;
				break;
			default:
				num2 = schedule_parameters.CustomersPerHour + schedule_parameters.CustomersPerHourIncrease * (float)(schedule_parameters.Day - 3);
				break;
			}
			float num5 = num2;
			if (schedule_parameters.Day > ProgressionHelpers.FinalDay)
			{
				num5 += schedule_parameters.CustomersPerHourIncrease * Mathf.Pow((float)(schedule_parameters.Day - ProgressionHelpers.FinalDay), 1.5f);
			}
			return dayLength / 25f * num4 * num5 * num / num3;
		}

		// Token: 0x06000020 RID: 32 RVA: 0x000030DC File Offset: 0x000012DC
		public void GetCustomersForDay(ScheduleParameters schedule_parameters)
		{
			CreateCustomerSchedule.<>c__DisplayClass12_0 CS$<>8__locals1;
			CS$<>8__locals1.<>4__this = this;
			CS$<>8__locals1.schedule_parameters = schedule_parameters;
			using (base.Seed(1997821, CS$<>8__locals1.schedule_parameters.Day))
			{
				float num = 0.2f;
				float num2 = 0.5f;
				float num3 = 0.8f;
				bool flag = CS$<>8__locals1.schedule_parameters.HasStatus(RestaurantStatus.CustomersAllRush);
				float num4 = 1f;
				float num5 = this.DetermineTotalCustomers(CS$<>8__locals1.schedule_parameters);
				if (CS$<>8__locals1.schedule_parameters.HasStatus(RestaurantStatus.CustomersAfterClosingTime))
				{
					num4 = 1.2f;
					num5 *= num4;
				}
				CreateCustomerSchedule.SAnalysis sanalysis = new CreateCustomerSchedule.SAnalysis
				{
					SmallestGroupPossibility = 999
				};
				this._Groups.Clear();
				for (int i = 0; i < CS$<>8__locals1.schedule_parameters.TypeValues.Length; i++)
				{
					int num6 = CS$<>8__locals1.schedule_parameters.TypeValues[i];
					float num7 = CS$<>8__locals1.schedule_parameters.TypeProbabilities[i];
					CustomerType customerType;
					if (base.Data.TryGet<CustomerType>(num6, out customerType, false))
					{
						float expectedGroupSize = customerType.GetExpectedGroupSize(CS$<>8__locals1.schedule_parameters);
						if (expectedGroupSize > 0f)
						{
							float num8 = num5 * num7 / expectedGroupSize;
							ValueTuple<int, int> groupSizeBounds = customerType.GetGroupSizeBounds(CS$<>8__locals1.schedule_parameters);
							sanalysis.SmallestGroupPossibility = Mathf.Min(sanalysis.SmallestGroupPossibility, groupSizeBounds.Item1);
							sanalysis.LargestGroupPossibility = Mathf.Max(sanalysis.LargestGroupPossibility, groupSizeBounds.Item2);
							int num9 = 0;
							while ((float)num9 < num8)
							{
								this._Groups.Add(new ScheduleGroup
								{
									Type = customerType
								});
								num9++;
							}
						}
					}
				}
				base.Set<CreateCustomerSchedule.SAnalysis>(sanalysis);
				this._Groups.ShuffleInPlace<ScheduleGroup>();
				CS$<>8__locals1.total_groups = this._Groups.Count;
				float num10 = 0.1f * num4 / (float)CS$<>8__locals1.total_groups;
				for (int j = 0; j < this._Groups.Count; j++)
				{
					CustomerType type = this._Groups[j].Type;
					int groupSize = type.GetGroupSize(CS$<>8__locals1.schedule_parameters);
					if (j == 0 && !flag)
					{
						this.AddGroup(type, groupSize, 0f, false, CS$<>8__locals1.schedule_parameters.PrepTime);
					}
					else
					{
						float num11 = num4 * (float)j / (float)CS$<>8__locals1.total_groups;
						float num12 = global::UnityEngine.Random.Range(num11 - num10, num11 + num10);
						if (num12 > 1f)
						{
							num12 = 1.1f + (num12 - 1f) * 2f;
						}
						else if (flag)
						{
							num12 = ((num12 < (num + num2) / 2f) ? num : ((num12 < (num2 + num3) / 2f) ? num2 : num3));
						}
						this.AddGroup(type, groupSize, Mathf.Clamp(num12, 0f, num4), false, CS$<>8__locals1.schedule_parameters.PrepTime);
					}
				}
				if (CS$<>8__locals1.schedule_parameters.HasStatus(RestaurantStatus.MorningRush))
				{
					this.<GetCustomersForDay>g__add_rush|12_0(num, ref CS$<>8__locals1);
				}
				if (CS$<>8__locals1.schedule_parameters.HasStatus(RestaurantStatus.LunchRush))
				{
					this.<GetCustomersForDay>g__add_rush|12_0(num2, ref CS$<>8__locals1);
				}
				if (CS$<>8__locals1.schedule_parameters.HasStatus(RestaurantStatus.DinnerRush))
				{
					this.<GetCustomersForDay>g__add_rush|12_0(num3, ref CS$<>8__locals1);
				}
			}
		}

		// Token: 0x06000021 RID: 33 RVA: 0x00003434 File Offset: 0x00001634
		private void AddGroup(CustomerType type, int group_size, float time, bool is_special, float prep_time)
		{
			STime stime;
			if (base.Has<SIsDayTime>() && base.Require<STime>(out stime) && time < stime.TimeOfDayUnbounded)
			{
				return;
			}
			Entity entity = base.EntityManager.CreateEntity(new ComponentType[] { typeof(CScheduledCustomer) });
			if (prep_time != 0f)
			{
				float num = 1f - 1f / (1f + prep_time);
				time = time / (1f + prep_time) + num;
			}
			base.Set<CScheduledCustomer>(entity, new CScheduledCustomer
			{
				GroupSize = group_size,
				TimeOfDay = time
			});
			base.Set<CCustomerType>(entity, new CCustomerType
			{
				Type = type.ID
			});
			if (is_special)
			{
				base.Set<CExtraScheduledCustomer>(entity);
			}
		}

		// Token: 0x06000022 RID: 34 RVA: 0x00003500 File Offset: 0x00001700
		public static ValueTuple<FixedListInt128, FixedListFloat128> GetTypeProbabilities(NativeArray<CCustomerSpawnDefinition> spawns, NativeArray<CCustomerType> types, int generic_type_id)
		{
			FixedListInt128 fixedListInt = default(FixedListInt128);
			FixedListFloat128 fixedListFloat = default(FixedListFloat128);
			float num = 0f;
			foreach (CCustomerSpawnDefinition ccustomerSpawnDefinition in spawns)
			{
				num += ccustomerSpawnDefinition.Probability;
			}
			float num2 = ((num > 1f) ? (1f / num) : 1f);
			float num3 = Mathf.Max(1f - num, 0f);
			for (int i = 0; i < spawns.Length; i++)
			{
				CCustomerSpawnDefinition ccustomerSpawnDefinition2 = spawns[i];
				fixedListInt.Add(in types[i].Type);
				float num4 = ccustomerSpawnDefinition2.Probability * num2;
				fixedListFloat.Add(in num4);
			}
			if (num3 > 0f)
			{
				fixedListInt.Add(in generic_type_id);
				fixedListFloat.Add(in num3);
			}
			return new ValueTuple<FixedListInt128, FixedListFloat128>(fixedListInt, fixedListFloat);
		}

		// Token: 0x06000024 RID: 36 RVA: 0x00003618 File Offset: 0x00001818
		[CompilerGenerated]
		private void <GetCustomersForDay>g__add_rush|12_0(float time, ref CreateCustomerSchedule.<>c__DisplayClass12_0 A_2)
		{
			float num = Mathf.Max(1f, (float)A_2.total_groups * 0.15f);
			int num2 = 0;
			while ((float)num2 < num)
			{
				CustomerType genericCustomerType = this.GenericCustomerType;
				int groupSize = genericCustomerType.GetGroupSize(A_2.schedule_parameters);
				this.AddGroup(genericCustomerType, groupSize, time, true, A_2.schedule_parameters.PrepTime);
				num2++;
			}
		}

		// Token: 0x06000025 RID: 37 RVA: 0x000021E4 File Offset: 0x000003E4
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
		}

		// Token: 0x04000010 RID: 16
		private EntityQuery Players;

		// Token: 0x04000011 RID: 17
		private EntityQuery Schedule;

		// Token: 0x04000012 RID: 18
		private EntityQuery CustomerTypes;

		// Token: 0x04000013 RID: 19
		private EntityQuery SpawnMultipliers;

		// Token: 0x04000014 RID: 20
		private CustomerType GenericCustomerType;

		// Token: 0x04000015 RID: 21
		private List<ScheduleGroup> _Groups = new List<ScheduleGroup>();

		// Token: 0x02000011 RID: 17
		private struct SCacheHash : IComponentData
		{
			// Token: 0x04000016 RID: 22
			public int Hash;
		}

		// Token: 0x02000012 RID: 18
		public struct SAnalysis : IComponentData
		{
			// Token: 0x04000017 RID: 23
			public int SmallestGroupPossibility;

			// Token: 0x04000018 RID: 24
			public int LargestGroupPossibility;
		}
	}
}
