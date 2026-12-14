FROM mcr.microsoft.com/dotnet/aspnet:9.0 AS base
WORKDIR /app
EXPOSE 8080
ENV ASPNETCORE_HTTP_PORTS=8080

FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
WORKDIR /src
COPY ["SpeedMeterJobCard.csproj", "./"]
RUN dotnet restore "SpeedMeterJobCard.csproj"
COPY . .
RUN dotnet publish "SpeedMeterJobCard.csproj" -c Release -o /app/publish --no-restore

FROM base AS final
WORKDIR /app
COPY --from=build /app/publish .
USER app
ENTRYPOINT ["dotnet", "SpeedMeterJobCard.dll"]
