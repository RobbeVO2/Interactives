FROM mcr.microsoft.com/dotnet/sdk:7.0 AS build
LABEL image_name="MVP"
LABEL image_tag="latest"
WORKDIR /app
ADD UI_MVC ./UI_MVC
ADD BL ./BL 
ADD DAL ./DAL
ADD Domain ./Domain
RUN dotnet restore UI_MVC/UI_MVC.csproj
COPY . .
RUN apt-get update -yq && apt-get upgrade -yq && apt-get install -yq npm nodejs
WORKDIR UI_MVC/ClientApp
RUN npm install
RUN npm install mini-css-extract-plugin --save-dev
RUN npm run build
WORKDIR /app
RUN dotnet publish -c Release -o out
FROM mcr.microsoft.com/dotnet/aspnet:7.0
WORKDIR /app
COPY --from=build /app/out .
EXPOSE 8080
ENV ASPNETCORE_URLS=http://*:8080
ENV ASPNETCORE_ENVIRONMENT=Production
ENTRYPOINT ["dotnet", "UI_MVC.dll"] 