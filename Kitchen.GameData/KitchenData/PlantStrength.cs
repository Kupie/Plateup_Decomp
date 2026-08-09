using System;
using MessagePack;
using UnityEngine;

namespace KitchenData
{
	// Token: 0x0200007F RID: 127
	[MessagePackObject(false)]
	public struct PlantStrength
	{
		// Token: 0x06000135 RID: 309 RVA: 0x0000743C File Offset: 0x0000563C
		public int Lerp(int min, int max)
		{
			return Mathf.FloorToInt((float)(max - min) * this.Power + (float)min);
		}

		// Token: 0x06000136 RID: 310 RVA: 0x00007451 File Offset: 0x00005651
		public float Lerp(float min, float max)
		{
			return (max - min) * this.Power + min;
		}

		// Token: 0x06000137 RID: 311 RVA: 0x00007460 File Offset: 0x00005660
		public int PerBand(int baseline, int max_bands)
		{
			int num = Mathf.FloorToInt(this.Power * (float)(max_bands - 1));
			return baseline * (1 + num);
		}

		// Token: 0x17000032 RID: 50
		// (get) Token: 0x06000138 RID: 312 RVA: 0x00007484 File Offset: 0x00005684
		public static PlantStrength Random
		{
			get
			{
				float num = 0f;
				while (num < 10f && global::UnityEngine.Random.Range(0f, 1f) >= 0.5f)
				{
					num += 1f;
				}
				return new PlantStrength
				{
					Power = num / 10f
				};
			}
		}

		// Token: 0x06000139 RID: 313 RVA: 0x000074D8 File Offset: 0x000056D8
		public static PlantStrength RandomFromReward(int day, int heat)
		{
			float num = global::UnityEngine.Random.Range(0.5f, 1f) * ((float)heat / 15f) * 2f;
			float num2 = ((day < 15) ? 0f : (1f - Mathf.Pow(0.5f, Mathf.Floor((float)(day - 15) / 5f))));
			while (num < 10f && global::UnityEngine.Random.Range(0f, 1f) >= 0.5f - num2 * 0.2f)
			{
				num += 1f;
			}
			return new PlantStrength
			{
				Power = num / 10f
			};
		}

		// Token: 0x0600013A RID: 314 RVA: 0x00007578 File Offset: 0x00005778
		public override string ToString()
		{
			return string.Format("{0:F0}", this.Power * 10f);
		}

		// Token: 0x0600013B RID: 315 RVA: 0x00007598 File Offset: 0x00005798
		public static implicit operator PlantStrength(float power)
		{
			return new PlantStrength
			{
				Power = power
			};
		}

		// Token: 0x0400028C RID: 652
		[Key(0)]
		public float Power;
	}
}
