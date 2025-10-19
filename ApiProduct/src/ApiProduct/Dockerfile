FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build-env
WORKDIR /app

# Copy csproj and restore as distinct layers
COPY ["ApiProduct/src/ApiProduct/ApiProduct.csproj", "./ApiProduct/src/ApiProduct/"]
COPY ["SharedKernel/SharedKernel.csproj", "./SharedKernel/"]
RUN dotnet restore "./ApiProduct/src/ApiProduct/ApiProduct.csproj"

# Copy everything else and build
COPY . ./
RUN dotnet build "ApiProduct/src/ApiProduct/ApiProduct.csproj" -c Release -o /app/build

FROM build-env AS publish
RUN dotnet publish "ApiProduct/src/ApiProduct/ApiProduct.csproj" -c Release -o /app/out

# Build runtime image
FROM mcr.microsoft.com/dotnet/aspnet:8.0
WORKDIR /app
COPY --from=publish /app/out .

ENV ASPNETCORE_URLS=http://+:8080
EXPOSE 8080

ENTRYPOINT ["dotnet", "/app/ApiProduct.dll"]
