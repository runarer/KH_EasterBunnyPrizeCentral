# Build the api
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /App

# Copy the solution file and the Directory.Packages.props file
COPY KH_EasterBunnyPrizeCentral.slnx ./
COPY Directory.Packages.props ./


#Copy project file and restore
COPY src/EasterBunnyPrizeCentralWebApi/*.csproj src/EasterBunnyPrizeCentralWebApi/
RUN dotnet restore src/EasterBunnyPrizeCentralWebApi/EasterBunnyPrizeCentralWebApi.csproj

# Copy source code
COPY . .
WORKDIR /App/src/EasterBunnyPrizeCentralWebApi

# Compile api
RUN dotnet publish -c Release -o ../../out

# Runtime for api
FROM mcr.microsoft.com/dotnet/aspnet:10.0
WORKDIR /App
COPY --from=build /App/out .

# Entrypoint, for starting api
ENTRYPOINT ["dotnet","EasterBunnyPrizeCentralWebApi.dll"]
