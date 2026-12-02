// DNA-AND · game · playing together: our own link over UDP (the creator: "Join code, up to 8 players, our own reliable messaging over
// UDP"), one player's computer hosting. Started from the command line: --host (shows the join code) or --join CODE. Each player is
// numbered (the host 1, joiners 2-8); every frame each sends where its mouse is (unreliable: a lost one is replaced by the next), and
// the others' cursors are drawn with their number and colour (TODO "Seeing each other's cursors"). Reliable messages are numbered,
// acknowledged and sent again until answered. Commands between the worlds (one shared world in step) are the next part.
using System;
using System.Collections.Generic;
using System.Net;
using System.Net.Sockets;
using DnaAnd.Render;
using DnaAnd.Platform;

namespace DnaAnd.Shell
{
    internal sealed class NetLink
    {
        public const int Port = 47821, MaxPlayers = 8;
        private UdpClient _udp; public bool Hosting; public int Me = 1; public string Status = "";
        private readonly Dictionary<int, IPEndPoint> _peers = new Dictionary<int, IPEndPoint>();          // player number -> where it is
        private IPEndPoint _host;
        public readonly Dictionary<int, float[]> Cursors = new Dictionary<int, float[]>();               // player number -> x, y
        // reliable: each message its own number, kept until its answer comes back, sent again every half second
        private uint _nextSeq = 1; private readonly Dictionary<uint, Tuple<byte[], IPEndPoint, DateTime>> _unacked = new Dictionary<uint, Tuple<byte[], IPEndPoint, DateTime>>();
        public event Action<int, byte[]> Received;

        /// <summary>The join code for this computer: its address and the port, as 12 hex letters.</summary>
        public static string CodeFor(IPAddress a) { var b = a.GetAddressBytes(); return BitConverter.ToString(b).Replace("-", "") + Port.ToString("X4"); }
        private static IPEndPoint FromCode(string code)
        {
            code = code.Trim().Replace("-", ""); if (code.Length != 12) return null;
            var b = new byte[4]; for (int i = 0; i < 4; i++) b[i] = Convert.ToByte(code.Substring(i * 2, 2), 16);
            return new IPEndPoint(new IPAddress(b), Convert.ToInt32(code.Substring(8, 4), 16));
        }

        public void Host()
        {
            _udp = new UdpClient(Port); Hosting = true; Me = 1; IPAddress mine = IPAddress.Loopback;
            foreach (var a in Dns.GetHostAddresses(Dns.GetHostName())) if (a.AddressFamily == AddressFamily.InterNetwork) { mine = a; break; }
            Status = "Hosting: join code " + CodeFor(mine) + " (players join with --join " + CodeFor(mine) + ")";
        }
        public void Join(string code)
        {
            _host = FromCode(code); if (_host == null) { Status = "That join code is not one of ours"; return; }
            _udp = new UdpClient(0); Hosting = false; Me = 0; Send(_host, 1, new byte[0], true); Status = "Joining " + code + "...";
        }

        // a packet: kind (1 hello, 2 welcome, 3 cursor, 4 ack, 5 message), player, sequence (0 when unreliable), then its data
        private void Send(IPEndPoint to, byte kind, byte[] data, bool reliable)
        {
            if (_udp == null || to == null) return; uint seq = reliable ? _nextSeq++ : 0; var p = new byte[6 + data.Length];
            p[0] = kind; p[1] = (byte)Me; BitConverter.GetBytes(seq).CopyTo(p, 2); data.CopyTo(p, 6);
            try { _udp.Send(p, p.Length, to); } catch { }
            if (reliable) _unacked[seq] = Tuple.Create(p, to, DateTime.UtcNow);
        }
        /// <summary>Sends a message to every other player (the host to all, a joiner through the host), reliably.</summary>
        public void SendAll(byte[] data) { if (Hosting) foreach (var kv in _peers) Send(kv.Value, 5, data, true); else Send(_host, 5, data, true); }

        public void Cursor(float x, float y)
        {
            if (_udp == null || Me == 0) return; var d = new byte[8]; BitConverter.GetBytes(x).CopyTo(d, 0); BitConverter.GetBytes(y).CopyTo(d, 4);
            if (Hosting) foreach (var kv in _peers) Send(kv.Value, 3, d, false); else Send(_host, 3, d, false);
        }

