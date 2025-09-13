using System;
using System.Net;
using System.Net.Sockets;
using System.Threading;

namespace LiteNetLib
{
	// Token: 0x02000025 RID: 37
	internal sealed class NetSocket
	{
		// Token: 0x1700001B RID: 27
		// (get) Token: 0x0600010F RID: 271 RVA: 0x00007B8B File Offset: 0x00005D8B
		// (set) Token: 0x06000110 RID: 272 RVA: 0x00007B93 File Offset: 0x00005D93
		public int LocalPort { get; private set; }

		// Token: 0x1700001C RID: 28
		// (get) Token: 0x06000111 RID: 273 RVA: 0x00007B9C File Offset: 0x00005D9C
		// (set) Token: 0x06000112 RID: 274 RVA: 0x00007BE4 File Offset: 0x00005DE4
		public short Ttl
		{
			get
			{
				bool flag = this._udpSocketv4.AddressFamily == AddressFamily.InterNetworkV6;
				short result;
				if (flag)
				{
					result = (short)this._udpSocketv4.GetSocketOption(SocketOptionLevel.IPv6, SocketOptionName.HopLimit);
				}
				else
				{
					result = this._udpSocketv4.Ttl;
				}
				return result;
			}
			set
			{
				bool flag = this._udpSocketv4.AddressFamily == AddressFamily.InterNetworkV6;
				if (flag)
				{
					this._udpSocketv4.SetSocketOption(SocketOptionLevel.IPv6, SocketOptionName.HopLimit, (int)value);
				}
				else
				{
					this._udpSocketv4.Ttl = value;
				}
			}
		}

		// Token: 0x06000114 RID: 276 RVA: 0x00007C41 File Offset: 0x00005E41
		public NetSocket(NetManager listener)
		{
			this._listener = listener;
		}

		// Token: 0x06000115 RID: 277 RVA: 0x00007C54 File Offset: 0x00005E54
		private bool IsActive()
		{
			return this.IsRunning;
		}

		// Token: 0x06000116 RID: 278 RVA: 0x00007C70 File Offset: 0x00005E70
		private bool ProcessError(SocketException ex, EndPoint bufferEndPoint)
		{
			SocketError socketErrorCode = ex.SocketErrorCode;
			SocketError socketError = socketErrorCode;
			if (socketError <= SocketError.NotSocket)
			{
				if (socketError == SocketError.Interrupted || socketError == SocketError.NotSocket)
				{
					return true;
				}
			}
			else if (socketError == SocketError.MessageSize || socketError == SocketError.ConnectionReset || socketError == SocketError.TimedOut)
			{
				NetDebug.Write(NetLogLevel.Trace, "[R]Ignored error: {0} - {1}", new object[]
				{
					(int)ex.SocketErrorCode,
					ex.ToString()
				});
				goto IL_B6;
			}
			NetDebug.WriteError("[R]Error code: {0} - {1}", new object[]
			{
				(int)ex.SocketErrorCode,
				ex.ToString()
			});
			this._listener.OnMessageReceived(null, ex.SocketErrorCode, (IPEndPoint)bufferEndPoint);
			IL_B6:
			return false;
		}

		// Token: 0x06000117 RID: 279 RVA: 0x00007D38 File Offset: 0x00005F38
		public void ManualReceive()
		{
			this.ManualReceive(this._udpSocketv4, this._bufferEndPointv4);
			bool flag = this._udpSocketv6 != null && this._udpSocketv6 != this._udpSocketv4;
			if (flag)
			{
				this.ManualReceive(this._udpSocketv6, this._bufferEndPointv6);
			}
		}

		// Token: 0x06000118 RID: 280 RVA: 0x00007D8C File Offset: 0x00005F8C
		private bool ManualReceive(Socket socket, EndPoint bufferEndPoint)
		{
			try
			{
				int available = socket.Available;
				bool flag = available == 0;
				if (flag)
				{
					return false;
				}
				while (available > 0)
				{
					NetPacket packet = this._listener.NetPacketPool.GetPacket(NetConstants.MaxPacketSize);
					packet.Size = socket.ReceiveFrom(packet.RawData, 0, NetConstants.MaxPacketSize, SocketFlags.None, ref bufferEndPoint);
					NetDebug.Write(NetLogLevel.Trace, "[R]Received data from {0}, result: {1}", new object[]
					{
						bufferEndPoint.ToString(),
						packet.Size
					});
					this._listener.OnMessageReceived(packet, SocketError.Success, (IPEndPoint)bufferEndPoint);
					available -= packet.Size;
				}
			}
			catch (SocketException ex)
			{
				return this.ProcessError(ex, bufferEndPoint);
			}
			catch (ObjectDisposedException)
			{
				return true;
			}
			return false;
		}

