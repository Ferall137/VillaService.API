namespace VillaService.API.Logging
{
    public class Logging : ILogging
    {
        private readonly string _filePath = "log.txt"; // файл будет рядом с приложением

        public void Log(string message, string type)
        {
            var logMessage = $"{DateTime.Now} [{type.ToUpper()}] {message}";

            // Пишем в консоль
            if (type.ToLower() == "error")
            {
                Console.WriteLine("ERROR " + message);
            }
            else
            {
                Console.WriteLine(message);
            }

            try
            {
                File.AppendAllText(_filePath, logMessage + "\n");
            }
            catch
            {
                // Если файл не доступен пропускаем
            }
        }
    }
}
