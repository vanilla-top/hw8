using System;
using System.Collections.Generic;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;

Console.OutputEncoding = Encoding.UTF8;

UI.PrintSystem("UDP Чат");

int localPort  = UI.ReadInt("Ваш локальный порт (например, 5001): ");
int remotePort = UI.ReadInt("Порт собеседника (например, 5002): ");
string ipStr   = UI.ReadString("IP собеседника (Enter = 127.0.0.1): ", "127.0.0.1");

if (localPort == remotePort)
{
    UI.PrintError("Локальный и удалённый порты не должны совпадать.");
    return;
}

if (!IPAddress.TryParse(ipStr, out var remoteIp))
{
    UI.PrintError($"Некорректный IP-адрес: {ipStr}");
    return;
}

using var udpClient = new UdpClient(localPort);

const int SIO_UDP_CONNRESET = -1744830452;
try
{
    udpClient.Client.IOControl(
        SIO_UDP_CONNRESET,
        new byte[] { 0, 0, 0, 0 },
        null);
}
catch (SocketException) {}

var remoteEndPoint = new IPEndPoint(remoteIp, remotePort);
var history = new List<string>();

UI.PrintSystem($"Слушаю порт {localPort}, отправляю на {remoteEndPoint}");
UI.PrintInfo("Введите сообщение (/help — справка, /exit — выход):");

Task receiveTask = ReceiveLoopAsync(udpClient, history);


while (true)
{
    string? input = UI.ReadLine("> ");
    if (input is null) break;            

    input = input.Trim();
    if (input.Length == 0) continue;

    if (input == "/exit") break;

    if (input == "/help")
    {
        UI.PrintHelp();
        continue;
    }

    if (input == "/history")
    {
        lock (history)
        {
            if (history.Count == 0) UI.PrintInfo("История пуста.");
            else foreach (var line in history) UI.PrintInfo(line);
        }
        continue;
    }

    byte[] data = Encoding.UTF8.GetBytes(input);
    try
    {
        await udpClient.SendAsync(data, data.Length, remoteEndPoint);
        UI.PrintSent(input);
        lock (history)
            history.Add($"[{DateTime.Now:HH:mm:ss}] [Вы]: {input}");
    }
    catch (Exception ex)
    {
        UI.PrintError($"Ошибка отправки: {ex.Message}");
    }
}

UI.PrintSystem("Выход.");

await receiveTask;

static async Task ReceiveLoopAsync(UdpClient client, List<string> history)
{
    while (true)
    {
        try
        {
            var result  = await client.ReceiveAsync();
            string text = Encoding.UTF8.GetString(result.Buffer);

            string sender = result.RemoteEndPoint.ToString();

            UI.PrintIncoming(sender, text);
            lock (history)
                history.Add($"[{DateTime.Now:HH:mm:ss}] [{sender}]: {text}");
        }
        catch (ObjectDisposedException)
        {
            break;
        }
        catch (SocketException ex)
            when (ex.SocketErrorCode == SocketError.ConnectionReset)
        {
           
            UI.PrintWarning("Пакет не дошёл: порт собеседника закрыт (ICMP Port Unreachable).");
            continue;
        }
        catch (Exception ex)
        {
            UI.PrintError($"Ошибка приёма: {ex.Message}");
            break;
        }
    }
}