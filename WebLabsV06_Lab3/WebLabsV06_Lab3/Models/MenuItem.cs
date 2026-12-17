namespace WebLabsV06_Lab3.Models
{
    public class MenuItem
    {
        // Является ли ссылка страницей Razor
        public bool IsPage { get; set; } = false;

        // Имя области
        public string Area { get; set; } = "";

        // Имя действия контроллера
        public string Action { get; set; } = "";

        // Имя контроллера
        public string Controller { get; set; } = "";

        // Имя страницы
        public string Page { get; set; } = "";

        // CSS-класс для активного пункта
        public string Active { get; set; } = "";

        // Текст надписи
        public string Text { get; set; } = "";
    }
}