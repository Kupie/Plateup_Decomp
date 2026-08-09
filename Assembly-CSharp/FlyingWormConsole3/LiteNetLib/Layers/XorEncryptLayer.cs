using System;
using System.Net;
using System.Text;

namespace FlyingWormConsole3.LiteNetLib.Layers
{
	// Token: 0x0200005A RID: 90
	public class XorEncryptLayer : PacketLayerBase
	{
		// Token: 0x060002F9 RID: 761 RVA: 0x0000E14D File Offset: 0x0000C34D
		public XorEncryptLayer()
			: base(0)
		{
		}

		// Token: 0x060002FA RID: 762 RVA: 0x0000E156 File Offset: 0x0000C356
		public XorEncryptLayer(byte[] key)
			: this()
		{
			this.SetKey(key);
		}

		// Token: 0x060002FB RID: 763 RVA: 0x0000E165 File Offset: 0x0000C365
		public XorEncryptLayer(string key)
			: this()
		{
			this.SetKey(key);
		}

		// Token: 0x060002FC RID: 764 RVA: 0x0000E174 File Offset: 0x0000C374
		public void SetKey(string key)
		{
			this._byteKey = Encoding.UTF8.GetBytes(key);
		}

		// Token: 0x060002FD RID: 765 RVA: 0x0000E187 File Offset: 0x0000C387
		public void SetKey(byte[] key)
		{
			if (this._byteKey == null || this._byteKey.Length != key.Length)
			{
				this._byteKey = new byte[key.Length];
			}
			Buffer.BlockCopy(key, 0, this._byteKey, 0, key.Length);
		}

		// Token: 0x060002FE RID: 766 RVA: 0x0000E1C0 File Offset: 0x0000C3C0
		public override void ProcessInboundPacket(IPEndPoint endPoint, ref byte[] data, ref int offset, ref int length)
		{
			if (this._byteKey == null)
			{
				return;
			}
			int num = offset;
			int i = 0;
			while (i < length)
			{
				data[num] ^= this._byteKey[i % this._byteKey.Length];
				i++;
				num++;
			}
		}

		// Token: 0x060002FF RID: 767 RVA: 0x0000E208 File Offset: 0x0000C408
		public override void ProcessOutBoundPacket(IPEndPoint endPoint, ref byte[] data, ref int offset, ref int length)
		{
			if (this._byteKey == null)
			{
				return;
			}
			int num = offset;
			int i = 0;
			while (i < length)
			{
				data[num] ^= this._byteKey[i % this._byteKey.Length];
				i++;
				num++;
			}
		}

		// Token: 0x04000263 RID: 611
		private byte[] _byteKey;
	}
}
