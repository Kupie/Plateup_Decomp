using System;
using KitchenData;
using UnityEngine;

namespace Kitchen
{
	// Token: 0x0200001C RID: 28
	public static class Add
	{
		// Token: 0x0600006F RID: 111 RVA: 0x0000554E File Offset: 0x0000374E
		public static TutorialAction Appliance(int appliance, Vector3 pos, Vector3 facing)
		{
			return new TutorialSpawnAppliance(appliance, pos, facing, false);
		}

		// Token: 0x06000070 RID: 112 RVA: 0x00005559 File Offset: 0x00003759
		public static TutorialAction Provider(int provider_of, Vector3 pos, Vector3 facing)
		{
			return new TutorialSpawnAppliance(provider_of, pos, facing, true);
		}

		// Token: 0x06000071 RID: 113 RVA: 0x00005564 File Offset: 0x00003764
		public static TutorialAction Table(Vector3 pos, Vector3 facing)
		{
			return new TutorialSpawnTable(pos, facing);
		}

		// Token: 0x06000072 RID: 114 RVA: 0x0000556D File Offset: 0x0000376D
		public static TutorialAction Item(int item_id, Vector3 pos)
		{
			return new TutorialSpawnItem(item_id, pos);
		}

		// Token: 0x06000073 RID: 115 RVA: 0x00005576 File Offset: 0x00003776
		public static TutorialAction Customer(Vector3 pos, int count = 1, bool order_sides = false, bool low_patience = false)
		{
			return new TutorialSpawnCustomer(pos, count, order_sides, low_patience);
		}

		// Token: 0x06000074 RID: 116 RVA: 0x00005581 File Offset: 0x00003781
		public static TutorialAction Main(int item, params int[] ingredients)
		{
			return new TutorialAddMenuItem(item, MenuPhase.Main, ingredients);
		}

		// Token: 0x06000075 RID: 117 RVA: 0x0000558B File Offset: 0x0000378B
		public static TutorialAction Side(int item, params int[] ingredients)
		{
			return new TutorialAddMenuItem(item, MenuPhase.Side, ingredients);
		}

		// Token: 0x06000076 RID: 118 RVA: 0x00005595 File Offset: 0x00003795
		public static TutorialAction Fire(Vector3 location)
		{
			return new TutorialSetFire(location);
		}
	}
}
