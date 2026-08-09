using System;
using System.Runtime.CompilerServices;
using UnityEngine;
using XNode;

namespace Kitchen.Layouts.Modules
{
	// Token: 0x02000028 RID: 40
	[Node.NodeWidthAttribute(300)]
	public abstract class LayoutModule : Module<LayoutBlueprint>
	{
		// Token: 0x06000092 RID: 146
		public abstract void ActOn(LayoutBlueprint blueprint);

		// Token: 0x06000093 RID: 147 RVA: 0x00004870 File Offset: 0x00002A70
		protected override LayoutBlueprint Generate()
		{
			LayoutBlueprint layoutBlueprint;
			if (base.TryGetInput<LayoutBlueprint>("Input", out layoutBlueprint))
			{
				LayoutBlueprint layoutBlueprint2 = new LayoutBlueprint(layoutBlueprint);
				global::UnityEngine.Random.State state = global::UnityEngine.Random.state;
				if (this.FixSeed != 0)
				{
					global::UnityEngine.Random.InitState(this.FixSeed);
				}
				this.ActOn(layoutBlueprint2);
				if (this.FixSeed != 0)
				{
					global::UnityEngine.Random.state = state;
				}
				return layoutBlueprint2;
			}
			return null;
		}

		// Token: 0x06000094 RID: 148 RVA: 0x000048C4 File Offset: 0x00002AC4
		public override Texture2D GenerateTexture()
		{
			return null;
		}

		// Token: 0x06000096 RID: 150 RVA: 0x000048DC File Offset: 0x00002ADC
		[CompilerGenerated]
		internal static ValueTuple<int, int> <GenerateTexture>g__blueprint_to_texture|4_0(float x, float y, ref LayoutModule.<>c__DisplayClass4_0 A_2)
		{
			return new ValueTuple<int, int>(Mathf.RoundToInt(x * (float)(A_2.box_size + A_2.padding_size) + (float)A_2.padding_size), Mathf.RoundToInt(y * (float)(A_2.box_size + A_2.padding_size) + (float)A_2.padding_size));
		}

		// Token: 0x06000097 RID: 151 RVA: 0x00004928 File Offset: 0x00002B28
		[CompilerGenerated]
		internal static int <GenerateTexture>g__texture_to_index|4_1(int x, int y, ref LayoutModule.<>c__DisplayClass4_0 A_2)
		{
			return y * A_2.width + x;
		}

		// Token: 0x0400005B RID: 91
		[Node.InputAttribute(Node.ShowBackingValue.Unconnected, Node.ConnectionType.Override, Node.TypeConstraint.None, false)]
		public LayoutGraphConnection Input;

		// Token: 0x0400005C RID: 92
		public int FixSeed;
	}
}
