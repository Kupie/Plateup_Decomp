using System;
using Kitchen;
using LogoMaker;
using UnityEngine;

namespace Code.Game.Common
{
	// Token: 0x02000004 RID: 4
	public class TestLogoCreator : MonoBehaviour
	{
		// Token: 0x06000007 RID: 7 RVA: 0x000021C8 File Offset: 0x000003C8
		public void Start()
		{
			this.LayoutCreator.Test("Seize-a Salad", false);
			base.transform.localRotation = Quaternion.LookRotation(Vector3.down, Vector3.forward);
			base.transform.localScale = Vector3.one * 0.2f;
			this.Image = Snapshot.RenderToTexture(512, 512, base.gameObject, 0.5f, 0.5f, -10f, 10f, default(Vector3)).Snapshot;
			Shader.SetGlobalTexture("_RestaurantLogo", this.Image);
		}

		// Token: 0x04000001 RID: 1
		public CreateTextLayout LayoutCreator;

		// Token: 0x04000002 RID: 2
		public Texture2D Image;
	}
}
