using System;
using System.Collections.Generic;
using KitchenData;
using UnityEngine;

namespace Kitchen
{
	// Token: 0x0200004B RID: 75
	public class NewLayoutSubview : MonoBehaviour, INewsItemSubview
	{
		// Token: 0x060000BB RID: 187 RVA: 0x00006E80 File Offset: 0x00005080
		public void SetItem(int id)
		{
			if (this.IsInitialised)
			{
				return;
			}
			this.IsInitialised = true;
			foreach (LayoutSampleView layoutSampleView in this.Views)
			{
				LayoutProfile layoutProfile;
				if (GameData.Main.TryGet<LayoutProfile>(id, out layoutProfile, true))
				{
					layoutSampleView.UpdateBlueprint(layoutProfile);
				}
			}
		}

		// Token: 0x040000E6 RID: 230
		public List<LayoutSampleView> Views;

		// Token: 0x040000E7 RID: 231
		public bool IsInitialised;
	}
}
