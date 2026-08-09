using System;
using Kitchen.Layouts;
using KitchenData;
using UnityEngine;

namespace Kitchen
{
	// Token: 0x02000310 RID: 784
	public class LayoutSampleView : MonoBehaviour
	{
		// Token: 0x17000068 RID: 104
		// (get) Token: 0x0600096F RID: 2415 RVA: 0x00012988 File Offset: 0x00010B88
		private MemoryManagerHandle MemoryManagerHandle
		{
			get
			{
				return this;
			}
		}

		// Token: 0x06000970 RID: 2416 RVA: 0x000297DC File Offset: 0x000279DC
		private void OnDestroy()
		{
			this.MemoryManagerHandle.Dispose();
		}

		// Token: 0x06000971 RID: 2417 RVA: 0x000297F8 File Offset: 0x000279F8
		public void UpdateBlueprint(LayoutProfile profile)
		{
			LayoutBlueprint layoutBlueprint = this.ConstructLayout(profile);
			if (this.Renderer != null)
			{
				this.MemoryManagerHandle.Register<Material>(this.Renderer.material).SetTexture("_Image", PrefabSnapshot.GetLayoutSnapshot(this.DisplayPrefab, layoutBlueprint));
			}
		}

		// Token: 0x06000972 RID: 2418 RVA: 0x0002984C File Offset: 0x00027A4C
		private LayoutBlueprint ConstructLayout(LayoutProfile profile)
		{
			LayoutDecorator layoutDecorator = null;
			LayoutBlueprint layoutBlueprint = null;
			int num = 100;
			bool flag = false;
			for (int i = 0; i < num; i++)
			{
				try
				{
					layoutBlueprint = profile.Graph.Build(0);
					layoutDecorator = new LayoutDecorator(layoutBlueprint, profile, GameData.Main.Get<RestaurantSetting>(AssetReference.DefaultSetting));
					layoutDecorator.AttemptDecoration();
					flag = true;
					break;
				}
				catch (LayoutFailureException)
				{
				}
			}
			if (!flag || ((layoutDecorator != null) ? layoutDecorator.Decorations : null) == null)
			{
				throw new Exception(string.Format("Giving up after {0} attempts", num));
			}
			return layoutBlueprint;
		}

		// Token: 0x0400083F RID: 2111
		public MeshRenderer Renderer;

		// Token: 0x04000840 RID: 2112
		public SiteView DisplayPrefab;
	}
}
