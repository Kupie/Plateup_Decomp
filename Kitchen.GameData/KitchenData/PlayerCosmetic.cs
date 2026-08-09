using System;
using System.Collections.Generic;
using UnityEngine;

namespace KitchenData
{
	// Token: 0x0200005D RID: 93
	[CreateAssetMenu(menuName = "Kitchen/Player Cosmetic", fileName = "Player Cosmetic")]
	public class PlayerCosmetic : LocalisedGameDataObject<CosmeticInfo>
	{
		// Token: 0x1700001A RID: 26
		// (get) Token: 0x060000D5 RID: 213 RVA: 0x00006344 File Offset: 0x00004544
		public GameObject IconPrefab
		{
			get
			{
				if (!(this._IconPrefab == null))
				{
					return this._IconPrefab;
				}
				return this.Visual;
			}
		}

		// Token: 0x060000D6 RID: 214 RVA: 0x00006361 File Offset: 0x00004561
		protected override void InitialiseDefaults()
		{
		}

		// Token: 0x060000D7 RID: 215 RVA: 0x00006363 File Offset: 0x00004563
		public override void SetupFinal()
		{
			base.SetupFinal();
			if (this.CustomerSettings == null)
			{
				this.CustomerSettings = new List<RestaurantSetting>();
			}
		}

		// Token: 0x040001CA RID: 458
		public CosmeticType CosmeticType;

		// Token: 0x040001CB RID: 459
		public List<RestaurantSetting> CustomerSettings = new List<RestaurantSetting>();

		// Token: 0x040001CC RID: 460
		public bool DisableInGame;

		// Token: 0x040001CD RID: 461
		public bool IsDefault;

		// Token: 0x040001CE RID: 462
		public bool BlockHats;

		// Token: 0x040001CF RID: 463
		public float HeadSize = 1f;

		// Token: 0x040001D0 RID: 464
		public bool HideBody;

		// Token: 0x040001D1 RID: 465
		public ContentPack RequiresDLC;

		// Token: 0x040001D2 RID: 466
		public GameObject Visual;

		// Token: 0x040001D3 RID: 467
		[SerializeField]
		private GameObject _IconPrefab;
	}
}
