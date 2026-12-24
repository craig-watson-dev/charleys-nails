// Tests/CharleysNails.Web.Tests/Infrastructure/UnavailableSqlServer.cs

namespace CharleysNails.Web.Tests.Infrastructure
{
    using System;
    using System.Buffers.Binary;
    using System.Net;
    using System.Net.Sockets;
    using System.Text;
    using System.Threading.Tasks;

    /// <summary>
    /// A stand-in for SQL Server that refuses every login with a chosen error, as a paused Azure
    /// SQL database does with error 40613. It speaks just enough of the protocol for that.
    /// </summary>
    public sealed class UnavailableSqlServer : IDisposable
    {
        private const byte PreLoginPacket = 0x12;
        private const byte LoginPacket = 0x10;

        // Version 16 and "encryption not supported", so the login arrives in plain text.
        private static readonly byte[] PreLoginReply = Packet([0, 0, 16, 0, 6, 1, 0, 22, 0, 1, 4, 0, 23, 0, 1, 0xff, 16, 0, 0, 0, 0, 0, 2, 0]);

        private readonly TcpListener listener = new(IPAddress.Loopback, 0);
        private readonly byte[] loginReply;

        public UnavailableSqlServer(int errorNumber)
        {
            this.loginReply = LoginError(errorNumber);
            this.listener.Start();
            _ = this.AcceptAsync();
        }

        public string ConnectionString
            => $"Server=tcp:127.0.0.1,{((IPEndPoint)this.listener.LocalEndpoint).Port};Database=demo;User Id=test;Password=test;Encrypt=False";

        public void Dispose() => this.listener.Dispose();

        private static byte[] Packet(byte[] body)
        {
            byte[] packet = [4, 1, 0, 0, 0, 0, 1, 0, .. body];
            BinaryPrimitives.WriteUInt16BigEndian(packet.AsSpan(2), (ushort)packet.Length);
            return packet;
        }

        private static byte[] LoginError(int number)
        {
            const string Message = "Simulated login failure.";
            byte[] error =
            [
                .. BitConverter.GetBytes(number), 1, 17,
                .. BitConverter.GetBytes((ushort)Message.Length), .. Encoding.Unicode.GetBytes(Message),
                0, 0, 1, 0, 0, 0,
            ];
            byte[] done = [0xfd, 2, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0];
            return Packet([0xaa, .. BitConverter.GetBytes((ushort)error.Length), .. error, .. done]);
        }

        private async Task AcceptAsync()
        {
            try
            {
                while (true)
                {
                    _ = this.RefuseAsync(await this.listener.AcceptTcpClientAsync());
                }
            }
            catch (Exception exception) when (exception is SocketException or ObjectDisposedException or InvalidOperationException)
            {
                // Stopped.
            }
        }

        private async Task RefuseAsync(TcpClient client)
        {
            using (client)
            {
                var stream = client.GetStream();
                var buffer = new byte[8192];
                while (await stream.ReadAsync(buffer) > 0)
                {
                    if (buffer[0] == PreLoginPacket)
                    {
                        await stream.WriteAsync(PreLoginReply);
                    }
                    else if (buffer[0] == LoginPacket)
                    {
                        await stream.WriteAsync(this.loginReply);
                        return;
                    }
                }
            }
        }
    }
}
