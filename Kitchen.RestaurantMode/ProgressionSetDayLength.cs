using System;
using Unity.Collections;
using Unity.Entities;

namespace Kitchen
{
	// Token: 0x020001B7 RID: 439
	[UpdateInGroup(typeof(EndOfDayProgressionGroup))]
	public class ProgressionSetDayLength : StartOfNightSystem
	{
		// Token: 0x0600058A RID: 1418 RVA: 0x0001A920 File Offset: 0x00018B20
		protected override void OnUpdate()
		{
			int day = this._SingletonEntityQuery_SDay_43.GetSingleton<SDay>().Day;
			STime singleton = this._SingletonEntityQuery_STime_44.GetSingleton<STime>();
			singleton.DayLength = ProgressionHelpers.GetDayLength(day);
			float prepTime = base.GetOrDefault<SPrepTime>().PrepTime;
			if (prepTime > 0f)
			{
				singleton.DayLength *= 1f + prepTime;
			}
			this._SingletonEntityQuery_STime_45.SetSingleton<STime>(singleton);
		}

		// Token: 0x0600058C RID: 1420 RVA: 0x0001A9B4 File Offset: 0x00018BB4
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
			this._SingletonEntityQuery_SDay_43 = base.GetEntityQuery(new ComponentType[] { ComponentType.ReadOnly<SDay>() });
			this._SingletonEntityQuery_STime_44 = base.GetEntityQuery(new ComponentType[] { ComponentType.ReadOnly<STime>() });
			this._SingletonEntityQuery_STime_45 = base.GetEntityQuery(new ComponentType[] { ComponentType.ReadWrite<STime>() });
		}

		// Token: 0x04000441 RID: 1089
		[ReadOnly]
		private EntityQuery _SingletonEntityQuery_SDay_43;

		// Token: 0x04000442 RID: 1090
		[ReadOnly]
		private EntityQuery _SingletonEntityQuery_STime_44;

		// Token: 0x04000443 RID: 1091
		private EntityQuery _SingletonEntityQuery_STime_45;
	}
}
