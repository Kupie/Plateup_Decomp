using System;
using System.Collections.Generic;

namespace Kitchen.NetworkSupport
{
	// Token: 0x02000022 RID: 34
	public class NestedNetworkLiveness : NetworkLiveness
	{
		// Token: 0x0600008B RID: 139 RVA: 0x00002D15 File Offset: 0x00000F15
		public void Add(ILiveness child)
		{
			this.Children.Add(child);
		}

		// Token: 0x0600008C RID: 140 RVA: 0x00002D24 File Offset: 0x00000F24
		public void Remove(ILiveness child)
		{
			this.Children.Remove(child);
		}

		// Token: 0x17000021 RID: 33
		// (get) Token: 0x0600008D RID: 141 RVA: 0x00002D34 File Offset: 0x00000F34
		public override bool IsLive
		{
			get
			{
				if (base.IsLive)
				{
					return true;
				}
				using (HashSet<ILiveness>.Enumerator enumerator = this.Children.GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						if (enumerator.Current.IsLive)
						{
							return true;
						}
					}
				}
				return false;
			}
		}

		// Token: 0x17000022 RID: 34
		// (get) Token: 0x0600008E RID: 142 RVA: 0x00002D98 File Offset: 0x00000F98
		public override bool IsGoodQuality
		{
			get
			{
				if (base.IsGoodQuality)
				{
					return true;
				}
				using (HashSet<ILiveness>.Enumerator enumerator = this.Children.GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						if (!enumerator.Current.IsGoodQuality)
						{
							return false;
						}
					}
				}
				return true;
			}
		}

		// Token: 0x04000063 RID: 99
		private HashSet<ILiveness> Children = new HashSet<ILiveness>();
	}
}
