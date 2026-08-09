using System;
using UnityEngine;

namespace Kitchen.Modules
{
	// Token: 0x0200062F RID: 1583
	[CreateAssetMenu(fileName = "GridMenuPaginatedGenericConfig", menuName = "Kitchen/GridMenu/Paginated")]
	public class GridMenuPaginatedGenericConfig : GridMenuGenericConfig
	{
		// Token: 0x06001396 RID: 5014 RVA: 0x00050152 File Offset: 0x0004E352
		public override GridMenu Instantiate(Transform container, int player, bool has_back)
		{
			return new GenericPaginatedGridMenu(this.Items, container, player, has_back);
		}
	}
}
