# sdk для сборки приложения
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build-env 
WORKDIR /app

# восстановить проект COPY *.csproj ./ - именно в этот момент будет происходит скачивание каких-то библиотек, если они нужны. Восстанавливает все зависимости проекта
# выполнить команду dotnet restore 
COPY *.csproj ./    
RUN dotnet restore

# копируем файлы проекта из текущей директории хоста в рабочую директорию контейнера (app)
COPY . ./

# сборка приложения, публикуем готовую сборку в папку out
RUN dotnet publish -c Release -o out

FROM mcr.microsoft.com/dotnet/runtime:8.0
WORKDIR /app
# точка - текущая работая директория
COPY --from=build-env /app/out .

#задаем команду, которая будет выполняться при запуске контейнера
# в данном случае tg-bot.dll - приложение, которое запускается с помощью команды dotnet
ENTRYPOINT ["dotnet", "tg-bot.dll"]