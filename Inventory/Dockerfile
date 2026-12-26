# Build and publish the API
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build

WORKDIR /src
COPY ["Inventory/Inventory.csproj", "Inventory/"]
RUN dotnet restore "Inventory/Inventory.csproj"

COPY Inventory/ Inventory/
WORKDIR /src/Inventory
RUN dotnet publish "Inventory.csproj" \
	-c Release \
	-o /app/publish \
	--no-restore \
	/p:UseAppHost=false

# Run the published API
FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS final

WORKDIR /app
ENV ASPNETCORE_HTTP_PORTS=8080
ENV ConnectionStrings__InventoryDatabase="Data Source=/data/inventory.db"
EXPOSE 8080

RUN mkdir -p /data && chown "$APP_UID:$APP_UID" /data
COPY --from=build --chown=$APP_UID:$APP_UID /app/publish .
USER $APP_UID

ENTRYPOINT ["dotnet", "Inventory.dll"]