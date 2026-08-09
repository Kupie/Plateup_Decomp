using System;
using System.Collections.Generic;
using UnityEngine;

namespace KitchenData
{
	// Token: 0x0200005E RID: 94
	[CreateAssetMenu(fileName = "Crate Set", menuName = "Kitchen/Crate Set")]
	public class CrateSet : GameDataObject
	{
		// Token: 0x060000D9 RID: 217 RVA: 0x0000639C File Offset: 0x0000459C
		protected override void InitialiseDefaults()
		{
			this.Options = new List<Appliance>();
		}

		// Token: 0x060000DA RID: 218 RVA: 0x000063A9 File Offset: 0x000045A9
		public override void SetupForGame()
		{
			if (this.Options == null)
			{
				this.Options = new List<Appliance>();
			}
		}

		// Token: 0x040001D4 RID: 468
		public List<Appliance> Options;
	}
}
