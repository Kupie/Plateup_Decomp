using System;
using UnityEngine;

namespace Kitchen
{
	// Token: 0x02000508 RID: 1288
	[RequireComponent(typeof(MeshFilter))]
	public class VertexColour : MonoBehaviour
	{
		// Token: 0x06000F21 RID: 3873 RVA: 0x00040308 File Offset: 0x0003E508
		private void Start()
		{
			MeshFilter component = base.GetComponent<MeshFilter>();
			int vertexCount = component.mesh.vertexCount;
			Color32[] array = new Color32[vertexCount];
			for (int i = 0; i < vertexCount; i++)
			{
				array[i] = this.Color;
			}
			component.mesh.colors32 = array;
		}

		// Token: 0x04000CCF RID: 3279
		public Color32 Color;
	}
}
