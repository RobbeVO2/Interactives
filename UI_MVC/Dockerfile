FROM mcr.microsoft.com/dotnet/aspnet:7.0 AS base
WORKDIR /app
EXPOSE 80
EXPOSE 443

FROM mcr.microsoft.com/dotnet/sdk:7.0 AS build
WORKDIR /src
COPY ["UI_MVC/UI_MVC.csproj", "UI_MVC/"]
RUN dotnet restore "UI_MVC/UI_MVC.csproj"
COPY . .
WORKDIR "/src/UI_MVC"
RUN dotnet build "UI_MVC.csproj" -c Release -o /app/build

FROM build AS publish
RUN dotnet publish "UI_MVC.csproj" -c Release -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "UI_MVC.dll"]
