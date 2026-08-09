using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace KitchenData
{
	// Token: 0x0200007D RID: 125
	[CreateAssetMenu(fileName = "OvernightSpawns", menuName = "Kitchen/Overnight Spawns")]
	public class GardenProfile : GameDataObject
	{
		// Token: 0x06000132 RID: 306 RVA: 0x000073A4 File Offset: 0x000055A4
		protected override void InitialiseDefaults()
		{
			this.Spawns = new List<GardenProfile.SpawnProbability>();
		}

		// Token: 0x06000133 RID: 307 RVA: 0x000073B4 File Offset: 0x000055B4
		public int GetSpawn()
		{
			foreach (GardenProfile.SpawnProbability spawnProbability in this.Spawns)
			{
				if (global::UnityEngine.Random.value < spawnProbability.Chance)
				{
					return spawnProbability.Item.ID;
				}
			}
			return this.Spawns.Last<GardenProfile.SpawnProbability>().Item.ID;
		}

		// Token: 0x04000283 RID: 643
		public Appliance SpawnHolder;

		// Token: 0x04000284 RID: 644
		public List<GardenProfile.SpawnProbability> Spawns;

		// Token: 0x0200011F RID: 287
		[Serializable]
		public struct SpawnProbability
		{
			// Token: 0x040004EC RID: 1260
			public Item Item;

			// Token: 0x040004ED RID: 1261
			public float Chance;
		}
	}
}
