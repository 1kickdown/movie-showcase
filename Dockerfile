FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src
COPY MovieShowcase/MovieShowcase.csproj MovieShowcase/
RUN dotnet restore MovieShowcase/MovieShowcase.csproj
COPY MovieShowcase/ MovieShowcase/
RUN dotnet publish MovieShowcase/MovieShowcase.csproj -c Release -o /app

FROM mcr.microsoft.com/dotnet/aspnet:10.0
WORKDIR /app
COPY --from=build /app .
ENTRYPOINT ["dotnet", "MovieShowcase.dll"]