		// Token: 0x06000119 RID: 281 RVA: 0x00007E74 File Offset: 0x00006074
		private void ReceiveLogic(object state)
		{
			Socket socket = (Socket)state;
			EndPoint bufferEndPoint = new IPEndPoint((socket.AddressFamily == AddressFamily.InterNetwork) ? IPAddress.Any : IPAddress.IPv6Any, 0);
			while (this.IsActive())
			{
				NetPacket packet;
				try
				{
					bool flag = socket.Available == 0 && !socket.Poll(500000, SelectMode.SelectRead);
					if (flag)
					{
						continue;
					}
					packet = this._listener.NetPacketPool.GetPacket(NetConstants.MaxPacketSize);
					packet.Size = socket.ReceiveFrom(packet.RawData, 0, NetConstants.MaxPacketSize, SocketFlags.None, ref bufferEndPoint);
				}
				catch (SocketException ex)
				{
					bool flag2 = this.ProcessError(ex, bufferEndPoint);
					if (flag2)
					{
						break;
					}
					continue;
				}
				catch (ObjectDisposedException)
				{
					break;
				}
				NetDebug.Write(NetLogLevel.Trace, "[R]Received data from {0}, result: {1}", new object[]
				{
					bufferEndPoint.ToString(),
					packet.Size
				});
				this._listener.OnMessageReceived(packet, SocketError.Success, (IPEndPoint)bufferEndPoint);
			}
		}

		// Token: 0x0600011A RID: 282 RVA: 0x00007F88 File Offset: 0x00006188
		public bool Bind(IPAddress addressIPv4, IPAddress addressIPv6, int port, bool reuseAddress, IPv6Mode ipv6Mode, bool manualMode)
		{
			bool flag = this.IsActive();
			bool result;
			if (flag)
			{
				result = false;
			}
			else
			{
				bool dualMode = ipv6Mode == IPv6Mode.DualMode && NetSocket.IPv6Support;
				this._udpSocketv4 = new Socket(dualMode ? AddressFamily.InterNetworkV6 : AddressFamily.InterNetwork, SocketType.Dgram, ProtocolType.Udp);
				bool flag2 = !this.BindSocket(this._udpSocketv4, new IPEndPoint(dualMode ? addressIPv6 : addressIPv4, port), reuseAddress, ipv6Mode);
				if (flag2)
				{
					result = false;
				}
				else
				{
					this.LocalPort = ((IPEndPoint)this._udpSocketv4.LocalEndPoint).Port;
					bool flag3 = dualMode;
					if (flag3)
					{
						this._udpSocketv6 = this._udpSocketv4;
					}
					this.IsRunning = true;
					bool flag4 = !manualMode;
					if (flag4)
					{
						this._threadv4 = new Thread(new ParameterizedThreadStart(this.ReceiveLogic))
						{
							Name = "SocketThreadv4(" + this.LocalPort.ToString() + ")",
							IsBackground = true
						};
						this._threadv4.Start(this._udpSocketv4);
					}
					else
					{
						this._bufferEndPointv4 = new IPEndPoint(IPAddress.Any, 0);
					}
					bool flag5 = !NetSocket.IPv6Support || ipv6Mode != IPv6Mode.SeparateSocket;
					if (flag5)
					{
						result = true;
					}
					else
					{
						this._udpSocketv6 = new Socket(AddressFamily.InterNetworkV6, SocketType.Dgram, ProtocolType.Udp);
						bool flag6 = this.BindSocket(this._udpSocketv6, new IPEndPoint(addressIPv6, this.LocalPort), reuseAddress, ipv6Mode);
						if (flag6)
						{
							if (manualMode)
							{
								this._bufferEndPointv6 = new IPEndPoint(IPAddress.IPv6Any, 0);
							}
							else
							{
								this._threadv6 = new Thread(new ParameterizedThreadStart(this.ReceiveLogic))
								{
									Name = "SocketThreadv6(" + this.LocalPort.ToString() + ")",
									IsBackground = true
								};
								this._threadv6.Start(this._udpSocketv6);
							}
						}
						result = true;
					}
				}
			}
			return result;
		}

