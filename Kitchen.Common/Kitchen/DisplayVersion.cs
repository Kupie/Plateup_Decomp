using System;
using KitchenMods;
using Platforms;
using TMPro;
using UnityEngine;

namespace Kitchen
{
	// Token: 0x0200050D RID: 1293
	public class DisplayVersion : MonoBehaviour
	{
		// Token: 0x06000F2C RID: 3884 RVA: 0x000404C8 File Offset: 0x0003E6C8
		private string GetBaseText()
		{
			if (PlatformSettings.IsDemoMode)
			{
				this.BaseText = "PlateUp! " + Application.version + " (DEMO)";
			}
			else
			{
				string text = "PlateUp! " + Application.version;
				int count = ModPreload.Mods.Count;
				if (count > 0)
				{
					this.BaseText = text + string.Format(" - {0} mod{1}", count, (count > 1) ? "s" : "");
				}
				else
				{
					this.BaseText = text;
				}
			}
			this.Text.text = this.BaseText;
			return this.BaseText;
		}

		// Token: 0x06000F2D RID: 3885 RVA: 0x00040563 File Offset: 0x0003E763
		private void Awake()
		{
			this.GetBaseText();
		}

		// Token: 0x06000F2E RID: 3886 RVA: 0x0004056C File Offset: 0x0003E76C
		private void Update()
		{
			bool flag;
			Preferences.TryGet<bool>(Pref.SpeedrunMode, out flag);
			if (this.SpeedrunModeInUse != flag)
			{
				if (flag)
				{
					this.Text.text = this.BaseText + " - Speedrun Mode";
				}
				else
				{
					this.Text.text = this.BaseText;
				}
			}
			this.SpeedrunModeInUse = flag;
		}

		// Token: 0x04000CDB RID: 3291
		public string BaseText;

		// Token: 0x04000CDC RID: 3292
		public TextMeshPro Text;

		// Token: 0x04000CDD RID: 3293
		private bool SpeedrunModeInUse;
	}
}