        /// <summary>Reads what has come in and sends again what is still unanswered; called every frame.</summary>
        public void Poll()
        {
            if (_udp == null) return;
            try
            {
                while (_udp.Available > 0)
                {
                    var from = new IPEndPoint(IPAddress.Any, 0); var p = _udp.Receive(ref from); if (p.Length < 6) continue;
                    byte kind = p[0]; int who = p[1]; uint seq = BitConverter.ToUInt32(p, 2); var data = new byte[p.Length - 6]; Array.Copy(p, 6, data, 0, data.Length);
                    if (seq != 0 && kind != 4) { var ack = new byte[6]; ack[0] = 4; ack[1] = (byte)Me; BitConverter.GetBytes(seq).CopyTo(ack, 2); try { _udp.Send(ack, 6, from); } catch { } }
                    switch (kind)
                    {
                        case 1:   // hello: the host numbers a new player (2-8) and welcomes it
                            if (!Hosting) break; int n = 0; foreach (var kv in _peers) if (kv.Value.Equals(from)) n = kv.Key;
                            if (n == 0) for (int k = 2; k <= MaxPlayers; k++) if (!_peers.ContainsKey(k)) { n = k; _peers[k] = from; break; }
                            if (n > 0) { Send(from, 2, new[] { (byte)n }, true); Status = "Hosting: " + (_peers.Count + 1) + " players"; }
                            break;
                        case 2: if (!Hosting && data.Length > 0) { Me = data[0]; Status = "Playing together as player " + Me; } break;
                        case 3:   // a cursor: kept, and the host passes it on to the rest
                            if (data.Length >= 8) Cursors[who] = new[] { BitConverter.ToSingle(data, 0), BitConverter.ToSingle(data, 4) };
                            if (Hosting) foreach (var kv in _peers) if (kv.Key != who) try { _udp.Send(p, p.Length, kv.Value); } catch { }
                            break;
                        case 4: _unacked.Remove(seq); break;
                        case 5: if (Received != null) Received(who, data); if (Hosting) foreach (var kv in _peers) if (kv.Key != who) Send(kv.Value, 5, data, true); break;
                    }
                }
            }
            catch { }
            var now = DateTime.UtcNow;   // (the network's own resend, not a game clock: LAW 17 is about play)
            foreach (var kv in new List<KeyValuePair<uint, Tuple<byte[], IPEndPoint, DateTime>>>(_unacked))
                if ((now - kv.Value.Item3).TotalSeconds > 0.5) { try { _udp.Send(kv.Value.Item1, kv.Value.Item1.Length, kv.Value.Item2); } catch { } _unacked[kv.Key] = Tuple.Create(kv.Value.Item1, kv.Value.Item2, now); }
        }
    }

    /// <summary>The other players' cursors, each a ring and its number in that player's colour.</summary>
    internal sealed class GodCursors : Widget
    {
        public Func<Dictionary<int, float[]>> Cursors; public Func<int> Me;
        protected override void Measure(Ui2D ui) { Width = Height = 1; }
        protected override void Draw(Ui2D ui, float alpha)
        {
            var c = Cursors != null ? Cursors() : null; if (c == null) return; float sc = GodLook.S;
            foreach (var kv in c)
            {
                if (Me != null && kv.Key == Me()) continue; float h = kv.Key * 0.137f % 1f;
                float r = 0.5f + 0.5f * (float)Math.Cos(6.283 * h), g = 0.5f + 0.5f * (float)Math.Cos(6.283 * (h - 0.33)), b = 0.5f + 0.5f * (float)Math.Cos(6.283 * (h - 0.67));
                ui.Ring(kv.Value[0], kv.Value[1], 9 * sc, 2 * sc, r, g, b, 0.9f * alpha); ui.Text(kv.Value[0] + 12 * sc, kv.Value[1] - 8 * sc, "P" + kv.Key, 13 * sc, r, g, b, alpha);
            }
        }
    }

