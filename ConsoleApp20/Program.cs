using System;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;

class Program
{
    static async Task Main()
    {
        Console.WriteLine("Choose mode:");
        Console.WriteLine("1 - Run Server");
        Console.WriteLine("2 - Run Client");
        Console.Write("Enter choice: ");
        string choice = Console.ReadLine();

        if (choice == "1")
            await RunServerAsync();
        else if (choice == "2")
            await RunClientAsync();
        else
            Console.WriteLine("Invalid choice.");
    }

    
    static async Task RunServerAsync()
    {
        Console.Write("Enter port for the server: ");
        int port = int.Parse(Console.ReadLine());

        TcpListener listener = new TcpListener(IPAddress.Any, port);
        listener.Start();
        Console.WriteLine($"Server started on port {port}. Waiting for clients...");

        while (true)
        {
            TcpClient client = await listener.AcceptTcpClientAsync();
            Console.WriteLine("Client connected!");
            _ = HandleClientAsync(client);
        }
    }

    static async Task HandleClientAsync(TcpClient client)
    {
        using NetworkStream stream = client.GetStream();
        byte[] buffer = new byte[1024];

        int bytesRead = await stream.ReadAsync(buffer, 0, buffer.Length);
        string request = Encoding.UTF8.GetString(buffer, 0, bytesRead).Trim().ToLower();

        string response = request switch
        {
            "time" => DateTime.Now.ToString("HH:mm:ss"),
            "date" => DateTime.Now.ToString("yyyy-MM-dd"),
            _ => "Invalid request"
        };

        byte[] responseData = Encoding.UTF8.GetBytes(response);
        await stream.WriteAsync(responseData, 0, responseData.Length);
        Console.WriteLine($"Sent to client: {response}");

        client.Close();
        Console.WriteLine("Connection closed.");
    }

    
    static async Task RunClientAsync()
    {
        Console.Write("Enter server IP: ");
        string ip = Console.ReadLine();

        Console.Write("Enter server port: ");
        int port = int.Parse(Console.ReadLine());

        using TcpClient client = new TcpClient();
        try
        {
            await client.ConnectAsync(ip, port);
            Console.WriteLine("Connected to server!");
        }
        catch (Exception ex)
        {
            Console.WriteLine("Connection error: " + ex.Message);
            return;
        }

        Console.Write("What do you want to request? (time/date): ");
        string request = Console.ReadLine().Trim().ToLower();

        using NetworkStream stream = client.GetStream();
        byte[] data = Encoding.UTF8.GetBytes(request);
        await stream.WriteAsync(data, 0, data.Length);

        byte[] buffer = new byte[1024];
        int bytesRead = await stream.ReadAsync(buffer, 0, buffer.Length);
        string response = Encoding.UTF8.GetString(buffer, 0, bytesRead);

        Console.WriteLine($"Server response: {response}");
    }
}
