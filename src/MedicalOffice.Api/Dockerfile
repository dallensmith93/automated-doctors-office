FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

COPY MedicalOffice.sln ./
COPY src/MedicalOffice.Api/MedicalOffice.Api.csproj src/MedicalOffice.Api/
COPY src/MedicalOffice.Application/MedicalOffice.Application.csproj src/MedicalOffice.Application/
COPY src/MedicalOffice.Domain/MedicalOffice.Domain.csproj src/MedicalOffice.Domain/
COPY src/MedicalOffice.Infrastructure/MedicalOffice.Infrastructure.csproj src/MedicalOffice.Infrastructure/

RUN dotnet restore src/MedicalOffice.Api/MedicalOffice.Api.csproj

COPY src ./src

RUN dotnet publish src/MedicalOffice.Api/MedicalOffice.Api.csproj -c Release -o /app/publish /p:UseAppHost=false

FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS final
WORKDIR /app

RUN apt-get update \
    && apt-get install -y --no-install-recommends wget \
    && rm -rf /var/lib/apt/lists/*

COPY --from=build /app/publish ./

EXPOSE 8080

ENTRYPOINT ["dotnet", "MedicalOffice.Api.dll"]
