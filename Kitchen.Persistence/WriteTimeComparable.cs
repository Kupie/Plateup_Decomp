using System;
using Platforms;

namespace Kitchen
{
	// Token: 0x02000012 RID: 18
	internal struct WriteTimeComparable : IComparable<WriteTimeComparable>
	{
		// Token: 0x06000033 RID: 51 RVA: 0x00002ED0 File Offset: 0x000010D0
		public int CompareTo(WriteTimeComparable other)
		{
			if (this.Comparable != null && other.Comparable == null)
			{
				return 1;
			}
			if (this.Comparable == null && other.Comparable != null)
			{
				return -1;
			}
			if (this.Comparable != null && other.Comparable != null)
			{
				int num = this.Comparable.CompareTo(other.Comparable);
				if (num != 0)
				{
					return num;
				}
			}
			int num2 = this.FileInfo.LastWriteTime.CompareTo(other.FileInfo.LastWriteTime);
			if (num2 != 0)
			{
				return num2;
			}
			return string.Compare(this.FileInfo.FileName, other.FileInfo.FileName, StringComparison.Ordinal);
		}

		// Token: 0x04000027 RID: 39
		public FileReference FileInfo;

		// Token: 0x04000028 RID: 40
		public IComparable Comparable;
	}
}
