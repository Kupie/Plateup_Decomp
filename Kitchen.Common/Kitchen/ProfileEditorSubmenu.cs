using System;
using Kitchen.Modules;
using UnityEngine;

namespace Kitchen
{
	// Token: 0x020001E4 RID: 484
	public abstract class ProfileEditorSubmenu : Menu<ProfileMenuAction>
	{
		// Token: 0x06000630 RID: 1584 RVA: 0x000197B4 File Offset: 0x000179B4
		protected ProfileEditorSubmenu(Transform container, ModuleList module_list)
			: base(container, module_list)
		{
			this.DefaultElementSize = new Vector2(2.5f, 0.35f);
			module_list.Padding = 0.05f;
		}

		// Token: 0x06000631 RID: 1585 RVA: 0x000197DE File Offset: 0x000179DE
		public void SetupWithPlayer(int player_id)
		{
			this.PlayerID = player_id;
			this.Setup(this.PlayerID);
		}

		// Token: 0x04000546 RID: 1350
		protected int PlayerID;
	}
}