		// Token: 0x0600011B RID: 283 RVA: 0x00008174 File Offset: 0x00006374
		private bool BindSocket(Socket socket, IPEndPoint ep, bool reuseAddress, IPv6Mode ipv6Mode)
		{
			socket.ReceiveTimeout = 500;
			socket.SendTimeout = 500;
			socket.ReceiveBufferSize = 1048576;
			socket.SendBufferSize = 1048576;
			try
			{
				socket.IOControl(-1744830452, new byte[1], null);
			}
			catch
			{
			}
			try
			{
				socket.ExclusiveAddressUse = !reuseAddress;
				socket.SetSocketOption(SocketOptionLevel.Socket, SocketOptionName.ReuseAddress, reuseAddress);
			}
			catch
			{
			}
			bool flag = socket.AddressFamily == AddressFamily.InterNetwork;
			if (flag)
			{
				this.Ttl = 255;
				try
				{
					socket.DontFragment = true;
				}
				catch (SocketException e)
				{
					NetDebug.WriteError("[B]DontFragment error: {0}", new object[]
					{
						e.SocketErrorCode
					});
				}
				try
				{
					socket.EnableBroadcast = true;
				}
				catch (SocketException e2)
				{
					NetDebug.WriteError("[B]Broadcast error: {0}", new object[]
					{
						e2.SocketErrorCode
					});
				}
			}
			else
			{
				bool flag2 = ipv6Mode == IPv6Mode.DualMode;
				if (flag2)
				{
					try
					{
						socket.SetSocketOption(SocketOptionLevel.IPv6, SocketOptionName.IPv6Only, false);
					}
					catch (Exception e3)
					{
						NetDebug.WriteError("[B]Bind exception (dualmode setting): {0}", new object[]
						{
							e3.ToString()
						});
					}
				}
			}
			try
			{
				socket.Bind(ep);
				NetDebug.Write(NetLogLevel.Trace, "[B]Successfully binded to port: {0}", new object[]
				{
					((IPEndPoint)socket.LocalEndPoint).Port
				});
				bool flag3 = socket.AddressFamily == AddressFamily.InterNetworkV6;
				if (flag3)
				{
					try
					{
						socket.SetSocketOption(SocketOptionLevel.IPv6, SocketOptionName.AddMembership, new IPv6MulticastOption(NetSocket.MulticastAddressV6));
					}
					catch (Exception)
					{
					}
				}
			}
			catch (SocketException bindException)
			{
				SocketError socketErrorCode = bindException.SocketErrorCode;
				SocketError socketError = socketErrorCode;
				if (socketError != SocketError.AddressFamilyNotSupported)
				{
					if (socketError == SocketError.AddressAlreadyInUse)
					{
						bool flag4 = socket.AddressFamily == AddressFamily.InterNetworkV6 && ipv6Mode != IPv6Mode.DualMode;
						if (flag4)
						{
							try
							{
								socket.SetSocketOption(SocketOptionLevel.IPv6, SocketOptionName.IPv6Only, true);
								socket.Bind(ep);
							}
							catch (SocketException)
							{
								return false;
							}
							return true;
						}
					}
					NetDebug.WriteError("[B]Bind exception: {0}, errorCode: {1}", new object[]
					{
						bindException.ToString(),
						bindException.SocketErrorCode
					});
					return false;
				}
				return true;
			}
			return true;
		}

		// Token: 0x0600011C RID: 284 RVA: 0x00008420 File Offset: 0x00006620
		public bool SendBroadcast(byte[] data, int offset, int size, int port)
		{
			bool flag = !this.IsActive();
			bool result;
			if (flag)
			{
				result = false;
			}
			else
			{
				bool broadcastSuccess = false;
				bool multicastSuccess = false;
				try
				{
					broadcastSuccess = (this._udpSocketv4.SendTo(data, offset, size, SocketFlags.None, new IPEndPoint(IPAddress.Broadcast, port)) > 0);
					bool flag2 = this._udpSocketv6 != null;
					if (flag2)
					{
						multicastSuccess = (this._udpSocketv6.SendTo(data, offset, size, SocketFlags.None, new IPEndPoint(NetSocket.MulticastAddressV6, port)) > 0);
					}
				}
				catch (Exception ex)
				{
					string str = "[S][MCAST]";
					Exception ex2 = ex;
					NetDebug.WriteError(str + ((ex2 != null) ? ex2.ToString() : null), new object[0]);
					return broadcastSuccess;
				}
				result = (broadcastSuccess || multicastSuccess);
			}
			return result;
		}

