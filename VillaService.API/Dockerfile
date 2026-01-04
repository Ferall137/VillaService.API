# Берём официальный .NET 7 SDK для сборки
FROM mcr.microsoft.com/dotnet/sdk:7.0 AS build
WORKDIR /app

# Копируем csproj и восстанавливаем зависимости
COPY *.csproj ./
RUN dotnet restore

# Копируем весь проект
COPY . ./

# Сборка Release
RUN dotnet publish -c Release -o out

# Берём более лёгкий образ для запуска
FROM mcr.microsoft.com/dotnet/aspnet:7.0
WORKDIR /app

# Копируем собранное приложение из build stage
COPY --from=build /app/out .

# Указываем порт
EXPOSE 5000

# Команда запуска
ENTRYPOINT ["dotnet", "VillaService.API.dll"]
