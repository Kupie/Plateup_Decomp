using System;
using UnityEngine;

namespace KitchenData
{
	// Token: 0x02000067 RID: 103
	[CreateAssetMenu(fileName = "Decor", menuName = "Kitchen/Decoration/Decor", order = 3)]
	public class Decor : GameDataObject
	{
		// Token: 0x060000ED RID: 237 RVA: 0x00006B88 File Offset: 0x00004D88
		protected override void InitialiseDefaults()
		{
		}

		// Token: 0x0400021B RID: 539
		public Material Material;

		// Token: 0x0400021C RID: 540
		public Appliance ApplicatorAppliance;

		// Token: 0x0400021D RID: 541
		public LayoutMaterialType Type;

		// Token: 0x0400021E RID: 542
		public bool IsAvailable = true;
	}
}
