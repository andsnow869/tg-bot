//Подключаем библиотеку Telegram.Bot, которая даёт все классы и методы для работы с тг-ботом.
using Telegram.Bot;

//проверка на наличие токена
if (args.Length != 1)
{
    Console.WriteLine("Укажите токен");
    return;
}

//получаем токен у BotFather в тг
string token = args[0];

//объект, через который мы будем отправлять и принимать сообщения
var client = new TelegramBotClient(token);

//метод, который отвечает за обработку получения сообщений
client.StartReceiving(
    //c — это сам клиент (TelegramBotClient), через который можно отправить ответ
    //arg — объект, в котором лежит обновление (например, новое сообщение).
    (c, arg, _) => // Обработчик обновлений
    {
        return c.SendTextMessageAsync(
            chatId: arg.Message.Chat.Id, //берём Id чата, чтобы знать, куда отвечать
            text: $"получено!", //отвечаем текстом "получено"
            replyToMessageId: arg.Message.MessageId //отвечаем именно на то сообщение, которое пришло
        );
    }, (_, _, _) => Task.CompletedTask //Обработчик ошибок

);

Console.WriteLine("Бот запущен");
await Task.Delay(-1); //благодаря await будет работать, пока принудительно контейнер не остановят
