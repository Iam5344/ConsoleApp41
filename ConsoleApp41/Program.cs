using System;
using System.IO;
using System.Net;
using System.Text;
using System.Text.Json;

namespace LocalHttpServer
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;

            HttpListener server = new HttpListener();
            server.Prefixes.Add("http://localhost:8080/");

            try
            {
                server.Start();
                Console.WriteLine("HTTP-сервер запущено на http://localhost:8080/");
                Console.WriteLine("Натисніть Ctrl+C для зупинки сервера.\n");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Помилка запуску сервера: {ex.Message}");
                return;
            }

            while (server.IsListening)
            {
                try
                {
                    HttpListenerContext context = server.GetContext();
                    HttpListenerRequest request = context.Request;
                    HttpListenerResponse response = context.Response;

                    string path = request.Url?.AbsolutePath.ToLower() ?? "/";
                    string responseString = "";
                    string contentType = "text/html; charset=utf-8";

                    switch (path)
                    {
                        case "/":
                            responseString = @"
                                <html>
                                <head><title>Головна</title></head>
                                <body style='font-family: Arial; margin: 40px;'>
                                    <p>Оберіть сторінку для переходу:</p>
                                    <ul>
                                        <li><a href='/autobiography'>Моя автобіографія</a></li>
                                        <li><a href='/fav_countries'>Улюблені країни</a></li>
                                        <li><a href='/pc_data'>Характеристики ПК (JSON)</a></li>
                                    </ul>
                                </body>
                                </html>";
                            break;

                        case "/autobiography":
                            responseString = @"
                                <html>
                                <head><title>Автобіографія</title></head>
                                <body style='font-family: Arial; margin: 40px;'>
                                    <h1>Моя автобіографія</h1>
                                    <p>Мене звати Гліб. Навчаюся в 9-му класі., займаюсь кібербезпекою.</p>
                                    <br><a href='/'>На головну</a>
                                </body>
                                </html>";
                            break;

                        case "/fav_countries":
                            responseString = @"
                                <html>
                                <head><title>Улюблені країни</title></head>
                                <body style='font-family: Arial; margin: 40px;'>
                                    <h1>Мої улюблені країни</h1>
                                    <ol>
                                        <li>Україна</li>
                                        <li>Японія</li>
                                        <li>Велика Британія</li>
                                        <li>Німеччина</li>
                                    </ol>
                                    <br><a href='/'>На головну</a>
                                </body>
                                </html>";
                            break;

                        case "/pc_data":
                            contentType = "application/json; charset=utf-8";

                            var pcInfo = new
                            {
                                OS = Environment.OSVersion.ToString(),
                                MachineName = Environment.MachineName,
                                ProcessorCount = Environment.ProcessorCount,
                                Is64BitOS = Environment.Is64BitOperatingSystem,
                                DotNetVersion = Environment.Version.ToString()
                            };

                            responseString = JsonSerializer.Serialize(pcInfo, new JsonSerializerOptions { WriteIndented = true });
                            break;

                        default:
                            response.StatusCode = (int)HttpStatusCode.NotFound;
                            responseString = "<h1>Сторінку не знайдено</h1><a href='/'>На головну</a>";
                            break;
                    }

                    byte[] buffer = Encoding.UTF8.GetBytes(responseString);
                    response.ContentLength64 = buffer.Length;
                    response.ContentType = contentType;

                    using (Stream output = response.OutputStream)
                    {
                        output.Write(buffer, 0, buffer.Length);
                    }

                    Console.WriteLine($"[{DateTime.Now.ToLongTimeString()}] Запит: {request.HttpMethod} {request.Url?.AbsolutePath} -> {response.StatusCode}");
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Помилка обробки запиту: {ex.Message}");
                }
            }
        }
    }
}