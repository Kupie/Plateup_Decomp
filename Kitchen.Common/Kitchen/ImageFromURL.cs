using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Kitchen
{
	// Token: 0x02000512 RID: 1298
	public class ImageFromURL : MonoBehaviour
	{
		// Token: 0x06000F43 RID: 3907 RVA: 0x000409A4 File Offset: 0x0003EBA4
		private void Attempt(string url)
		{
			base.StartCoroutine(this.LoadURL(url));
		}

		// Token: 0x06000F44 RID: 3908 RVA: 0x000409B4 File Offset: 0x0003EBB4
		private IEnumerator LoadURL(string url)
		{
			ImageFromURL.<LoadURL>d__4 <LoadURL>d__ = new ImageFromURL.<LoadURL>d__4(0);
			<LoadURL>d__.<>4__this = this;
			<LoadURL>d__.url = url;
			return <LoadURL>d__;
		}

		// Token: 0x06000F45 RID: 3909 RVA: 0x000409CA File Offset: 0x0003EBCA
		private void SetImage(Texture2D texture)
		{
			this.Renderer.material.SetTexture(this.Property, texture);
		}

		// Token: 0x04000CEE RID: 3310
		public static Dictionary<string, Texture2D> Cache = new Dictionary<string, Texture2D>();

		// Token: 0x04000CEF RID: 3311
		public Renderer Renderer;

		// Token: 0x04000CF0 RID: 3312
		public string Property;
	}
}