		// Token: 0x0600011D RID: 285 RVA: 0x000084DC File Offset: 0x000066DC
		public int SendTo(byte[] data, int offset, int size, IPEndPoint remoteEndPoint, ref SocketError errorCode)
		{
			bool flag = !this.IsActive();
			int result2;
			if (flag)
			{
				result2 = 0;
			}
			else
			{
				try
				{
					Socket socket = this._udpSocketv4;
					bool flag2 = remoteEndPoint.AddressFamily == AddressFamily.InterNetworkV6 && NetSocket.IPv6Support;
					if (flag2)
					{
						socket = this._udpSocketv6;
					}
					int result = socket.SendTo(data, offset, size, SocketFlags.None, remoteEndPoint);
					NetDebug.Write(NetLogLevel.Trace, "[S]Send packet to {0}, result: {1}", new object[]
					{
						remoteEndPoint,
						result
					});
					result2 = result;
				}
				catch (SocketException ex)
				{
					SocketError socketErrorCode = ex.SocketErrorCode;
					SocketError socketError = socketErrorCode;
					if (socketError != SocketError.Interrupted)
					{
						if (socketError != SocketError.MessageSize)
						{
							if (socketError == SocketError.NoBufferSpaceAvailable)
							{
								goto IL_A3;
							}
							string str = "[S]";
							SocketException ex3 = ex;
							NetDebug.WriteError(str + ((ex3 != null) ? ex3.ToString() : null), new object[0]);
						}
						errorCode = ex.SocketErrorCode;
						return -1;
					}
					IL_A3:
					result2 = 0;
				}
				catch (Exception ex2)
				{
					string str2 = "[S]";
					Exception ex4 = ex2;
					NetDebug.WriteError(str2 + ((ex4 != null) ? ex4.ToString() : null), new object[0]);
					result2 = -1;
				}
			}
			return result2;
		}

		// Token: 0x0600011E RID: 286 RVA: 0x00008610 File Offset: 0x00006810
		public void Close(bool suspend)
		{
			bool flag = !suspend;
			if (flag)
			{
				this.IsRunning = false;
			}
			bool flag2 = this._udpSocketv4 == this._udpSocketv6;
			if (flag2)
			{
				this._udpSocketv6 = null;
			}
			bool flag3 = this._udpSocketv4 != null;
			if (flag3)
			{
				this._udpSocketv4.Close();
			}
			bool flag4 = this._udpSocketv6 != null;
			if (flag4)
			{
				this._udpSocketv6.Close();
			}
			this._udpSocketv4 = null;
			this._udpSocketv6 = null;
			bool flag5 = this._threadv4 != null && this._threadv4 != Thread.CurrentThread;
			if (flag5)
			{
				this._threadv4.Join();
			}
			bool flag6 = this._threadv6 != null && this._threadv6 != Thread.CurrentThread;
			if (flag6)
			{
				this._threadv6.Join();
			}
			this._threadv4 = null;
			this._threadv6 = null;
		}

		// Token: 0x04000100 RID: 256
		public const int ReceivePollingTime = 500000;

		// Token: 0x04000101 RID: 257
		private Socket _udpSocketv4;

		// Token: 0x04000102 RID: 258
		private Socket _udpSocketv6;

		// Token: 0x04000103 RID: 259
		private Thread _threadv4;

		// Token: 0x04000104 RID: 260
		private Thread _threadv6;

		// Token: 0x04000105 RID: 261
		private IPEndPoint _bufferEndPointv4;

		// Token: 0x04000106 RID: 262
		private IPEndPoint _bufferEndPointv6;

		// Token: 0x04000107 RID: 263
		private readonly NetManager _listener;

		// Token: 0x04000108 RID: 264
		private const int SioUdpConnreset = -1744830452;

		// Token: 0x04000109 RID: 265
		private static readonly IPAddress MulticastAddressV6 = IPAddress.Parse("ff02::1");

		// Token: 0x0400010A RID: 266
		internal static readonly bool IPv6Support = Socket.OSSupportsIPv6;

		// Token: 0x0400010C RID: 268
		public volatile bool IsRunning;
	}
}
