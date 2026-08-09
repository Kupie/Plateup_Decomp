using System;
using Unity.Entities;
using UnityEngine;

namespace Kitchen
{
	// Token: 0x0200001B RID: 27
	public class AchievementFireRecovery : AchievementRequiresEndDay<AchievementFireRecovery.SState>
	{
		// Token: 0x1700000A RID: 10
		// (get) Token: 0x06000045 RID: 69 RVA: 0x00002D19 File Offset: 0x00000F19
		protected override string Identifier
		{
			get
			{
				return "FIRE_RECOVERY";
			}
		}

		// Token: 0x06000046 RID: 70 RVA: 0x00002D20 File Offset: 0x00000F20
		protected override void Initialise()
		{
			base.Initialise();
			this.Fires = base.GetEntityQuery(new ComponentType[] { typeof(CFire) });
		}

		// Token: 0x06000047 RID: 71 RVA: 0x00002D50 File Offset: 0x00000F50
		protected override bool IsSatisfied(AchievementFireRecovery.SState data)
		{
			return data.IsSatisfied;
		}

		// Token: 0x06000048 RID: 72 RVA: 0x00002D58 File Offset: 0x00000F58
		protected override void Reset(ref AchievementFireRecovery.SState data)
		{
			data.FireTime = 0f;
			data.IsSatisfied = false;
		}

		// Token: 0x06000049 RID: 73 RVA: 0x00002D6C File Offset: 0x00000F6C
		protected override void Check(ref AchievementFireRecovery.SState data)
		{
			if (this.Fires.IsEmpty)
			{
				data.FireTime = 0f;
			}
			else
			{
				data.FireTime += base.Time.DeltaTime;
			}
			if (data.FireTime > 15f)
			{
				if (!data.IsSatisfied)
				{
					Debug.LogWarning(this.Identifier + " ready to unlock!");
				}
				data.IsSatisfied = true;
			}
		}

		// Token: 0x0600004B RID: 75 RVA: 0x00002DE1 File Offset: 0x00000FE1
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
		}

		// Token: 0x04000037 RID: 55
		public const float RequiredTime = 15f;

		// Token: 0x04000038 RID: 56
		private EntityQuery Fires;

		// Token: 0x0200001C RID: 28
		public struct SState : IComponentData
		{
			// Token: 0x04000039 RID: 57
			public float FireTime;

			// Token: 0x0400003A RID: 58
			public bool IsSatisfied;
		}
	}
}
