FROM mcr.microsoft.com/dotnet/aspnet:7.0 AS base
WORKDIR /app
EXPOSE 80
EXPOSE 443

FROM mcr.microsoft.com/dotnet/sdk:7.0 AS build
WORKDIR /src
COPY ["SomeSandwich.Booking.Driver/SomeSandwich.Booking.Driver.csproj", "SomeSandwich.Booking.Driver/"]
COPY ["SomeSandwich.Booking.Infrastructure.DataAccess/SomeSandwich.Booking.Infrastructure.DataAccess.csproj", "SomeSandwich.Booking.Infrastructure.DataAccess/"]
COPY ["SomeSandwich.Booking.Infrastructure.Abstractions/SomeSandwich.Booking.Infrastructure.Abstractions.csproj", "SomeSandwich.Booking.Infrastructure.Abstractions/"]
COPY ["SomeSandwich.Booking.Domain/SomeSandwich.Booking.Domain.csproj", "SomeSandwich.Booking.Domain/"]
COPY ["SomeSandwich.Booking.Infrastructure/SomeSandwich.Booking.Infrastructure.csproj", "SomeSandwich.Booking.Infrastructure/"]
COPY ["SomeSandwich.Booking.UseCases/SomeSandwich.Booking.UseCases.csproj", "SomeSandwich.Booking.UseCases/"]
COPY ["SomeSandwich.Booking.UseCases.Common/SomeSandwich.Booking.UseCases.Common.csproj", "SomeSandwich.Booking.UseCases.Common/"]
RUN dotnet restore "SomeSandwich.Booking.Driver/SomeSandwich.Booking.Driver.csproj"
COPY . .
WORKDIR "/src/SomeSandwich.Booking.Driver"
RUN dotnet build "SomeSandwich.Booking.Driver.csproj" -c Release -o /app/build

FROM build AS publish
RUN dotnet publish "SomeSandwich.Booking.Driver.csproj" -c Release -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "SomeSandwich.Booking.Driver.dll"]
