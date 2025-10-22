using System;
using MathLibrary;
using HtmlAgilityPack;
using Newtonsoft.Json;
namespace Firsovahw9
{
    internal class Program
    {
        public delegate void Logger(string message);
        public static void LogToConsole(string message)
        {
            Console.WriteLine($"[CONSOLE] {DateTime.Now:HH:mm:ss}: {message}");
        }

        public static void PrintLength(string? input)
        {
           
            if (input != null)
            {
              
                Console.WriteLine($"Длина строки: {input.Length}");
            }
            else
            {
            
                Console.WriteLine("Строка отсутствует (null)");
            }
        }
            static void Main(string[] args){
            //1
            //MathTools math = new MathTools();
            //int sum = math.Add(5, 3);
            //Console.WriteLine($"5 + 3 = {sum}");
            //int product = math.Multiply(4, 7);
            //Console.WriteLine($"4 * 7 = {product}");
            //Console.WriteLine($"10 + 15 = {math.Add(10, 15)}");
            //Console.WriteLine($"6 * 8 = {math.Multiply(6, 8)}");
            //Console.WriteLine("\nВведите два числа:");
            //Console.Write("Первое число: ");
            //int num1 = int.Parse(Console.ReadLine());
            //Console.Write("Второе число: ");
            //int num2 = int.Parse(Console.ReadLine());
            //Console.WriteLine($"Результат сложения: {math.Add(num1, num2)}");
            //Console.WriteLine($"Результат умножения: {math.Multiply(num1, num2)}");

            //2
            //string url = "https://example.com/";

            //try
            //{
            //    Console.WriteLine($"Загружаем страницу: {url}");
            //    HtmlWeb web = new HtmlWeb();
            //    HtmlDocument doc = web.Load(url);
            //    HtmlNode titleNode = doc.DocumentNode.SelectSingleNode("//title");
            //    if (titleNode != null)
            //    {
            //        string title = titleNode.InnerText.Trim();
            //        Console.WriteLine($"Заголовок страницы: {title}");
            //    }
            //    else
            //    {
            //        Console.WriteLine("Заголовок не найден на странице");
            //    }
            //}
            //catch (Exception ex)
            //{
            //    Console.WriteLine($"Произошла ошибка: {ex.Message}");
            //}
            //3
            //Logger logger;
            //logger = LogToConsole;
            //logger("Сообщение через делегат!");

            //4
            //Thermometer thermometer = new Thermometer();
            //thermometer.TemperatureTooHigh += (temp) =>
            //{
            //    Console.WriteLine($"ВНИМАНИЕ! Температура {temp}°C слишком высокая!");
            //};
            //thermometer.Measure(50);
            //thermometer.Measure(80);
            //5
            //PrintLength("Hello World");
            //PrintLength("");
            //PrintLength("   ");
            //PrintLength(null);
            //PrintLength("Очень длинная строка для примера");

            //6
            var light = new SmartLight();

            light.OnStateChanged += (isOn) =>
            {
                Console.WriteLine(isOn ? "Свет включён" : "Свет выключен");
            };
            light.Toggle();
            light.Toggle();
            string json = JsonConvert.SerializeObject(light);
            Console.WriteLine($"JSON: {json}");
            var newLight = JsonConvert.DeserializeObject<SmartLight>(json);
            Console.WriteLine($"Новая лампа: Вкл={newLight.IsOn}, Яркость={newLight.Brightness}");


            }
    }
}
