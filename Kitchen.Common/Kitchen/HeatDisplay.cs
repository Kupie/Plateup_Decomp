using System;
using Sirenix.OdinInspector;
using TMPro;
using UnityEngine;

namespace Kitchen
{
	// Token: 0x02000511 RID: 1297
	public class HeatDisplay : SerializedMonoBehaviour
	{
		// Token: 0x06000F40 RID: 3904 RVA: 0x0004089C File Offset: 0x0003EA9C
		public void SetHeat(int level)
		{
			if (level == 0)
			{
				this.Container.SetActive(false);
				return;
			}
			this.Container.SetActive(true);
			if (this.UseTickMode)
			{
				this.LevelDisplay.text = ((level == 1) ? "<sprite name=\"ready\">" : string.Format("<sprite name=\"{0}heat\">", level - 1));
			}
			else
			{
				this.LevelDisplay.text = string.Format("<sprite name=\"{0}heat\">", level);
			}
			if (this.MaxLevelObject)
			{
				this.MaxLevelObject.SetActive(level >= 10);
			}
		}

		// Token: 0x06000F41 RID: 3905 RVA: 0x00040934 File Offset: 0x0003EB34
		public void SetChill(int level)
		{
			if (level == 0)
			{
				this.Container.SetActive(false);
				return;
			}
			this.Container.SetActive(true);
			this.LevelDisplay.text = ((level == 1 && this.UseTickMode) ? "<sprite name=\"ready\">" : string.Format("<sprite name=\"{0}chill\">", level));
			if (this.MaxLevelObject)
			{
				this.MaxLevelObject.SetActive(false);
			}
		}

		// Token: 0x04000CEA RID: 3306
		public bool UseTickMode;

		// Token: 0x04000CEB RID: 3307
		public GameObject Container;

		// Token: 0x04000CEC RID: 3308
		public GameObject MaxLevelObject;

		// Token: 0x04000CED RID: 3309
		public TextMeshPro LevelDisplay;
	}
}
