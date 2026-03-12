FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base

WORKDIR /app

FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build

WORKDIR /app

COPY simple-order-management-backend.csproj .

RUN dotnet restore 

COPY . . 

RUN dotnet build -c Release -o /app/build

FROM build AS publish

WORKDIR /app

RUN dotnet publish -c Release -o /app/publish

FROM base 

WORKDIR /app/publish

COPY --from=publish /app/publish .

ENTRYPOINT [ "dotnet" , "simple-order-management-backend.dll"]

