FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /app


COPY ["Inforce.Storefront/Inforce.Storefront.csproj", "Inforce.Storefront/"]
COPY ["Inforce.Services/Inforce.Services.csproj", "Inforce.Services/"]
COPY ["Inforce.DataProvider/Inforce.DataProvider.csproj", "Inforce.DataProvider/"]
RUN dotnet restore "Inforce.Storefront/Inforce.Storefront.csproj"

COPY . .
WORKDIR "Inforce.Storefront"
RUN dotnet publish "Inforce.Storefront.csproj" -c Release -o /publish

FROM mcr.microsoft.com/dotnet/aspnet:10.0
WORKDIR /app
COPY --from=build /publish .

ENTRYPOINT ["dotnet", "Inforce.Storefront.dll"]