    internal sealed partial class UniverseView
    {
        private NetLink _net; private int _netMx, _netMy; private long _netSeq;
        /// <summary>Adds a command this player made and shares it with the other players when playing together.</summary>
        private void AddShared(DnaAnd.Core.Command c) { World.Commands.Add(c); if (DnaAnd.Game.GameState.Shared != null) DnaAnd.Game.GameState.Shared(c); }
        // the clipboard as text (Windows' own calls), for a join code copied from the host
        [System.Runtime.InteropServices.DllImport("user32.dll")] private static extern bool OpenClipboard(IntPtr owner);
        [System.Runtime.InteropServices.DllImport("user32.dll")] private static extern bool CloseClipboard();
        [System.Runtime.InteropServices.DllImport("user32.dll")] private static extern IntPtr GetClipboardData(uint format);
        [System.Runtime.InteropServices.DllImport("user32.dll")] private static extern bool EmptyClipboard();
        [System.Runtime.InteropServices.DllImport("user32.dll")] private static extern IntPtr SetClipboardData(uint format, IntPtr mem);
        [System.Runtime.InteropServices.DllImport("kernel32.dll")] private static extern IntPtr GlobalLock(IntPtr mem);
        [System.Runtime.InteropServices.DllImport("kernel32.dll")] private static extern bool GlobalUnlock(IntPtr mem);
        private static string ClipText()
        {
            if (!OpenClipboard(IntPtr.Zero)) return null;
            try { var hd = GetClipboardData(13); if (hd == IntPtr.Zero) return null; var p = GlobalLock(hd); try { return System.Runtime.InteropServices.Marshal.PtrToStringUni(p); } finally { GlobalUnlock(hd); } }
            finally { CloseClipboard(); }
        }
        private static void ClipSet(string t)
        {
            if (!OpenClipboard(IntPtr.Zero)) return;
            try { EmptyClipboard(); var mem = System.Runtime.InteropServices.Marshal.StringToHGlobalUni(t); SetClipboardData(13, mem); } finally { CloseClipboard(); }
        }
        /// <summary>Hosting or joining from the menu: hosting copies the join code to the clipboard to send to friends; joining reads the code
        /// a friend sent from the clipboard.</summary>
        internal string NetHost() { if (_net != null) return _net.Status; StartNet(true, null); var m = System.Text.RegularExpressions.Regex.Match(_net.Status, "[0-9A-F]{12}"); if (m.Success) ClipSet(m.Value); return _net.Status + (m.Success ? " (copied: paste it to your friends)" : ""); }
        internal string NetJoin() { if (_net != null) return _net.Status; string c = ClipText(); if (c == null || !System.Text.RegularExpressions.Regex.IsMatch(c.Trim(), "^[0-9A-Fa-f]{12}$")) return "Copy a friend's 12-letter join code first, then choose Join"; StartNet(false, c.Trim()); return _net.Status; }
        private void AddNet()
        {
            var av = Environment.GetCommandLineArgs(); int h = Array.IndexOf(av, "--host"), j = Array.IndexOf(av, "--join");
            if (h >= 0) StartNet(true, null); else if (j >= 0 && j + 1 < av.Length) StartNet(false, av[j + 1]);
        }
        private void StartNet(bool host, string code)
        {
            _net = new NetLink(); try { if (host) _net.Host(); else _net.Join(code); } catch (Exception e) { _net.Status = "Could not start: " + e.Message; }
            LastCast = _net.Status;
            // the players' commands carried between the worlds: each command this player makes (miracles, sparks, harvests, machine powers)
            // goes to the others, and theirs come in to be done here, marked as theirs (each world the same seed, so the worlds stay alike)
            DnaAnd.Game.GameState.Shared = c => { var ms = new System.IO.MemoryStream(); using (var w = new System.IO.BinaryWriter(ms)) c.Write(w); _net.SendAll(ms.ToArray()); };
            _net.Received += (who, data) =>
            {
                try
                {
                    DnaAnd.Core.Command c; using (var r = new System.IO.BinaryReader(new System.IO.MemoryStream(data))) c = DnaAnd.Core.Command.Read(r);
                    if (!World.Commands.Knows(c.Kind)) return;
                    c.Tick = World.Tick; c.AppliedAt = long.MinValue; c.Player = who; c.Seq = (1L << 44) + (++_netSeq); World.Commands.Add(c);
                }
                catch { }
            };
            Ui.Add(new GodCursors { Cursors = () => _net.Cursors, Me = () => _net.Me });
            Ui.Add(new GodTicker { Tick = () => { _net.Poll(); _net.Cursor(_netMx, _netMy); } });
        }
    }
}
