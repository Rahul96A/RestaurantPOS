FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base
WORKDIR /app
EXPOSE 8080

FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src
COPY ["src/RestaurantPOS.Api/RestaurantPOS.Api.csproj", "RestaurantPOS.Api/"]
COPY ["src/RestaurantPOS.Application/RestaurantPOS.Application.csproj", "RestaurantPOS.Application/"]
COPY ["src/RestaurantPOS.Infrastructure/RestaurantPOS.Infrastructure.csproj", "RestaurantPOS.Infrastructure/"]
COPY ["src/RestaurantPOS.Domain/RestaurantPOS.Domain.csproj", "RestaurantPOS.Domain/"]
RUN dotnet restore "RestaurantPOS.Api/RestaurantPOS.Api.csproj"
COPY src/ .
RUN dotnet build "RestaurantPOS.Api/RestaurantPOS.Api.csproj" -c Release -o /app/build

FROM build AS publish
RUN dotnet publish "RestaurantPOS.Api/RestaurantPOS.Api.csproj" -c Release -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "RestaurantPOS.Api.dll"]
