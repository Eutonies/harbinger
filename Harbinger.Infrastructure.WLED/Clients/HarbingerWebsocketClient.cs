using System;
using System.Collections.Generic;
using System.Net.WebSockets;
using System.Text;

using Harbinger.Domain.Util;
using Harbinger.Infrastructure.WLED.Configuration;

using Microsoft.AspNetCore.SignalR.Client;
using Microsoft.Extensions.DependencyInjection;

namespace Harbinger.Infrastructure.WLED.Clients;

public class HarbingerWebsocketClient
{
    private CancellationTokenSource _connectionCancellation = new CancellationTokenSource();
    private readonly HarbingerWLEDConfiguration _config;
    public HarbingerWebsocketClient(HarbingerWLEDConfiguration config)
    {
        _config = config;
    }

    public async Task Init()
    {
        using var ws = new ClientWebSocket();
        _connectionCancellation = new CancellationTokenSource();
        try
        {
            Console.WriteLine($"Attempting connect to: {_config.WebSocketUrl}");
            await ws.ConnectAsync(new Uri(_config.WebSocketUrl), _connectionCancellation.Token);
            Console.WriteLine($"Connected to: {_config.WebSocketUrl}");
        }
        catch(Exception ex)
        {
            Console.WriteLine(ex);
        }
        while (!_connectionCancellation.Token.IsCancellationRequested)
        {
            try
            {
                var memory = new Memory<byte>();
                var message = await ws.ReceiveAsync(memory, _connectionCancellation.Token);
                if (message.MessageType == WebSocketMessageType.Text)
                {
                    var memoryBytes = memory.ToArray();
                    var text = Encoding.UTF8.GetString(memoryBytes);
                    Console.WriteLine($"Received text: {text}");
                }
                else if (message.MessageType == WebSocketMessageType.Close)
                    Console.WriteLine("Recieved CLOSE");
                else
                {
                    Console.WriteLine($"Received {message.Count} bytes as binary message");
                }

            }
            catch(Exception ex)
            {
                Console.WriteLine(ex);
            }
        }
    }



}
